namespace ModbusTcpDemo.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();

            // ── Title Bar ──────────────────────────────────────
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();

            // ── Server Panel ───────────────────────────────────
            this.grpServer = new System.Windows.Forms.GroupBox();
            this.nudSimulatorInterval = new System.Windows.Forms.NumericUpDown();
            this.lblSimulatorMs = new System.Windows.Forms.Label();
            this.chkEnableSimulator = new System.Windows.Forms.CheckBox();
            this.btnStopServer = new System.Windows.Forms.Button();
            this.btnStartServer = new System.Windows.Forms.Button();
            this.lblServerStatus = new System.Windows.Forms.Label();
            this.pnlServerIndicator = new System.Windows.Forms.Panel();
            this.lblServerPort = new System.Windows.Forms.Label();
            this.txtServerPort = new System.Windows.Forms.TextBox();
            this.lblServerIP = new System.Windows.Forms.Label();
            this.txtServerIP = new System.Windows.Forms.TextBox();

            // ── Client Panel ───────────────────────────────────
            this.grpClient = new System.Windows.Forms.GroupBox();
            this.lblClientStatus = new System.Windows.Forms.Label();
            this.pnlClientIndicator = new System.Windows.Forms.Panel();
            this.dgvCoils = new System.Windows.Forms.DataGridView();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewCheckBoxColumn();

            // ── Log Panel ──────────────────────────────────────
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.RichTextBox();

            // ── Panels ─────────────────────────────────────────
            this.pnlTitleBar.SuspendLayout();
            this.grpServer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSimulatorInterval)).BeginInit();
            this.grpClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoils)).BeginInit();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            //
            // pnlTitleBar
            //
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlTitleBar.Controls.Add(this.lblVersion);
            this.pnlTitleBar.Controls.Add(this.lblTitle);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(950, 40);
            this.pnlTitleBar.TabIndex = 0;

            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(16, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(174, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Modbus TCP Demo";

            //
            // lblVersion
            //
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(190)))), ((int)(((byte)(200)))));
            this.lblVersion.Location = new System.Drawing.Point(880, 12);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(42, 15);
            this.lblVersion.TabIndex = 1;
            this.lblVersion.Text = "v1.0.0";

            //
            // grpServer
            //
            this.grpServer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpServer.BackColor = System.Drawing.Color.White;
            this.grpServer.Controls.Add(this.nudSimulatorInterval);
            this.grpServer.Controls.Add(this.lblSimulatorMs);
            this.grpServer.Controls.Add(this.chkEnableSimulator);
            this.grpServer.Controls.Add(this.btnStopServer);
            this.grpServer.Controls.Add(this.btnStartServer);
            this.grpServer.Controls.Add(this.lblServerStatus);
            this.grpServer.Controls.Add(this.pnlServerIndicator);
            this.grpServer.Controls.Add(this.lblServerPort);
            this.grpServer.Controls.Add(this.txtServerPort);
            this.grpServer.Controls.Add(this.lblServerIP);
            this.grpServer.Controls.Add(this.txtServerIP);
            this.grpServer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpServer.Location = new System.Drawing.Point(12, 48);
            this.grpServer.Name = "grpServer";
            this.grpServer.Size = new System.Drawing.Size(455, 240);
            this.grpServer.TabIndex = 1;
            this.grpServer.TabStop = false;
            this.grpServer.Text = "  Modbus TCP Server  ";

            //
            // lblServerIP
            //
            this.lblServerIP.AutoSize = true;
            this.lblServerIP.Location = new System.Drawing.Point(20, 32);
            this.lblServerIP.Name = "lblServerIP";
            this.lblServerIP.Size = new System.Drawing.Size(67, 15);
            this.lblServerIP.TabIndex = 0;
            this.lblServerIP.Text = "IP Address:";

            //
            // txtServerIP
            //
            this.txtServerIP.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtServerIP.Location = new System.Drawing.Point(100, 28);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(140, 23);
            this.txtServerIP.TabIndex = 1;
            this.txtServerIP.Text = "127.0.0.1";

            //
            // lblServerPort
            //
            this.lblServerPort.AutoSize = true;
            this.lblServerPort.Location = new System.Drawing.Point(260, 32);
            this.lblServerPort.Name = "lblServerPort";
            this.lblServerPort.Size = new System.Drawing.Size(32, 15);
            this.lblServerPort.TabIndex = 2;
            this.lblServerPort.Text = "Port:";

            //
            // txtServerPort
            //
            this.txtServerPort.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.txtServerPort.Location = new System.Drawing.Point(298, 28);
            this.txtServerPort.Name = "txtServerPort";
            this.txtServerPort.Size = new System.Drawing.Size(80, 23);
            this.txtServerPort.TabIndex = 3;
            this.txtServerPort.Text = "502";

            //
            // pnlServerIndicator
            //
            this.pnlServerIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.pnlServerIndicator.Location = new System.Drawing.Point(23, 70);
            this.pnlServerIndicator.Name = "pnlServerIndicator";
            this.pnlServerIndicator.Size = new System.Drawing.Size(16, 16);
            this.pnlServerIndicator.TabIndex = 4;
            // Make the indicator round
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, 15, 15);
            this.pnlServerIndicator.Region = new System.Drawing.Region(gp);

            //
            // lblServerStatus
            //
            this.lblServerStatus.AutoSize = true;
            this.lblServerStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblServerStatus.Location = new System.Drawing.Point(45, 71);
            this.lblServerStatus.Name = "lblServerStatus";
            this.lblServerStatus.Size = new System.Drawing.Size(52, 15);
            this.lblServerStatus.TabIndex = 5;
            this.lblServerStatus.Text = "Stopped";

            //
            // btnStartServer
            //
            this.btnStartServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnStartServer.FlatAppearance.BorderSize = 0;
            this.btnStartServer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartServer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnStartServer.ForeColor = System.Drawing.Color.White;
            this.btnStartServer.Location = new System.Drawing.Point(23, 100);
            this.btnStartServer.Name = "btnStartServer";
            this.btnStartServer.Size = new System.Drawing.Size(150, 36);
            this.btnStartServer.TabIndex = 6;
            this.btnStartServer.Text = "▶  Start Server";
            this.btnStartServer.UseVisualStyleBackColor = false;

            //
            // btnStopServer
            //
            this.btnStopServer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnStopServer.Enabled = false;
            this.btnStopServer.FlatAppearance.BorderSize = 0;
            this.btnStopServer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStopServer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnStopServer.ForeColor = System.Drawing.Color.White;
            this.btnStopServer.Location = new System.Drawing.Point(185, 100);
            this.btnStopServer.Name = "btnStopServer";
            this.btnStopServer.Size = new System.Drawing.Size(150, 36);
            this.btnStopServer.TabIndex = 7;
            this.btnStopServer.Text = "■  Stop Server";
            this.btnStopServer.UseVisualStyleBackColor = false;
            this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
            this.btnStopServer.Click += new System.EventHandler(this.btnStopServer_Click);

            //
            // chkEnableSimulator
            //
            this.chkEnableSimulator.AutoSize = true;
            this.chkEnableSimulator.Location = new System.Drawing.Point(23, 158);
            this.chkEnableSimulator.Name = "chkEnableSimulator";
            this.chkEnableSimulator.Size = new System.Drawing.Size(195, 19);
            this.chkEnableSimulator.TabIndex = 8;
            this.chkEnableSimulator.Text = "Simulate Random Coil Changes";
            this.chkEnableSimulator.UseVisualStyleBackColor = true;
            this.chkEnableSimulator.CheckedChanged += new System.EventHandler(this.chkEnableSimulator_CheckedChanged);

            //
            // lblSimulatorMs
            //
            this.lblSimulatorMs.AutoSize = true;
            this.lblSimulatorMs.Location = new System.Drawing.Point(23, 188);
            this.lblSimulatorMs.Name = "lblSimulatorMs";
            this.lblSimulatorMs.Size = new System.Drawing.Size(54, 15);
            this.lblSimulatorMs.TabIndex = 9;
            this.lblSimulatorMs.Text = "Interval:";

            //
            // nudSimulatorInterval
            //
            this.nudSimulatorInterval.Location = new System.Drawing.Point(83, 186);
            this.nudSimulatorInterval.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudSimulatorInterval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSimulatorInterval.Name = "nudSimulatorInterval";
            this.nudSimulatorInterval.Size = new System.Drawing.Size(50, 23);
            this.nudSimulatorInterval.TabIndex = 10;
            this.nudSimulatorInterval.Value = new decimal(new int[] { 3, 0, 0, 0 });

            // Add "seconds" label and simulator controls to server group
            var lblSimulatorUnit = new System.Windows.Forms.Label();
            lblSimulatorUnit.AutoSize = true;
            lblSimulatorUnit.Location = new System.Drawing.Point(140, 188);
            lblSimulatorUnit.Name = "lblSimulatorUnit";
            lblSimulatorUnit.Size = new System.Drawing.Size(55, 15);
            lblSimulatorUnit.Text = "seconds";
            this.grpServer.Controls.Add(lblSimulatorUnit);

            //
            // chkEnableFileLogging
            //
            this.chkEnableFileLogging = new System.Windows.Forms.CheckBox();
            this.chkEnableFileLogging.AutoSize = true;
            this.chkEnableFileLogging.Location = new System.Drawing.Point(250, 158);
            this.chkEnableFileLogging.Name = "chkEnableFileLogging";
            this.chkEnableFileLogging.Size = new System.Drawing.Size(130, 19);
            this.chkEnableFileLogging.TabIndex = 11;
            this.chkEnableFileLogging.Text = "Enable File Logging";
            this.chkEnableFileLogging.UseVisualStyleBackColor = true;
            this.grpServer.Controls.Add(this.chkEnableFileLogging);

            //
            // grpClient
            //
            this.grpClient.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpClient.BackColor = System.Drawing.Color.White;
            this.grpClient.Controls.Add(this.lblClientStatus);
            this.grpClient.Controls.Add(this.pnlClientIndicator);
            this.grpClient.Controls.Add(this.dgvCoils);
            this.grpClient.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpClient.Location = new System.Drawing.Point(483, 48);
            this.grpClient.Name = "grpClient";
            this.grpClient.Size = new System.Drawing.Size(455, 240);
            this.grpClient.TabIndex = 2;
            this.grpClient.TabStop = false;
            this.grpClient.Text = "  Modbus TCP Client  ";

            //
            // pnlClientIndicator
            //
            this.pnlClientIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.pnlClientIndicator.Location = new System.Drawing.Point(20, 28);
            this.pnlClientIndicator.Name = "pnlClientIndicator";
            this.pnlClientIndicator.Size = new System.Drawing.Size(16, 16);
            this.pnlClientIndicator.TabIndex = 0;
            // Make the indicator round
            System.Drawing.Drawing2D.GraphicsPath gp2 = new System.Drawing.Drawing2D.GraphicsPath();
            gp2.AddEllipse(0, 0, 15, 15);
            this.pnlClientIndicator.Region = new System.Drawing.Region(gp2);

            //
            // lblClientStatus
            //
            this.lblClientStatus.AutoSize = true;
            this.lblClientStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClientStatus.Location = new System.Drawing.Point(42, 29);
            this.lblClientStatus.Name = "lblClientStatus";
            this.lblClientStatus.Size = new System.Drawing.Size(92, 15);
            this.lblClientStatus.TabIndex = 1;
            this.lblClientStatus.Text = "Not Connected";

            //
            // dgvCoils
            //
            this.dgvCoils.AllowUserToAddRows = false;
            this.dgvCoils.AllowUserToDeleteRows = false;
            this.dgvCoils.AllowUserToResizeRows = false;
            this.dgvCoils.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCoils.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.dgvCoils.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCoils.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCoils.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCoils.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCoils.ColumnHeadersHeight = 30;
            this.dgvCoils.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCoils.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAddress,
            this.colName,
            this.colValue});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCoils.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCoils.EnableHeadersVisualStyles = false;
            this.dgvCoils.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dgvCoils.Location = new System.Drawing.Point(20, 56);
            this.dgvCoils.MultiSelect = false;
            this.dgvCoils.Name = "dgvCoils";
            this.dgvCoils.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.dgvCoils.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCoils.RowTemplate.Height = 24;
            this.dgvCoils.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCoils.Size = new System.Drawing.Size(415, 168);
            this.dgvCoils.TabIndex = 2;
            this.dgvCoils.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvCoils_CurrentCellDirtyStateChanged);
            this.dgvCoils.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCoils_CellValueChanged);

            //
            // colAddress
            //
            this.colAddress.HeaderText = "Address";
            this.colAddress.Name = "colAddress";
            this.colAddress.ReadOnly = true;
            this.colAddress.Width = 65;

            //
            // colName
            //
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.Width = 220;

            //
            // colValue
            //
            this.colValue.HeaderText = "Value";
            this.colValue.Name = "colValue";
            this.colValue.Width = 60;

            //
            // grpLog
            //
            this.grpLog.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grpLog.BackColor = System.Drawing.Color.White;
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.grpLog.Location = new System.Drawing.Point(12, 296);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(926, 310);
            this.grpLog.TabIndex = 3;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "  Operation Log  ";

            //
            // txtLog
            //
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(212)))), ((int)(((byte)(212)))));
            this.txtLog.Location = new System.Drawing.Point(20, 24);
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.txtLog.Size = new System.Drawing.Size(886, 248);
            this.txtLog.TabIndex = 0;
            this.txtLog.Text = "";
            this.txtLog.WordWrap = false;

            //
            // btnClearLog
            //
            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(120)))));
            this.btnClearLog.FlatAppearance.BorderSize = 0;
            this.btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearLog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnClearLog.ForeColor = System.Drawing.Color.White;
            this.btnClearLog.Location = new System.Drawing.Point(816, 278);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(90, 24);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Clear Log";
            this.btnClearLog.UseVisualStyleBackColor = false;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);

            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(950, 618);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpClient);
            this.Controls.Add(this.grpServer);
            this.Controls.Add(this.pnlTitleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(966, 657);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modbus TCP Server/Client Simulator";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlTitleBar.PerformLayout();
            this.grpServer.ResumeLayout(false);
            this.grpServer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSimulatorInterval)).EndInit();
            this.grpClient.ResumeLayout(false);
            this.grpClient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoils)).EndInit();
            this.grpLog.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // Title bar
        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;

        // Server panel
        private System.Windows.Forms.GroupBox grpServer;
        private System.Windows.Forms.Label lblServerIP;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.Label lblServerPort;
        private System.Windows.Forms.TextBox txtServerPort;
        private System.Windows.Forms.Panel pnlServerIndicator;
        private System.Windows.Forms.Label lblServerStatus;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.Button btnStopServer;
        private System.Windows.Forms.CheckBox chkEnableSimulator;
        private System.Windows.Forms.Label lblSimulatorMs;
        private System.Windows.Forms.NumericUpDown nudSimulatorInterval;
        private System.Windows.Forms.CheckBox chkEnableFileLogging;

        // Client panel
        private System.Windows.Forms.GroupBox grpClient;
        private System.Windows.Forms.Panel pnlClientIndicator;
        private System.Windows.Forms.Label lblClientStatus;
        private System.Windows.Forms.DataGridView dgvCoils;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colValue;

        // Log panel
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Button btnClearLog;
    }
}
