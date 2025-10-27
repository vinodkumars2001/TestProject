using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Drawing.Printing;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Linq;
using RawPrint.NetStd;
using iTextSharp.text.pdf;
using System.Text.Json;
using System.IO.Compression;
using iTextSharp.awt.geom;
using FrediDirectPrint.BussinessObjects;
using System.IO.Ports;
using System.Drawing;
using Google.Protobuf.WellKnownTypes;
using Enum = System.Enum;

namespace FrediDirectPrint
{
    public class DirectPrintWorker : BackgroundService
    {
        private readonly ILogger<DirectPrintWorker> _logger;
        private readonly IConfiguration _configuration;

        private readonly string _pathError;
        private readonly string _pathLog;
        private readonly string _directPrintFolder;
        private readonly string _settingsFile;
        private readonly string _secretkey;

        private static readonly byte[] Key = Encoding.UTF8.GetBytes("BeoSoftwarebeofredi2025345678901");
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456");

        private string _packingStationCode = "";
        private string _apiUrl = "";
        private string _clientAppKey = "";// "Gesbd7MOnc0nf3jskgdxfe9xK8AqVoCBxhd1YNBkAFAUDnzTD13QOVAMq8IGq5UcOOqkqKMuTWVXz5gpeug";
        private double _height, _width;
        private string _portName ="";
        private string _websocketUrl= ""; 
        private int _baudRate = 0;
        private string _parity = "";
        private int _dataBits = 0;
        private string _stopBits = "";


        private DateTime _nextPrinterExport = DateTime.Now;
        private DateTime _nextDirectPrintRun = DateTime.Now;

        private List<string> _printers = new List<string>();
        private WeightScaleManager _weightScaleManager;

        //private readonly string _webSocketUrl;

        public DirectPrintWorker(ILogger<DirectPrintWorker> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;

            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            _pathError = Path.Combine(baseDirectory, "Bin", "LogFile", "Error");
            _pathLog = Path.Combine(baseDirectory, "Bin", "LogFile", "Log");
            _directPrintFolder = Path.Combine(baseDirectory, "Bin", "Print");
            _settingsFile = Path.Combine(baseDirectory, "Bin", "Settings.txt");
            _secretkey = Path.Combine(baseDirectory, "Bin", "secret.env");
            //_webSocketUrl =_configuration.GetConnectionString("WebSocketUrl") ?? "";

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Direct Print Worker Service started");
            WriteToLogFile("Direct Print Worker Service started");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ConnectAndListenAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in main execution loop");
                    WriteToErrorFile($"Main execution error : {ex.Message}");
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                _logger.LogWarning("WebSocket disconnected, retrying in 5 seconds...");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }

