using System;
using System.Windows.Forms;
using log4net;
using ModbusTcpDemo.Core.Models;
using ModbusTcpDemo.Core.Services;

namespace ModbusTcpDemo.UI
{
    /// <summary>
    /// Main form for the Modbus TCP Server/Client Simulator.
    /// Provides a unified UI for starting a Modbus TCP server, connecting an
    /// embedded client to it, monitoring coil values in real time, and manually
    /// toggling coils. All communication events are logged with timestamps.
    /// </summary>
    public partial class MainForm : Form
    {
        // ── Services ──────────────────────────────────────────
        private readonly ModbusServerService _server = new ModbusServerService();
        private readonly ModbusClientService _client = new ModbusClientService();

        // ── Logging ───────────────────────────────────────────
        private ILog _fileLog;

        // ── UI State ──────────────────────────────────────────
        private bool _isRefreshingCoils;
        private Timer _simulatorTimer;

        // ── Constants ─────────────────────────────────────────
        private const int StartAddress = 0;
        private const int CoilQuantity = 24;
        private const int PollIntervalMs = 1000;
        private const int MaxLogLines = 2000;

        // ── Status indicator colors ───────────────────────────
        private static readonly System.Drawing.Color IndicatorGray =
            System.Drawing.Color.FromArgb(149, 165, 166);
        private static readonly System.Drawing.Color IndicatorGreen =
            System.Drawing.Color.FromArgb(46, 204, 113);
        private static readonly System.Drawing.Color IndicatorRed =
            System.Drawing.Color.FromArgb(231, 76, 60);

        public MainForm()
        {
            InitializeComponent();
        }

        // ── Form Lifecycle ────────────────────────────────────

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Set version from assembly
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            lblVersion.Text = $"v{version.Major}.{version.Minor}.{version.Build}";

            // Initialize log4net from config file (explicit path)
            var configPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "log4net.config");
            log4net.Config.XmlConfigurator.Configure(new System.IO.FileInfo(configPath));
            _fileLog = LogManager.GetLogger(typeof(MainForm));

            // Wire up server events
            _server.ServerUpdate += OnServerUpdate;
            _server.ServerStatusChanged += OnServerStatusChanged;

            // Wire up client events
            _client.CoilsUpdated += OnCoilsUpdated;
            _client.ConnectionStatusChanged += OnConnectionStatusChanged;
            _client.LogMessage += OnClientLogMessage;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop simulator first
            StopSimulator();

            // Unsubscribe server events
            _server.ServerUpdate -= OnServerUpdate;
            _server.ServerStatusChanged -= OnServerStatusChanged;

            // Unsubscribe client events
            _client.CoilsUpdated -= OnCoilsUpdated;
            _client.ConnectionStatusChanged -= OnConnectionStatusChanged;
            _client.LogMessage -= OnClientLogMessage;

