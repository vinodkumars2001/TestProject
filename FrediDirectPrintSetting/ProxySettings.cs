using FrediDirectPrintSettings.FrediDirectPrintSettingBL;

namespace FrediDirectPrintSettings
{
    public partial class ProxySettings : Form
    {
        private string ProxySettingsFilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "ProxySettings.txt");
        public ProxySettings()
        {
            InitializeComponent();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
   
            if (chkDefaultProxy.Checked)
            {
                Utilities.WriteProxySettingsFile(ProxySettingsFilePath, "", "", "", "", "", chkDefaultProxy.Checked);
            }
            else
            {
                if (!chkDefaultProxy.Checked && string.IsNullOrWhiteSpace(txtProxyIP.Text))
                {
                    MessageBox.Show("Proxy IP is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Utilities.WriteProxySettingsFile(ProxySettingsFilePath, txtProxyIP.Text.Trim(), txtPort.Text.Trim(), txtUserName.Text.Trim(), txtPassword.Text.Trim(), txtDomain.Text.Trim(), chkDefaultProxy.Checked);
            }
           
            System.Windows.Forms.Application.DoEvents();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPort_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the input
            }
        }

        private void txtPort_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void chkDefaultProxy_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDefaultProxy.Checked)
                EnableDisableControls(false);
            else
                EnableDisableControls(true);
        }

        private void EnableDisableControls(bool enabledOption)
        {
            txtProxyIP.Enabled = enabledOption;
            txtPort.Enabled = enabledOption;
            txtUserName.Enabled = enabledOption;
            txtPassword.Enabled = enabledOption;
            txtDomain.Enabled = enabledOption;
        }

        private void ProxySettings_Load(object sender, EventArgs e)
        {
            if (File.Exists(ProxySettingsFilePath))
            {
                ProxySettingStored proxySettingsStored = Utilities.DecryptProxyFromFile(ProxySettingsFilePath);
                if (proxySettingsStored != null)
                {
                    if (proxySettingsStored.DefaultProxy)
                    {
                        chkDefaultProxy.Checked = proxySettingsStored.DefaultProxy;
                        txtProxyIP.Text = "";
                        txtPort.Text = "";
                        txtUserName.Text = "";
                        txtPassword.Text = "";
                        txtDomain.Text = "";
                    }
                    else
                    {
                        txtProxyIP.Text = proxySettingsStored.ProxyIP;
                        txtPort.Text = proxySettingsStored.Port;
                        txtUserName.Text = proxySettingsStored.UserName;
                        txtPassword.Text = proxySettingsStored.Password;
                        txtDomain.Text = proxySettingsStored.Domain;
                        chkDefaultProxy.Checked = proxySettingsStored.DefaultProxy;
                    }
                }

            }
        }
    }
}