        private async Task ConnectAndListenAsync(CancellationToken stoppingToken)
        {
          
            using var webSocket = new ClientWebSocket();
            int? printId = null;
            try
            {
               
                if (File.Exists(_settingsFile))
                {
                    DecryptFromFile(
                        _settingsFile,
                        out _apiUrl,
                        out _packingStationCode,
                        out _clientAppKey,
                        out string proxyStatus,
                        out _height,
                        out _width,
                        out _portName,
                        out _websocketUrl,
                        out _baudRate,
                        out _parity,
                        out _dataBits,
                        out _stopBits
                    );
                }
               
                //string websocketurl = _websocketUrl;
                //var index = _websocketUrl.IndexOf(':');
                //var parts = index >= 0 ? new[] { websocketurl[..index].Trim(), websocketurl[(index + 1)..].TrimStart() } : new[] { websocketurl, "" };

                //websocketurl = "ws:" + parts[1].TrimEnd('/') + "/ws";
                //websocketurl = "ws://localhost:6250/ws";

                var wsUrl = $"{_websocketUrl}";
              
                await webSocket.ConnectAsync(new Uri(wsUrl), CancellationToken.None);
              
                if (webSocket.State != WebSocketState.Open)
                {
                    _logger.LogError("WebSocket connection failed");
                    WriteToErrorFile("WebSocket connection failed");
                    return;
                }
              
                _logger.LogInformation("Connected to WebSocket successfully");
                WriteToLogFile("Connected to WebSocket successfully");

                try
                {
                    Parity parityEnum = Enum.Parse<Parity>(_parity);
                    StopBits stopBitsEnum = Enum.Parse<StopBits>(_stopBits);

                    if (_weightScaleManager == null)
                    {
                        _weightScaleManager = new WeightScaleManager();
                        _weightScaleManager.StartWeightReader(_portName, _baudRate, parityEnum, _dataBits, stopBitsEnum);

                        // Subscribe to weight changed event
                        _weightScaleManager.WeightChanged += async (weight) =>
                        {
                            if (weight > 0 && webSocket.State == WebSocketState.Open)
                            {
                                var weightMessage = new WsMessage
                                {
                                    type = "weight",
                                    message = weight.ToString("F3"),
                                    clientId = _clientAppKey
                                };
                                string json = JsonSerializer.Serialize(weightMessage);
                                var bytes = Encoding.UTF8.GetBytes(json);
                                await webSocket.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
                                WriteToLogFile($"Weight sent via WebSocket: {weight:F3}");
                            }
                        };
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error initializing weight scale manager");
                    WriteToErrorFile("Weight scale initialization error");
                }
               
                var buffer = new byte[4096];
                while (webSocket.State == WebSocketState.Open && !stoppingToken.IsCancellationRequested)
                {
              
                    try
                    {
                        // Export printers every 30 minutes
                        // Parse multiple packing station codes
                        var packingStationCodes = _packingStationCode
                            .Split(new[] { '\r', '\n', ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(code => code.Trim())
                            .Where(code => !string.IsNullOrEmpty(code))
                            .ToList();

                        if (DateTime.Now > _nextPrinterExport)
                        {
                            _nextPrinterExport = DateTime.Now.AddMinutes(30);
                            var printersList = new List<PrintersList>();
                            _printers.Clear();

                            foreach (var code in packingStationCodes)
                            {
                                foreach (string printerName in PrinterSettings.InstalledPrinters)
                                {
                                    printersList.Add(new PrintersList
                                    {
                                        printerName = printerName,
                                        packingStationDomain = code,
                                        printerUniqueKey = _clientAppKey
                                    });
                                    if (!_printers.Contains(printerName))
                                        _printers.Add(printerName);
                                }
                            }
                            await ExportPrinters(printersList, _apiUrl);
                        }
                        // Run DirectPrintFile every 30 seconds
                        if (DateTime.Now > _nextDirectPrintRun)
                        {
                            _nextDirectPrintRun = DateTime.Now.AddSeconds(30);
                            await DirectPrintFile(_printers, _height, _width);
                        }


                        var receiveTask =  webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), stoppingToken);
                        //WriteToLogFile("Before print");

                        // Task.WhenAny waits for whichever finishes first:
                        //receiveTask(a message arrives).
                        //Task.Delay(2700000)(45 minutes since the ngnix server is set to 1 hour timeout).
                        //completed will be whichever task finished first.

                        var completed = await Task.WhenAny(receiveTask, Task.Delay(2700000, stoppingToken));// 45 minutes in ms (45 * 60 * 1000 = 2700000 )

                        //If the receiveTask did not finish first → that means no message was received within 45 minutes.
                        if (completed != receiveTask)
                        {
                            // Timeout – reconnect
                          
                            WriteToLogFile("WebSocket receive timeout, reconnecting...");
                            break;
                        }

                        var result = await receiveTask;

                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            WriteToLogFile("WebSocket connection closed by server");
                            break;
                        }



                        if (result.MessageType == WebSocketMessageType.Text)
                        {
                            string jobJson = Encoding.UTF8.GetString(buffer, 0, result.Count);
                            var printJob = JsonSerializer.Deserialize<WsMessage>(jobJson);
                            if (printJob != null && printJob.type == "print" && printJob.clientId== _clientAppKey)
                            {
                                if (int.TryParse(printJob.message, out int parsedPrintId))
                                {
                                    printId = parsedPrintId;
                                    await DirectPrintAPI(_apiUrl, parsedPrintId);
                                    await DirectPrintFile(_printers, _height, _width);
                                }
                            }
                        }
                        else if (result.MessageType == WebSocketMessageType.Close)
                        {
                            //await DirectPrintAPILog(_apiUrl, printId ?? 0, "WebSocket connection closed by server");
                            _logger.LogInformation("WebSocket connection closed by server");
                            WriteToLogFile("WebSocket connection closed by server");
                            break;
                        }
                    }
                    catch (WebSocketException wsEx)
                    {
                        await DirectPrintAPILog(_apiUrl, printId ?? 0, "WebSocket error occurred");
                        _logger.LogError(wsEx, "WebSocket error occurred");
                        WriteToErrorFile("WebSocket error occurred");
                        break;
                    }
                    catch (Exception ex)
                    {
                        await DirectPrintAPILog(_apiUrl, printId ?? 0, "Exception in Direct Print:" + ex.Message);
                        WriteToErrorFile("Exception in Direct Print ::" + ex.Message);
                    }
                   
                }
            }
            catch (Exception ex)
            {
                await DirectPrintAPILog(_apiUrl, printId ?? 0, "WebSocket connection error");
                _logger.LogError(ex, "WebSocket connection error");
                WriteToErrorFile($"WebSocket error: {ex.Message}");
            }
        }
        private async Task ExportPrinters(List<PrintersList> printersList, string apiUrl)
        {
            try
            {
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        "Basic", Convert.ToBase64String(Encoding.Default.GetBytes("BeoSoftware:5v?2Pg*Md]Py8GG4"))
                    );

                var json = System.Text.Json.JsonSerializer.Serialize(printersList);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync($"{apiUrl}/api/printers/printers", content);
                response.EnsureSuccessStatusCode();

                _logger.LogInformation("Printers exported successfully");
                WriteToLogFile("Printers exported successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ExportPrinters");
                WriteToErrorFile($"Export printers error: {ex.Message}");
            }
        }

