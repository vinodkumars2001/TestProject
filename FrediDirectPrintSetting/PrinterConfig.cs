using FrediDirectPrintSettings.FrediDirectPrintSettingBL;
using System;
using System.IO;
using System.IO.Ports;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static FrediDirectPrintSettings.FrediDirectPrintSettingBL.FrediPrinterServiceInstall;

namespace FrediDirectPrintSettings
{
    public partial class PrinterConfig : Form
    {
        //public string filePath;
        // public int action;

        string packingStationCode;
        string apiUrl;
        double height, width;
        bool proxyStatus;
        string sPortName = "";
        string webSocketUrl = "";
        WeightScaleSettings objWeightScaleSettings;

        private string SettingsPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "Settings.txt");
        private string ProxySettingsPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "ProxySettings.txt");

        private string InstallServiceScriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bin", "service-manager.ps1");

        public PrinterConfig()
        {
            InitializeComponent();
            WeightScaleSettingsInitialization();
        }

        private async void btnOk_Click(object sender, EventArgs e)
        {
            bool printerValidated = false;


            //string filePath = AppDomain.CurrentDomain.BaseDirectory;
            //string path = filePath + "bin\\Settings.txt";

            //Check API URL is valid
            if (txtAPIUrl.Text.Trim() == "")
            {
                MessageBox.Show("Not a valid API URL");
                return;
            }

            //Check API KEY is valid
            //if (txtPackingStationCode.Text.Trim() == "")
            //{
            //    MessageBox.Show("Not a valid API Key");
            //    return;
            //}

            var packingStationCodes = txtPackingStationCode.Text
                .Split(new[] { '\r', '\n', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(code => code.Trim())
                .Where(code => !string.IsNullOrEmpty(code))
                .ToList();

            //Check Packing Station Code(s) is valid
            if (packingStationCodes.Count == 0)
            {
                MessageBox.Show("Not a valid API Key");
                return;
            }


            string clientAppKey = "", ProxyStatus = "";
            //if (File.Exists(SettingsPath))
            //{
            //    //DecryptFromFile(path, out apiUrl, out packingStationCode, out clientAppKey, out proxyStatus, out height, out width);
            //    ApiSettings apiSettings = CUtilities.DecryptAPISettingFromFile(SettingsPath);
            //    if (apiSettings != null)
            //    {
            //        clientAppKey = apiSettings.ClientAppKey;
            //    }
            //}
            //else
            //    clientAppKey = CUtilities.GenerateClientSecret();

            clientAppKey = File.Exists(SettingsPath)
                            ? Utilities.DecryptAPISettingFromFile(SettingsPath)?.ClientAppKey ?? ""
                            : Utilities.GenerateClientSecret();



            //Check Heigth  is valid
            double heightValue;
            if (double.TryParse(txtHeight.Text.Trim(), out heightValue))
            {
                height = heightValue;
            }
            else
            {
                MessageBox.Show("Not a valid Heigth");
                return;
            }

            //Check Weight  is valid
            double widthValue;
            if (double.TryParse(txtWidth.Text.Trim(), out widthValue))
            {
                width = widthValue;
            }
            else
            {
                MessageBox.Show("Not a valid Width");
                return;
            }

            if (string.IsNullOrEmpty(txtWebsocketUrl.Text.Trim()))
            {
                MessageBox.Show("WebsocketUrl empty");
                return;
            }

            packingStationCode = txtPackingStationCode.Text.Trim();
            apiUrl = txtAPIUrl.Text.Trim();
            proxyStatus = chkProxyEnable.Checked;


            sPortName = portNameComboBox.SelectedItem?.ToString() ?? "";
            webSocketUrl = txtWebsocketUrl.Text.Trim();


            if (proxyStatus)
            {
                if (!File.Exists(ProxySettingsPath))
                {
                    //Handle this case if no proxy details given and proxy is enabled
                    MessageBox.Show("Enter the Proxy Details");
                    ProxySettings frmProxySettingConfig = new ProxySettings();
                    frmProxySettingConfig.TopMost = true;
                    DialogResult dgProxyShow = frmProxySettingConfig.ShowDialog();
                    System.Windows.Forms.Application.DoEvents();

                    // Check if user clicked OK, otherwise return
                    if (dgProxyShow != DialogResult.OK)
                    {
                        MessageBox.Show("Proxy settings are required to proceed.");
                        return; // Exit the function if the user cancels
                    }

                }
            }
            string packingStations= string.Join(",", packingStationCodes);

            Utilities.WriteSettingsFile(SettingsPath, apiUrl, packingStations, clientAppKey, proxyStatus.ToString(), height, width,
                                        sPortName,
                                        webSocketUrl,
                                        objWeightScaleSettings.Parity.ToString(),
                                        objWeightScaleSettings.DataBits,
                                        objWeightScaleSettings.StopBits.ToString());

            //action = 1;





            HttpClientHandler ProxyClientHandler = Utilities.CreateProxyHandler(SettingsPath);

            using (HttpClient client = new HttpClient(ProxyClientHandler))
            {
                try
                {
                    var authToken = Convert.ToBase64String(Encoding.UTF8.GetBytes(Utilities.TokenKey));
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", authToken);

                    // Validate all packing station codes
                    bool allValid = true;
                    foreach (var code in packingStationCodes)
                    {
                        var PackingStationCodeData = new
                        {
                            PackingStationCode = code
                        };

                        var json = Newtonsoft.Json.JsonConvert.SerializeObject(PackingStationCodeData);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var response = await client.PostAsync(apiUrl + "/api/printers/validate-key", content);
                        if (response.IsSuccessStatusCode)
                        {
                            var responseContent = await response.Content.ReadAsStringAsync();
                            bool valid = Convert.ToBoolean(responseContent);
                            if (!valid)
                            {
                                MessageBox.Show($"Packing Station Code '{code}' is not valid.");
                                allValid = false;
                                break;
                            }
                        }
                        else
                        {
                            MessageBox.Show($"Packing Station Code '{code}' is not valid.");
                            allValid = false;
                            break;
                        }
                    }

                    if (allValid)
                    {
                        printerValidated = true;
                        MessageBox.Show("Printer setting updated.");
                    }
                    else
                    {
                        printerValidated = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Printer setting not valid." + ex.Message);
                    printerValidated = false;
                    //action = 0;
                }
            }

            #region FREDI Printer Service Installation

            FrediPrinterServiceInstall.RunServiceAction(InstallServiceScriptPath, "Install", "FrediDirectPrintService", "BEOFredi Direct Printing Service", AppDomain.CurrentDomain.BaseDirectory + "FrediDirectPrint.exe", "This is a service for printing the label direct");
            #endregion
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProxySettings_Click(object sender, EventArgs e)
        {
            ProxySettings proxySettingsForm = new ProxySettings();
            proxySettingsForm.ShowDialog();
        }

        private void PrinterConfig_Load(object sender, EventArgs e)
        {


            if (File.Exists(SettingsPath))
            {

                ApiSettings apiSettings = Utilities.DecryptAPISettingFromFile(SettingsPath);
                WeightScaleSettingsInitialization(sPortName);
                txtAPIUrl.Text = apiSettings.APIUrl;
                txtPackingStationCode.Text = apiSettings.PackingStationCode;
                txtHeight.Text = apiSettings.Height.ToString();
                txtWidth.Text = apiSettings.Width.ToString();
                txtWebsocketUrl.Text = apiSettings.WebSocketUrl;

                proxyStatus = Convert.ToBoolean(apiSettings.ProxyStatus);

                //chkProxyEnable.CheckedChanged -= chkProxyEnable_CheckedChanged;
                if (proxyStatus)
                {
                    chkProxyEnable.Checked = true;
                    btnProxySettings.Visible = true;
                }
                else
                {
                    chkProxyEnable.Checked = false;
                    btnProxySettings.Visible = false;
                }
                // chkProxyEnable.CheckedChanged += chkProxyEnable_CheckedChanged;
            }
        }

        private void chkProxyEnable_CheckedChanged(object sender, EventArgs e)
        {
            if (chkProxyEnable.Checked)
                btnProxySettings.Visible = true;
            else
                btnProxySettings.Visible = false;
        }

        private void txtWidth_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utilities.AllowOnlyDecimalInput(sender, e);
        }

        private void txtHeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            Utilities.AllowOnlyDecimalInput(sender, e);
        }

        private void btnUnistallService_Click(object sender, EventArgs e)
        {
            FrediPrinterServiceInstall.RunServiceAction(InstallServiceScriptPath, "Uninstall", "FrediDirectPrintService", "BEOFredi Direct Printing Service", AppDomain.CurrentDomain.BaseDirectory + "FrediDirectPrint.exe", "This is a service for printing the label direct");
            MessageBox.Show("To Remove the entire application,  Unistall from the Control Panel");
            this.Close();



        }

        private void txtAPIUrl_TextChanged(object sender, EventArgs e)
        {
            txtWebsocketUrl.Text = txtAPIUrl.Text;
        }
        private void WeightScaleSettingsInitialization(string savedPortName = "")
        {
            string Path = SettingsPath;
            objWeightScaleSettings = new WeightScaleSettings();

            if (File.Exists(Path))
            {
                objWeightScaleSettings.PortNameCollection = SerialPort.GetPortNames();
                portNameComboBox.DataSource = objWeightScaleSettings.PortNameCollection;
                if (objWeightScaleSettings.PortNameCollection.Length > 0)
                {
                    lblWeightError.Text = "";
                    objWeightScaleSettings.PortName = portNameComboBox.Items[0].ToString();
                    // Use savedPortName if provided, otherwise use first port
                    portNameComboBox.SelectedIndex = !string.IsNullOrEmpty(savedPortName) && portNameComboBox.FindStringExact(savedPortName) > -1
                        ? portNameComboBox.FindStringExact(savedPortName)
                        : 0;
                }
                else
                {
                    lblWeightError.ForeColor = Color.Red;
                    lblWeightError.Text = "Waage nicht angeschlossen... ";
                }
            }
            else
            {
                objWeightScaleSettings.PortNameCollection = SerialPort.GetPortNames();
                portNameComboBox.DataSource = objWeightScaleSettings.PortNameCollection;
                if (objWeightScaleSettings.PortNameCollection.Length > 0)
                {
                    objWeightScaleSettings.PortName = portNameComboBox.Items[0].ToString();
                    portNameComboBox.SelectedIndex = 0;
                    UpdateBaudRateCollection();
                }
                else
                {
                    lblWeightError.ForeColor = Color.Red;
                    lblWeightError.Text = "Waage nicht angeschlossen... ";
                }
            }
        }
        private SerialPort _serialPort;
        private void UpdateBaudRateCollection()
        {
            try
            {
                _serialPort = new SerialPort(objWeightScaleSettings.PortName);
                _serialPort.Open();
                object p = _serialPort.BaseStream.GetType().GetField("commProp", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(_serialPort.BaseStream);
                Int32 dwSettableBaud = (Int32)p.GetType().GetField("dwSettableBaud", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(p);

                _serialPort.Close();
                objWeightScaleSettings.UpdateBaudRateCollection(dwSettableBaud);
            }
            catch { }
        }

    }
}
