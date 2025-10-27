namespace FrediDirectPrintSettings
{
    partial class PrinterConfig
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrinterConfig));
            txtAPIUrl = new TextBox();
            txtPackingStationCode = new TextBox();
            txtWidth = new TextBox();
            txtHeight = new TextBox();
            lblApiUrl = new Label();
            lblPackingStationCode = new Label();
            lblPageSettings = new Label();
            lblWidth = new Label();
            lblHeight = new Label();
            lblProxyEnable = new Label();
            btnProxySettings = new Button();
            btnCancel = new Button();
            btnOk = new Button();
            groupBox1 = new GroupBox();
            lblWeightError = new Label();
            txtWebsocketUrl = new TextBox();
            lblWebSocketUrl = new Label();
            grpWeigingScale = new GroupBox();
            portNameComboBox = new ComboBox();
            label1 = new Label();
            btnUnistallService = new Button();
            chkProxyEnable = new CheckBox();
            groupBox1.SuspendLayout();
            grpWeigingScale.SuspendLayout();
            SuspendLayout();
            // 
            // txtAPIUrl
            // 
            txtAPIUrl.Location = new Point(141, 18);
            txtAPIUrl.Name = "txtAPIUrl";
            txtAPIUrl.Size = new Size(475, 23);
            txtAPIUrl.TabIndex = 0;
            txtAPIUrl.TextChanged += txtAPIUrl_TextChanged;
            // 
            // txtPackingStationCode
            // 
            txtPackingStationCode.Location = new Point(141, 76);
            txtPackingStationCode.Multiline = true;
            txtPackingStationCode.Name = "txtPackingStationCode";
            txtPackingStationCode.Size = new Size(475, 43);
            txtPackingStationCode.TabIndex = 1;
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(355, 144);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(67, 23);
            txtWidth.TabIndex = 2;
            txtWidth.KeyPress += txtWidth_KeyPress;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(547, 144);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(67, 23);
            txtHeight.TabIndex = 3;
            txtHeight.KeyPress += txtHeight_KeyPress;
            // 
            // lblApiUrl
            // 
            lblApiUrl.AutoSize = true;
            lblApiUrl.Location = new Point(92, 26);
            lblApiUrl.Name = "lblApiUrl";
            lblApiUrl.Size = new Size(43, 15);
            lblApiUrl.TabIndex = 4;
            lblApiUrl.Text = "API Url";
            // 
            // lblPackingStationCode
            // 
            lblPackingStationCode.AutoSize = true;
            lblPackingStationCode.Location = new Point(18, 84);
            lblPackingStationCode.Name = "lblPackingStationCode";
            lblPackingStationCode.Size = new Size(120, 15);
            lblPackingStationCode.TabIndex = 5;
            lblPackingStationCode.Text = "Packing Station Code";
            // 
            // lblPageSettings
            // 
            lblPageSettings.AutoSize = true;
            lblPageSettings.Location = new Point(57, 147);
            lblPageSettings.Name = "lblPageSettings";
            lblPageSettings.Size = new Size(78, 15);
            lblPageSettings.TabIndex = 6;
            lblPageSettings.Text = "Page Settings";
            // 
            // lblWidth
            // 
            lblWidth.AutoSize = true;
            lblWidth.Location = new Point(276, 147);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(73, 15);
            lblWidth.TabIndex = 7;
            lblWidth.Text = "Width (Inch)";
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(464, 147);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(77, 15);
            lblHeight.TabIndex = 8;
            lblHeight.Text = "Height (Inch)";
            // 
            // lblProxyEnable
            // 
            lblProxyEnable.AutoSize = true;
            lblProxyEnable.Location = new Point(57, 255);
            lblProxyEnable.Name = "lblProxyEnable";
            lblProxyEnable.Size = new Size(75, 15);
            lblProxyEnable.TabIndex = 9;
            lblProxyEnable.Text = "Proxy Enable";
            // 
            // btnProxySettings
            // 
            btnProxySettings.Location = new Point(139, 279);
            btnProxySettings.Name = "btnProxySettings";
            btnProxySettings.Size = new Size(96, 30);
            btnProxySettings.TabIndex = 10;
            btnProxySettings.Text = "&Proxy Setting";
            btnProxySettings.UseVisualStyleBackColor = true;
            btnProxySettings.Click += btnProxySettings_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(460, 279);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 30);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(541, 279);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 30);
            btnOk.TabIndex = 12;
            btnOk.Text = "&OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblWeightError);
            groupBox1.Controls.Add(txtWebsocketUrl);
            groupBox1.Controls.Add(lblWebSocketUrl);
            groupBox1.Controls.Add(grpWeigingScale);
            groupBox1.Controls.Add(btnUnistallService);
            groupBox1.Controls.Add(chkProxyEnable);
            groupBox1.Controls.Add(btnCancel);
            groupBox1.Controls.Add(btnOk);
            groupBox1.Controls.Add(txtAPIUrl);
            groupBox1.Controls.Add(txtPackingStationCode);
            groupBox1.Controls.Add(btnProxySettings);
            groupBox1.Controls.Add(txtWidth);
            groupBox1.Controls.Add(lblProxyEnable);
            groupBox1.Controls.Add(txtHeight);
            groupBox1.Controls.Add(lblHeight);
            groupBox1.Controls.Add(lblApiUrl);
            groupBox1.Controls.Add(lblWidth);
            groupBox1.Controls.Add(lblPackingStationCode);
            groupBox1.Controls.Add(lblPageSettings);
            groupBox1.Location = new Point(6, -3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(626, 323);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // lblWeightError
            // 
            lblWeightError.AutoSize = true;
            lblWeightError.Location = new Point(213, 250);
            lblWeightError.Name = "lblWeightError";
            lblWeightError.Size = new Size(0, 15);
            lblWeightError.TabIndex = 19;
            // 
            // txtWebsocketUrl
            // 
            txtWebsocketUrl.Location = new Point(141, 47);
            txtWebsocketUrl.Name = "txtWebsocketUrl";
            txtWebsocketUrl.Size = new Size(475, 23);
            txtWebsocketUrl.TabIndex = 17;
            // 
            // lblWebSocketUrl
            // 
            lblWebSocketUrl.AutoSize = true;
            lblWebSocketUrl.Location = new Point(48, 55);
            lblWebSocketUrl.Name = "lblWebSocketUrl";
            lblWebSocketUrl.Size = new Size(84, 15);
            lblWebSocketUrl.TabIndex = 18;
            lblWebSocketUrl.Text = "WebSocket Url";
            // 
            // grpWeigingScale
            // 
            grpWeigingScale.Controls.Add(portNameComboBox);
            grpWeigingScale.Controls.Add(label1);
            grpWeigingScale.Location = new Point(139, 186);
            grpWeigingScale.Name = "grpWeigingScale";
            grpWeigingScale.Size = new Size(475, 55);
            grpWeigingScale.TabIndex = 16;
            grpWeigingScale.TabStop = false;
            // 
            // portNameComboBox
            // 
            portNameComboBox.FormattingEnabled = true;
            portNameComboBox.Location = new Point(73, 21);
            portNameComboBox.Name = "portNameComboBox";
            portNameComboBox.Size = new Size(386, 23);
            portNameComboBox.TabIndex = 16;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 24);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 15;
            label1.Text = "COM Port";
            // 
            // btnUnistallService
            // 
            btnUnistallService.Location = new Point(36, 279);
            btnUnistallService.Name = "btnUnistallService";
            btnUnistallService.Size = new Size(96, 30);
            btnUnistallService.TabIndex = 14;
            btnUnistallService.Text = "&Unistall Service";
            btnUnistallService.UseVisualStyleBackColor = true;
            btnUnistallService.Click += btnUnistallService_Click;
            // 
            // chkProxyEnable
            // 
            chkProxyEnable.AutoSize = true;
            chkProxyEnable.Location = new Point(142, 256);
            chkProxyEnable.Name = "chkProxyEnable";
            chkProxyEnable.Size = new Size(15, 14);
            chkProxyEnable.TabIndex = 13;
            chkProxyEnable.UseVisualStyleBackColor = true;
            chkProxyEnable.CheckedChanged += chkProxyEnable_CheckedChanged;
            // 
            // PrinterConfig
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(637, 326);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "PrinterConfig";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Printer Station Code Configuration";
            TopMost = true;
            Load += PrinterConfig_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grpWeigingScale.ResumeLayout(false);
            grpWeigingScale.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtAPIUrl;
        private TextBox txtPackingStationCode;
        private TextBox txtWidth;
        private TextBox txtHeight;
        private Label lblApiUrl;
        private Label lblPackingStationCode;
        private Label lblPageSettings;
        private Label lblWidth;
        private Label lblHeight;
        private Label lblProxyEnable;
        private Button btnProxySettings;
        private Button btnCancel;
        private Button btnOk;
        private GroupBox groupBox1;
        private CheckBox chkProxyEnable;
        private Button btnUnistallService;
        private Label label1;
        private GroupBox grpWeigingScale;
        private ComboBox portNameComboBox;
        private TextBox txtWebsocketUrl;
        private Label lblWebSocketUrl;
        private Label lblWeightError;
    }
}
