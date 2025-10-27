using System.IO.Ports;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FrediDirectPrintSettings.FrediDirectPrintSettingBL
{
    public class Utilities
    {
        //Variables for Encryption
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("BeoSoftwarebeofredi2025345678901"); // 32-byte key
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456"); // 16-byte IV
        public static readonly string TokenKey = "BeoSoftware:5v?2Pg*Md]Py8GG4";

        public static ApiSettings DecryptAPISettingFromFile(string filePath)
        {
            var settings = new ApiSettings();

            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (FileStream fs = new FileStream(filePath, FileMode.Open))
                using (CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader reader = new StreamReader(cs))
                {
                    settings.APIUrl = reader.ReadLine();
                    settings.PackingStationCode = reader.ReadLine();
                    settings.ClientAppKey = reader.ReadLine();
                    settings.ProxyStatus = Convert.ToBoolean(reader.ReadLine());
                    settings.Height = Convert.ToDouble(reader.ReadLine());
                    settings.Width = Convert.ToDouble(reader.ReadLine());

                    settings.PortName = reader.ReadLine();
                  settings.WebSocketUrl = reader.ReadLine();
                }
            }
            return settings;
        }

        public static ProxySettingStored DecryptProxyFromFile(string path)
        {
            var settings = new ProxySettingStored();

            using (Aes aes = Aes.Create())
            {
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = Key;
                aes.IV = IV;

                using (FileStream fs = new FileStream(path, FileMode.Open))
                using (CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader reader = new StreamReader(cs))
                {
                    settings.DefaultProxy = Convert.ToBoolean(reader.ReadLine());
                    settings.ProxyIP = reader.ReadLine();
                    settings.Port = reader.ReadLine();
                    settings.UserName = reader.ReadLine();
                    settings.Password = reader.ReadLine();
                    settings.Domain = reader.ReadLine();

                }
            }
            return settings;
        }
        public static string GenerateClientSecret(int keyLength = 64)
        {
            byte[] keyBytes = new byte[keyLength];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(keyBytes);
            }

            return Convert.ToBase64String(keyBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_'); // URL-safe Base64
        }
        public static void WriteSettingsFile(string path, string apiUrl, string packingStationCode, string clientAppKey, 
            string proxyActivated, double heightValue, double widthValue, string portName,string webSocketUrl, 
            string parity,int dataBits,string stopBits)
        {

            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                string directoryPath = Path.GetDirectoryName(path);
                
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                using (FileStream fs = new FileStream(path, FileMode.Create))
                using (CryptoStream cs = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (StreamWriter writer = new StreamWriter(cs))
                {
                    writer.WriteLine(apiUrl);
                    writer.WriteLine(packingStationCode);
                    writer.WriteLine(clientAppKey);
                    writer.WriteLine(proxyActivated);
                    writer.WriteLine(heightValue.ToString());
                    writer.WriteLine(widthValue.ToString());

                    writer.WriteLine(portName); // Save port name
                    writer.WriteLine(webSocketUrl); // Save WebSocket URL
                    writer.WriteLine("9600"); // Baud rate (hardcoded)
                    writer.WriteLine(parity); // Parity
                    writer.WriteLine(dataBits.ToString()); // Data bits
                    writer.WriteLine(stopBits); // Stop bits
                }
            }
        }


        public static HttpClientHandler CreateProxyHandler(string exePath)
        {
           // string exeDirectory = sPath;

            HttpClientHandler handler = new HttpClientHandler();
            NetworkCredential objNC;
            var proxyFile = Path.Combine(exePath, "Bin", "ProxySettings.txt");


            if (File.Exists(proxyFile))
            {
                ProxySettingStored proxySettings = DecryptProxyFromFile(proxyFile);
                if (proxySettings.DefaultProxy)
                {
                    // Use the system-wide proxy settings
                    handler.UseProxy = true;
                    System.Net.IWebProxy iwpxy = WebRequest.GetSystemWebProxy();

                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(proxySettings.UserName ))
                    {
                        if (proxySettings.Domain != "")
                            objNC = new NetworkCredential(proxySettings.UserName, proxySettings.Password, proxySettings.Domain);
                        else
                            objNC = new NetworkCredential(proxySettings.UserName, proxySettings.Password);
                    }
                    else
                        objNC = new NetworkCredential();

                    string sProxyAdd = "http://" + proxySettings.ProxyIP.Trim() + ":" + proxySettings.Port.ToString().Trim();
                    WebProxy objWebProxy = new WebProxy(sProxyAdd)
                    {
                        Credentials = objNC
                    };
                    // Set the proxy to the handler
                    handler.UseProxy = true;
                    handler.Proxy = objWebProxy;
                }
            }
            else
                handler.UseProxy = false;

            return handler;
        }

        public static void WriteProxySettingsFile(string path, string proxyIP, string port, string userName, string password, string domain, bool defaultProxy)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = Key;
                aes.IV = IV;

                using (FileStream fs = new FileStream(path, FileMode.Create))
                using (CryptoStream cs = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (StreamWriter writer = new StreamWriter(cs))
                {
                    writer.WriteLine(defaultProxy);
                    writer.WriteLine(proxyIP);
                    writer.WriteLine(port);
                    writer.WriteLine(userName);
                    writer.WriteLine(password);
                    writer.WriteLine(domain);

                }
            }

        }

        public static void AllowOnlyDecimalInput(object sender, KeyPressEventArgs e)
        {
            if (sender is TextBox txt)
            {
                // Allow digits, control characters (e.g., Backspace), and one decimal point
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                }

                // Only allow one decimal point
                if (e.KeyChar == '.' && txt.Text.Contains('.'))
                {
                    e.Handled = true;
                }
            }
        }
    }
    public class ProxySettingStored
    {
        public string ProxyIP { get; set; }
        public string Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Domain { get; set; }
        public bool DefaultProxy { get; set; }
    }
    public class ApiSettings
    {
        public string APIUrl { get; set; }
        public string PackingStationCode { get; set; }
        public string ClientAppKey { get; set; }
        public bool ProxyStatus { get; set; }
        public double Height { get; set; }
        public double Width { get; set; }

        public string PortName { get; set; }
        public string WebSocketUrl { get; set; }
       

    }

}
