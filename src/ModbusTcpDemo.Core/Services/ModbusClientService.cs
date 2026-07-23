using System;
using System.Linq;
using System.Net.Sockets;
using System.Timers;
using ModbusTcpDemo.Core.Models;
using NModbus;

namespace ModbusTcpDemo.Core.Services
{
    /// <summary>
    /// Modbus TCP Client (Master) service.
    /// Connects to a Modbus TCP server, polls coils on a configurable interval,
    /// and supports writing single coils (FC05).
    ///
    /// Thread safety: all access to the NModbus master is guarded by a lock.
    /// The poll timer uses AutoReset = false to prevent overlapping reads.
    /// All events fire on thread-pool threads — subscribers must marshal to
    /// the UI thread if needed.
    /// </summary>
    public class ModbusClientService : IDisposable
    {
        private TcpClient _tcpClient;
        private IModbusMaster _master;
        private Timer _pollTimer;
        private int _startAddress;
        private int _quantity;
        private readonly object _lock = new object();
        private bool _disposed;

        /// <summary>
        /// Whether the client is currently connected to a Modbus server.
        /// </summary>
        public bool IsConnected { get; private set; }

        /// <summary>
        /// The Modbus slave unit ID to target. Default is 1.
        /// </summary>
        public byte SlaveUnitId { get; set; } = 1;

        // ── Events ──────────────────────────────────────────────

        /// <summary>
        /// Fired after every successful poll read. Carries the latest coil values.
        /// Called on a thread-pool thread.
        /// </summary>
        public event Action<bool[]> CoilsUpdated;

        /// <summary>
        /// Fired when the connection state changes (connect, disconnect, error).
        /// Called on a thread-pool thread.
        /// </summary>
        public event Action<bool, string> ConnectionStatusChanged;

        /// <summary>
        /// Fired for every loggable event (connect, disconnect, poll, write, error).
        /// Called on a thread-pool thread.
        /// </summary>
        public event Action<ModbusLogEventArgs> LogMessage;

        // ── Public API ─────────────────────────────────────────

        /// <summary>
        /// Connect to a Modbus TCP server.
        /// </summary>
        /// <param name="ip">Server IP address.</param>
        /// <param name="port">Server TCP port.</param>
        public void Connect(string ip, int port)
        {
            if (IsConnected) return;

            try
            {
                _tcpClient = new TcpClient();
                _tcpClient.Connect(ip, port);

                var factory = new ModbusFactory();
                _master = factory.CreateMaster(_tcpClient);
                IsConnected = true;

                ConnectionStatusChanged?.Invoke(true, "Connected");
                FireLog("CONNECT", $"Connected to {ip}:{port}");
            }
            catch (Exception ex)
            {
                CleanupConnection();
                IsConnected = false;
                ConnectionStatusChanged?.Invoke(false, "Connection failed: " + ex.Message);
                FireLog("ERROR", $"Connection failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Disconnect from the server and release resources.
        /// </summary>
        public void Disconnect()
        {
            StopPolling();
            CleanupConnection();
            IsConnected = false;
            ConnectionStatusChanged?.Invoke(false, "Not connected");
            FireLog("DISCONNECT", "Disconnected from server");
        }

        /// <summary>
        /// Start periodic coil polling. Uses a single-shot timer that re-arms
        /// after each successful read, preventing overlapping polls under
        /// slow network conditions.
        /// </summary>
        /// <param name="startAddress">First coil address to read (0-based).</param>
        /// <param name="quantity">Number of coils to read.</param>
        /// <param name="intervalMs">Poll interval in milliseconds.</param>
        public void StartPolling(int startAddress, int quantity, int intervalMs)
        {
            _startAddress = startAddress;
            _quantity = quantity;

            StopPolling();

            _pollTimer = new Timer(intervalMs) { AutoReset = false };
            _pollTimer.Elapsed += OnPollElapsed;
            _pollTimer.Start();
        }

        /// <summary>
        /// Stop periodic polling.
        /// </summary>
        public void StopPolling()
        {
            if (_pollTimer == null) return;
            _pollTimer.Stop();
            _pollTimer.Elapsed -= OnPollElapsed;
            _pollTimer.Dispose();
            _pollTimer = null;
        }

        /// <summary>
        /// Write a single coil value (Modbus function code 05).
        /// No-op if not connected.
        /// </summary>
        /// <param name="address">Coil address (0-based).</param>
        /// <param name="value">true = ON, false = OFF.</param>
        public void WriteSingleCoil(int address, bool value)
        {
            if (!IsConnected || _master == null) return;

            lock (_lock)
            {
                try
                {
                    _master.WriteSingleCoil(SlaveUnitId, (ushort)address, value);
                    FireLog("WRITE_ACK",
                        $"Address {address} write confirmed ({(value ? "ON" : "OFF")})");
                }
                catch (Exception ex)
                {
                    IsConnected = false;
                    ConnectionStatusChanged?.Invoke(false, "Write error: " + ex.Message);
                    FireLog("WRITE_FAIL",
                        $"Address {address} write failed: {ex.Message}");
                }
            }
        }

        // ── Private helpers ────────────────────────────────────

        private void OnPollElapsed(object sender, ElapsedEventArgs e)
        {
            if (!IsConnected || _master == null) return;

            bool[] coils;
            lock (_lock)
            {
                try
                {
                    coils = _master.ReadCoils(SlaveUnitId,
                        (ushort)_startAddress, (ushort)_quantity);
                }
                catch (Exception ex)
                {
                    IsConnected = false;
                    ConnectionStatusChanged?.Invoke(false, "Read error: " + ex.Message);
                    FireLog("ERROR", $"Poll read failed: {ex.Message}");
                    return;
                }
            }

            // Log a compact summary: first 8 values + count
            var preview = string.Join(",",
                coils.Take(8).Select(c => c ? "1" : "0"));
            if (coils.Length > 8) preview += ",...";

            FireLog("POLL_READ",
                $"Coils [{_startAddress}-{_startAddress + _quantity - 1}]: [{preview}]");

            CoilsUpdated?.Invoke(coils);

            // Re-arm the timer for the next poll cycle
            try { _pollTimer?.Start(); }
            catch (ObjectDisposedException) { /* timer disposed during shutdown */ }
        }

        private void CleanupConnection()
        {
            lock (_lock)
            {
                try { _master?.Dispose(); } catch { /* best effort */ }
                try { _tcpClient?.Close(); } catch { /* best effort */ }
                _master = null;
                _tcpClient = null;
            }
        }

        private void FireLog(string eventType, string message)
        {
            LogMessage?.Invoke(new ModbusLogEventArgs
            {
                Timestamp = DateTime.Now,
                EventType = eventType,
                Message = message
            });
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            Disconnect();
        }
    }
}