            // Clean up services
            _client.StopPolling();
            _client.Disconnect();
            _server.Stop();
            _server.Dispose();
            _client.Dispose();
        }

        // ── Server Button Handlers ────────────────────────────

        private void btnStartServer_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtServerIP.Text) ||
                string.IsNullOrWhiteSpace(txtServerPort.Text))
            {
                MessageBox.Show("IP Address and Port cannot be empty.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtServerPort.Text, out int port) ||
                port < 1 || port > 65535)
            {
                MessageBox.Show("Port must be a number between 1 and 65535.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Start the Modbus TCP server
                _server.Start(txtServerIP.Text, port);

                // Initialize the coil grid and auto-connect client
                InitCoilGrid(StartAddress, CoilQuantity);
                _client.Connect(txtServerIP.Text, port);
                _client.StartPolling(StartAddress, CoilQuantity, PollIntervalMs);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start server:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            StopSimulator();
            _client.StopPolling();
            _client.Disconnect();
            _server.Stop();
        }

        // ── Simulator (Bonus Feature) ─────────────────────────

        private void chkEnableSimulator_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEnableSimulator.Checked)
            {
                StartSimulator();
            }
            else
            {
                StopSimulator();
            }
        }

        private void StartSimulator()
        {
            if (_simulatorTimer != null) return;

            int intervalSec = (int)nudSimulatorInterval.Value;
            _simulatorTimer = new Timer { Interval = intervalSec * 1000 };
            _simulatorTimer.Tick += SimulatorTimer_Tick;
            _simulatorTimer.Start();
            AppendLog("SIMULATOR", $"Random coil simulation started (every {intervalSec}s)");
        }

        private void StopSimulator()
        {
            if (_simulatorTimer == null) return;

            _simulatorTimer.Stop();
            _simulatorTimer.Tick -= SimulatorTimer_Tick;
            _simulatorTimer.Dispose();
            _simulatorTimer = null;
            AppendLog("SIMULATOR", "Random coil simulation stopped");
        }

        private void SimulatorTimer_Tick(object sender, EventArgs e)
        {
            if (!_server.IsRunning) return;

            var rng = new Random();
            ushort address = (ushort)rng.Next(0, CoilQuantity);
            bool value = rng.Next(0, 2) == 1;

            _server.SetCoilValue(address, value);
            AppendLog("SIMULATOR",
                $"Server-side change: Coil {address} → {(value ? "ON" : "OFF")}");
        }

        // ── Coil Grid (DataGridView) ──────────────────────────

        private void InitCoilGrid(int startAddress, int quantity)
        {
            dgvCoils.Rows.Clear();
            for (int i = 0; i < quantity; i++)
            {
                int idx = dgvCoils.Rows.Add();
                dgvCoils.Rows[idx].Cells["colAddress"].Value = startAddress + i;
                dgvCoils.Rows[idx].Cells["colName"].Value = $"Coil {startAddress + i}";
                dgvCoils.Rows[idx].Cells["colValue"].Value = false;
            }
        }

        /// <summary>
        /// Commit checkbox edits immediately so CellValueChanged fires on click,
        /// rather than waiting for the cell to lose focus.
        /// </summary>
        private void dgvCoils_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvCoils.IsCurrentCellDirty)
                dgvCoils.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        /// <summary>
        /// Handle user toggling a coil checkbox.
        /// Skips updates triggered by polling refresh to avoid write-back loops.
        /// </summary>
        private void dgvCoils_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Skip if this change was triggered by polling refresh
            if (_isRefreshingCoils) return;
            if (e.RowIndex < 0) return;
            if (dgvCoils.Columns[e.ColumnIndex].Name != "colValue") return;

            bool value = (bool)(dgvCoils.Rows[e.RowIndex].Cells["colValue"].Value ?? false);
            int address = (int)(dgvCoils.Rows[e.RowIndex].Cells["colAddress"].Value ?? 0);

            AppendLog("USER_WRITE",
                $"Address {address}: {(value ? "OFF→ON" : "ON→OFF")} (user toggle)");

            _client.WriteSingleCoil(address, value);
        }

        // ── Server Event Handlers (cross-thread → UI) ─────────

        private void OnServerUpdate(ModbusLogEventArgs entry)
        {
            if (IsDisposed) return;
            BeginInvoke((MethodInvoker)(() =>
                AppendLog(entry.EventType, entry.Message)));
        }

        private void OnServerStatusChanged(bool isRunning)
        {
            if (IsDisposed) return;
            BeginInvoke((MethodInvoker)(() =>
            {
                lblServerStatus.Text = isRunning ? "Running" : "Stopped";
                pnlServerIndicator.BackColor = isRunning ? IndicatorGreen : IndicatorGray;
                btnStartServer.Enabled = !isRunning;
                btnStopServer.Enabled = isRunning;
            }));
        }

        // ── Client Event Handlers (cross-thread → UI) ─────────

        private void OnCoilsUpdated(bool[] coils)
        {
            if (IsDisposed) return;
            BeginInvoke((MethodInvoker)(() =>
            {
                _isRefreshingCoils = true;
                try
                {
                    for (int i = 0; i < coils.Length && i < dgvCoils.Rows.Count; i++)
                    {
                        dgvCoils.Rows[i].Cells["colValue"].Value = coils[i];
                    }
                }
                finally
                {
                    _isRefreshingCoils = false;
                }
            }));
        }

        private void OnConnectionStatusChanged(bool isConnected, string message)
        {
            if (IsDisposed) return;
            BeginInvoke((MethodInvoker)(() =>
            {
                lblClientStatus.Text = isConnected ? "Connected" : message;

                if (isConnected)
                    pnlClientIndicator.BackColor = IndicatorGreen;
                else if (message.Contains("fail") || message.Contains("error") ||
                         message.Contains("Fail") || message.Contains("Error"))
                    pnlClientIndicator.BackColor = IndicatorRed;
                else
                    pnlClientIndicator.BackColor = IndicatorGray;
            }));
        }

        private void OnClientLogMessage(ModbusLogEventArgs entry)
        {
            if (IsDisposed) return;
            BeginInvoke((MethodInvoker)(() =>
                AppendLog(entry.EventType, entry.Message)));
        }

        // ── Log Panel ─────────────────────────────────────────

        /// <summary>
        /// Append a formatted log entry to the RichTextBox. Auto-scrolls
        /// and trims old entries when the line count exceeds the limit.
        /// </summary>
        private void AppendLog(string eventType, string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss.fff}] [{eventType}] {message}";

            // Write to UI log panel
            txtLog.AppendText(line + Environment.NewLine);

            // Trim if over the max line limit to prevent memory bloat
            if (txtLog.Lines.Length > MaxLogLines)
            {
                string[] lines = txtLog.Lines;
                int keepFrom = MaxLogLines / 2;
                string[] kept = new string[lines.Length - keepFrom];
                Array.Copy(lines, keepFrom, kept, 0, kept.Length);
                txtLog.Lines = kept;
            }

            // Auto-scroll to the latest entry
            txtLog.SelectionStart = txtLog.Text.Length;
            txtLog.ScrollToCaret();

            // Write to file via log4net when file logging is enabled
            if (chkEnableFileLogging != null && chkEnableFileLogging.Checked)
            {
                _fileLog.Info(line);
            }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtLog.Clear();
        }
    }
}