        public static void DecryptFromFile(
        string filePath,
        out string sAPIUrl,
        out string sAppKey,
        out string sClientAppKey,
        out string sProxyStatus,
        out double dHeight,
        out double dWidth,
        out string portName,
        out string websocketUrl,
        out int baudRate,
        out string parity,
        out int dataBits,
        out string stopBits)
        {
            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = Key;
                    aes.IV = IV;

                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    using (CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (StreamReader reader = new StreamReader(cs))
                    {
                        sAPIUrl = reader.ReadLine();
                        sAppKey = reader.ReadLine();
                        sClientAppKey = reader.ReadLine();
                        sProxyStatus = reader.ReadLine();
                        dHeight = Convert.ToDouble(reader.ReadLine());
                        dWidth = Convert.ToDouble(reader.ReadLine());
                        portName = reader.ReadLine();
                        websocketUrl = reader.ReadLine();
                        baudRate = int.Parse(reader.ReadLine());
                        parity = reader.ReadLine();
                        dataBits = int.Parse(reader.ReadLine());
                        stopBits = reader.ReadLine();
                    }
                }
            }
            catch(Exception ex)
            {
                throw;
            }

        }
        //private void EncryptIronKey(string plainText)For env file Encryption
        //{
        //    using (Aes aes = Aes.Create())
        //    {
        //        aes.Key = Key;
        //        aes.IV = IV;

        //        using (FileStream fs = new FileStream(_secretkey, FileMode.Create))
        //        using (CryptoStream cs = new CryptoStream(fs, aes.CreateEncryptor(), CryptoStreamMode.Write))
        //        using (StreamWriter writer = new StreamWriter(cs))
        //        {
        //            writer.WriteLine(plainText);
        //        }
        //    }
        //}

        private static string DecryptIronKey(string encryptedFilePath)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (FileStream fs = new FileStream(encryptedFilePath, FileMode.Open))
                using (CryptoStream cs = new CryptoStream(fs, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader reader = new StreamReader(cs))
                {
                    return reader.ReadLine()?.Trim() ?? string.Empty;
                }
            }
        }
        private async Task DirectPrintFile(List<string> arrPrinterList, double dHeight, double dWidth)
        {
            try
            {
                DirectoryInfo dinfo = new DirectoryInfo(_directPrintFolder);
                if (File.Exists(_secretkey))
                {
                    var ironPdfLicenseKey = DecryptIronKey(_secretkey);
                    if (!string.IsNullOrEmpty(ironPdfLicenseKey))
                    {
                        IronPdf.License.LicenseKey = ironPdfLicenseKey;
                    }
                }

                foreach (FileInfo file in dinfo.GetFiles())
                {
                    string sPrinterName = "";
                    int iCustomPrinter = 0;
                    string[] sFilenameSplit = file.Name.Split('_');
                    if (sFilenameSplit.Length > 0)
                    {
                        try
                        {
                            foreach (string sPrinter in arrPrinterList)
                            {
                                if (RemoveSpecialCharacters(sPrinter).ToLower() == sFilenameSplit[1].ToLower())
                                {
                                    sPrinterName = sPrinter;
                                }
                            }
                            if (sFilenameSplit.Length > 2 && Convert.ToInt16(sFilenameSplit[2].ToString()) == 1)
                                iCustomPrinter = 1;
                        }
                        catch { }
                        if (string.IsNullOrEmpty(sPrinterName) && arrPrinterList.Count > 0)
                            sPrinterName = arrPrinterList[0];
                    }

                    if (!string.IsNullOrEmpty(sPrinterName))
                    {
                        string filePath = Path.Combine(_directPrintFolder, file.Name);
                        try
                        {
                            if (file.Extension.ToLower() == ".pdf")
                            {
                                if (File.Exists(filePath))
                                {

                                    if (iCustomPrinter == 1)
                                    {
                                        byte[] bytes = File.ReadAllBytes(filePath);
                                        using (var reader = new PdfReader(new MemoryStream(bytes)))
                                        using (var stamper = new PdfStamper(reader, new FileStream(filePath, FileMode.Create)))
                                        {
                                            for (int x = 1; x <= reader.NumberOfPages; x++)
                                            {
                                                PdfDictionary pagedict = reader.GetPageN(x);
                                                PdfArray mediabox = pagedict.GetAsArray(PdfName.MEDIABOX);
                                                mediabox.Set(0, new PdfNumber(mediabox.GetAsNumber(0).IntValue - 10));
                                                mediabox.Set(1, new PdfNumber(mediabox.GetAsNumber(1).IntValue + 0));
                                                mediabox.Set(2, new PdfNumber(mediabox.GetAsNumber(2).IntValue + 0));
                                                mediabox.Set(3, new PdfNumber(mediabox.GetAsNumber(3).IntValue + 15));
                                            }
                                        }
                                        //IronPdf.License.LicenseKey = "IRONSUITE.SREEGANESH.RAJ.BEO.IN.17801-26543C3B15-EYY5Q-YIIL5C7WWRXA-LMBCXUYBRE53-5MDQ7BKVB76X-V2AEI5FA65AB-O5SGQYYTCMTR-WEVIMQQ6DORB-TAXNPM-TSCVBV36FL2QEA-DEPLOYMENT.TRIAL-JR7DYZ.TRIAL.EXPIRES.26.SEP.2025";
                                        using (var pdf = new IronPdf.PdfDocument(filePath))
                                        using (var printDocument = pdf.GetPrintDocument())
                                        {
                                            PaperSize paper = new PaperSize("A5", 421, 820);
                                            paper.RawKind = (int)PaperKind.A5Transverse;
                                            printDocument.DefaultPageSettings.PaperSize = paper;
                                            printDocument.DefaultPageSettings.Margins.Top = 130;
                                            printDocument.PrinterSettings.PrinterName = sPrinterName;
                                            printDocument.Print();
                                        }
                                        if (File.Exists(filePath))
                                            File.Delete(filePath);
                                    }
                                    else
                                    {
                                        //IronPdf.License.LicenseKey = "IRONSUITE.SREEGANESH.RAJ.BEO.IN.17801-26543C3B15-EYY5Q-YIIL5C7WWRXA-LMBCXUYBRE53-5MDQ7BKVB76X-V2AEI5FA65AB-O5SGQYYTCMTR-WEVIMQQ6DORB-TAXNPM-TSCVBV36FL2QEA-DEPLOYMENT.TRIAL-JR7DYZ.TRIAL.EXPIRES.26.SEP.2025";
                                        using (var pdf = new IronPdf.PdfDocument(filePath))
                                        using (var printDocument = pdf.GetPrintDocument())
                                        {
                                            PaperSize paper = new PaperSize("A5", Convert.ToInt32(dWidth * 100), Convert.ToInt32(dHeight * 100));
                                            printDocument.DefaultPageSettings.PaperSize = paper;
                                            printDocument.PrinterSettings.PrinterName = sPrinterName;
                                            printDocument.Print();
                                        }
                                        if (File.Exists(filePath))
                                            File.Delete(filePath);
                                    }
                                    WriteToLogFile($"{DateTime.Now:yyyy-MM-dd hh:mm:ss}::Sent to printer: {file.Name}");
                                }
                            }
                            else if (file.Extension.ToLower() == ".gif" || file.Extension.ToLower() == ".png")
                            {
                                string tempFile = Path.Combine(_directPrintFolder, DateTime.Now.ToString("yyyy-MM-dd-HH_mm_ss") + ".pdf");
                                using (var fs = new FileStream(tempFile, FileMode.Create))
                                {
                                    var pdfDoc = new iTextSharp.text.Document();
                                    PdfWriter.GetInstance(pdfDoc, fs);
                                    pdfDoc.Open();
                                    var img = iTextSharp.text.Image.GetInstance(filePath);
                                    img.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                                    img.RotationDegrees = 90;
                                    if (img.Height > img.Width)
                                    {
                                        float percentage = 700 / img.Height;
                                        img.ScalePercent(percentage * 100);
                                    }
                                    else
                                    {
                                        float percentage = 540 / img.Width;
                                        img.ScalePercent(percentage * 100);
                                    }
                                    pdfDoc.Add(img);
                                    pdfDoc.Close();
                                }
                                if (File.Exists(tempFile))
                                {
                                    IPrinter printer = new Printer();
                                    printer.PrintRawFile(sPrinterName, tempFile, "direct_print.pdf");
                                    File.Delete(tempFile);
                                }
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                WriteToLogFile($"{DateTime.Now:yyyy-MM-dd hh:mm:ss}::Sent to printer: {file.Name}");
                            }
                            else if (file.Extension.ToLower() == ".html")
                            {
                                // HTML printing logic not implemented
                            }
                            else
                            {
                                //if (file.Extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
                                //{
                                //    PrintTextFileWithFont(sPrinterName, filePath, "Times New Roman", 12f); // 12pt Times New Roman
                                //}
                                //else
                                //{
                                    IPrinter printer = new Printer();
                                    printer.PrintRawFile(sPrinterName, filePath, file.Extension.ToLower());
                                //}
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            WriteToErrorFile(ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToErrorFile(ex.Message);
            }
        }
        private void PrintTextFileWithFont(string printerName, string filePath, string fontName, float fontSize)
        {
            string textToPrint = File.ReadAllText(filePath);
            PrintDocument pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = printerName;
            pd.PrintPage += (sender, e) =>
            {
                using (Font font = new Font(fontName, fontSize))
                {
                    e.Graphics.DrawString(textToPrint, font, Brushes.Black, e.MarginBounds);
                }
            };
            pd.Print();
        }

        private async Task DirectPrintAPI(string sDirectPrintURL, int printId)
        {
            var objDirectPrintApi = new DirectPrintApi
            {
                printId = printId
            };

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Basic", Convert.ToBase64String(Encoding.Default.GetBytes("BeoSoftware:5v?2Pg*Md]Py8GG4"))
                );

            var json = System.Text.Json.JsonSerializer.Serialize(objDirectPrintApi);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync($"{sDirectPrintURL}/api/printers/direct-print", content);
            response.EnsureSuccessStatusCode();

            var responseBytes = await response.Content.ReadAsByteArrayAsync();

            if (!Directory.Exists(_directPrintFolder))
                Directory.CreateDirectory(_directPrintFolder);

            // Extract ZIP and save all files with unique names
            using var ms = new MemoryStream(responseBytes);
            using var archive = new ZipArchive(ms);
            foreach (var entry in archive.Entries)
            {
                string filePath = Path.Combine(_directPrintFolder, entry.Name);
                using var entryStream = entry.Open();
                using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                await entryStream.CopyToAsync(fileStream);
                WriteToLogFile($"Document ready to download: {entry.Name}");
            }

            //foreach (var entry in archive.Entries)
            //{
            //    string uniqueFileName = $"{Path.GetFileNameWithoutExtension(entry.Name)}_{Guid.NewGuid()}{Path.GetExtension(entry.Name)}";
            //    string filePath = Path.Combine(_directPrintFolder, uniqueFileName);
            //    using var entryStream = entry.Open();
            //    using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            //    await entryStream.CopyToAsync(fileStream);
            //    WriteToLogFile($"Document ready to download: {uniqueFileName}");
            //}
        }

        private async Task DirectPrintAPILog(string sDirectPrintURL, int printId, string printLog)
        {
            var objDirectPrintApi = new DirectPrintApi
            {
                printId = printId,
                printerLog = printLog
            };

            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Basic", Convert.ToBase64String(Encoding.Default.GetBytes("BeoSoftware:5v?2Pg*Md]Py8GG4"))
                );
            var json = System.Text.Json.JsonSerializer.Serialize(objDirectPrintApi);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.PatchAsync($"{sDirectPrintURL}/api/printers/direct-print", content);
            var responseString = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode && responseString.Trim().Equals("true", StringComparison.OrdinalIgnoreCase))
            {
                WriteToLogFile("DirectPrint log:" + printLog);
            }
            else
            {
                WriteToErrorFile("DirectPrintlog Failed");
            }
        }


        private void WriteToErrorFile(string message)
        {
            try
            {
                if (!Directory.Exists(_pathError))
                    Directory.CreateDirectory(_pathError);

                var filePath = Path.Combine(_pathError, $"{DateTime.Now:yyyy-MM-dd}.txt");
                using (var sw = new StreamWriter(filePath, true))
                {
                    sw.WriteLine($"{DateTime.Now}:::{message}");
                }
                DeleteErrorFile();
            }
            catch { }
        }
        private void DeleteErrorFile()
        {
            try
            {
                var dirInfo = new DirectoryInfo(_pathError);
                if (dirInfo.GetFiles().Length > 5)
                {
                    var deleteFile = dirInfo.GetFiles()
                                         .OrderByDescending(f => f.CreationTime)
                                         .First();
                    if (File.Exists(deleteFile.FullName))
                        File.Delete(deleteFile.FullName);
                }
            }
            catch { }
        }
        private void WriteToLogFile(string message)
        {
            try
            {
                if (!Directory.Exists(_pathLog))
                    Directory.CreateDirectory(_pathLog);

                var filePath = Path.Combine(_pathLog, $"{DateTime.Now:yyyy-MM-dd}.txt");
                using (var sw = new StreamWriter(filePath, true))
                {
                    sw.WriteLine($"{DateTime.Now}:::{message}");
                }
                DeleteLogFile();
            }
            catch { }
        }
        private void DeleteLogFile()
        {
            try
            {
                var dirInfo = new DirectoryInfo(_pathLog);
                if (dirInfo.GetFiles().Length > 5)
                {
                    var deleteFile = dirInfo.GetFiles()
                                         .OrderByDescending(f => f.CreationTime)
                                         .First();
                    if (File.Exists(deleteFile.FullName))
                        File.Delete(deleteFile.FullName);
                }
            }
            catch { }
        }

        public string RemoveSpecialCharacters(string name)
        {
            string newStr = Regex.Replace(name, @"[^0-9a-zA-Z]+", "");
            return Regex.Replace(newStr, @"\s+", "");
        }


    }

    public class DirectPrintApi
    {
        public int printId { get; set; }
        public string? printerLog { get; set; }
    }

    public class PrintersList
    {
        public string printerUniqueKey { get; set; }
        public string packingStationDomain { get; set; }
        public string printerName { get; set; }
    }
    public class WsMessage
    {
        public string clientId { get; set; }
        public string type { get; set; }
        public string message { get; set; }
    }

}
