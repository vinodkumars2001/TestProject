namespace FrediDirectPrintSettings
{
    partial class ProxySettings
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
            txtProxyIP = new TextBox();
            txtPort = new TextBox();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            txtDomain = new TextBox();
            groupBox1 = new GroupBox();
            chkDefaultProxy = new CheckBox();
            btnCancel = new Button();
            btnOK = new Button();
            lblDomain = new Label();
            lblPassword = new Label();
            lblUserName = new Label();
            lblPort = new Label();
            lblProxyIP = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtProxyIP
            // 
            txtProxyIP.Location = new Point(84, 44);
            txtProxyIP.Name = "txtProxyIP";
            txtProxyIP.Size = new Size(346, 23);
            txtProxyIP.TabIndex = 0;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(84, 73);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 1;
            txtPort.TextChanged += txtPort_TextChanged;
            txtPort.KeyPress += txtPort_KeyPress;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(84, 102);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(346, 23);
            txtUserName.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(84, 131);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(346, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtDomain
            // 
            txtDomain.Location = new Point(84, 160);
            txtDomain.Name = "txtDomain";
            txtDomain.Size = new Size(346, 23);
            txtDomain.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkDefaultProxy);
            groupBox1.Controls.Add(btnCancel);
            groupBox1.Controls.Add(btnOK);
            groupBox1.Controls.Add(lblDomain);
            groupBox1.Controls.Add(lblPassword);
            groupBox1.Controls.Add(lblUserName);
            groupBox1.Controls.Add(lblPort);
            groupBox1.Controls.Add(lblProxyIP);
            groupBox1.Controls.Add(txtDomain);
            groupBox1.Controls.Add(txtProxyIP);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(txtPort);
            groupBox1.Controls.Add(txtUserName);
            groupBox1.Location = new Point(7, -2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(437, 229);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            // 
            // chkDefaultProxy
            // 
            chkDefaultProxy.AutoSize = true;
            chkDefaultProxy.Location = new Point(86, 18);
            chkDefaultProxy.Name = "chkDefaultProxy";
            chkDefaultProxy.Size = new Size(97, 19);
            chkDefaultProxy.TabIndex = 12;
            chkDefaultProxy.Text = "Default Proxy";
            chkDefaultProxy.UseVisualStyleBackColor = true;
            chkDefaultProxy.CheckedChanged += chkDefaultProxy_CheckedChanged;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(264, 197);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(355, 197);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 10;
            btnOK.Text = "&OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // lblDomain
            // 
            lblDomain.AutoSize = true;
            lblDomain.Location = new Point(11, 168);
            lblDomain.Name = "lblDomain";
            lblDomain.Size = new Size(49, 15);
            lblDomain.TabIndex = 9;
            lblDomain.Text = "Domain";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(11, 139);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Password";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(11, 110);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(65, 15);
            lblUserName.TabIndex = 7;
            lblUserName.Text = "User Name";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(11, 81);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(29, 15);
            lblPort.TabIndex = 6;
            lblPort.Text = "Port";
            // 
            // lblProxyIP
            // 
            lblProxyIP.AutoSize = true;
            lblProxyIP.Location = new Point(11, 52);
            lblProxyIP.Name = "lblProxyIP";
            lblProxyIP.Size = new Size(50, 15);
            lblProxyIP.TabIndex = 5;
            lblProxyIP.Text = "Proxy IP";
            // 
            // ProxySettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(449, 239);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "ProxySettings";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProxySettings";
            TopMost = true;
            Load += ProxySettings_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtProxyIP;
        private TextBox txtPort;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private TextBox txtDomain;
        private GroupBox groupBox1;
        private Label lblDomain;
        private Label lblPassword;
        private Label lblUserName;
        private Label lblPort;
        private Label lblProxyIP;
        private Button btnCancel;
        private Button btnOK;
        private CheckBox chkDefaultProxy;
    }
}