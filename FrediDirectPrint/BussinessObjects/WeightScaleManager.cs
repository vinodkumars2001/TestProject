using System;
using System.IO.Ports;
using System.Linq;

namespace FrediDirectPrint.BussinessObjects
{
    public class WeightScaleManager
    {

        private SerialPort _weightSerialPort;
        private double _lastWeight = 0;

        // Event triggered when weight changes and is > 0
        public event Action<double>? WeightChanged;

        public void StartWeightReader(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
        {
            string[] ports = SerialPort.GetPortNames();
            if (!ports.Contains(portName))
            {
                Console.WriteLine($"Port {portName} not found. Available ports: {string.Join(", ", ports)}");
                return;
            }

            _weightSerialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
            _weightSerialPort.DataReceived += WeightSerialPort_DataReceived;
            //try
            //{
                //if (IsPortAvailable(portName, baudRate, parity, dataBits, stopBits))
                _weightSerialPort.Open();
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"Failed to open port {portName} at {baudRate} baud, parity {parity}, data bits {dataBits}, stop bits {stopBits}: {ex.Message}");
            //}
        }
        public static bool IsPortAvailable(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
        {
            using (var testPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits))
            {
                try
                {
                    testPort.Open();
                    testPort.Close();
                    return true;
                }
                catch (UnauthorizedAccessException)
                {
                    return false;
                }
                catch (IOException)
                {
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }


        private void WeightSerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _weightSerialPort.ReadExisting();
                double newWeight = ParseWeight(data);
                if (newWeight > 0 && newWeight != _lastWeight)
                {
                    _lastWeight = newWeight;
                    WeightChanged?.Invoke(_lastWeight);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private double ParseWeight(string data)
        {
            double result = 0;
            string sWeight = "";
            string sUnit = "";
            if (data.ToLower().Contains("kg"))
            {
                sUnit = "kg";
                var parts = data.ToLower().Split(new[] { "kg" }, StringSplitOptions.None);
                foreach (var c in parts[0])
                    if (char.IsDigit(c) || c == '.' || c == ',') sWeight += c;
            }
            else if (data.ToLower().Contains("g"))
            {
                sUnit = "g";
                var parts = data.ToLower().Split(new[] { "g" }, StringSplitOptions.None);
                foreach (var c in parts[0])
                    if (char.IsDigit(c) || c == '.' || c == ',') sWeight += c;
            }
            sWeight = sWeight.Replace('.', ',');
            if (double.TryParse(sWeight, out double dWeigth))
                result = sUnit == "g" ? dWeigth / 1000 : dWeigth;
            return result;
        }
       
    }
}
