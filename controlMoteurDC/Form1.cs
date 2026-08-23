using System.Globalization;
using System.IO.Ports;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.LinkLabel;

namespace controlMoteurDC
{
    public partial class Form1 : Form
    {
        private SerialPort? serialPort;
        private bool intentionalDisconnect = false; // a supprimer
        private bool autoReconnect = false;
        private string? preferredPort;
        private string receiveBuffer = "";
        private List<double> temperatures = new List<double>();
        private const int WINDOW_SIZE = 30;

        public Form1()
        {
            InitializeComponent();
            RefreshComPorts();
            chart1.Series["Series1"].Name = "Température";
            chart1.Series["Température"].ChartType = SeriesChartType.Line;
            chart1.Series["Température"].MarkerStyle = MarkerStyle.Circle;
            chart1.Series["Température"].MarkerSize = 10;
            chart1.ChartAreas["ChartArea1"].AxisX.Minimum = 0;
            chart1.ChartAreas["ChartArea1"].AxisY.Minimum = 15;
            chart1.ChartAreas["ChartArea1"].AxisY.Maximum = 30;
            chart1.ChartAreas["ChartArea1"].AxisX.Title = "Mesure";
            chart1.ChartAreas["ChartArea1"].AxisY.Title = "Température (°C)";
            //    chart1.Series["Température"].Points.AddXY(1, 20);
            //    chart1.Series["Température"].Points.AddXY(2, 22);
            buttonConnect.Visible = true;
            buttonDisconnect.Visible = false;
            // Timer de reconnexion
            reconnectTimer.Interval = 2000;
            reconnectTimer.Tick += ReconnectTimer_Tick;
        }
#region port com
        private bool ConnectSerialPort()
        {
            try
            {
                if (comboBoxPorts.SelectedItem == null)
                {
                    return false;
                }

                string portName = comboBoxPorts.SelectedItem.ToString()!;

                if (!SerialPort.GetPortNames().Contains(portName))
                {
                    return false;
                }

                preferredPort = portName;

                serialPort?.Dispose();

                serialPort = new SerialPort(portName, 115200);

                serialPort.DtrEnable = true;

                serialPort.DataReceived += SerialPort_DataReceived;

                serialPort.Open();

                intentionalDisconnect = false;
                autoReconnect = true;

                buttonConnect.Visible = false;
                buttonDisconnect.Visible = true;

                // On démarre la surveillance
                reconnectTimer.Start();

                return true;
            }
            catch
            {
                serialPort?.Dispose();
                serialPort = null;

                return false;
            }
        }
        private void DisconnectSerialPort()
        {
            if (serialPort != null)
            {
                try
                {
                    serialPort.DataReceived -= SerialPort_DataReceived;

                    if (serialPort.IsOpen)
                    {
                        serialPort.Close();
                    }

                    serialPort.Dispose();
                }
                catch
                {
                }

                serialPort = null;
            }

            buttonConnect.Visible = true;
            buttonDisconnect.Visible = false;
        }
        private void ReconnectTimer_Tick(object? sender, EventArgs e)
        {
            if (!autoReconnect)
            {
                return;
            }

            // Met à jour la liste des ports COM
            RefreshComPorts();

            string[] ports = SerialPort.GetPortNames();

            // -------------------------------------------------
            // CAS 1 : nous sommes actuellement connectés
            // -------------------------------------------------

            if (serialPort != null)
            {
                string currentPort = serialPort.PortName;

                bool portExists = ports.Contains(currentPort);

                if (!portExists)
                {
                    // Le XIAO a été physiquement débranché

                    DisconnectSerialPort();

                    labelTemperature.Text =
                        "Température : Arduino déconnecté";

                    return;
                }

                // Tout va bien
                if (serialPort.IsOpen)
                {
                    return;
                }
            }

            // -------------------------------------------------
            // CAS 2 : nous ne sommes plus connectés
            // -------------------------------------------------

            if (preferredPort != null &&
                ports.Contains(preferredPort))
            {
                comboBoxPorts.SelectedItem = preferredPort;

                if (ConnectSerialPort())
                {
                    labelTemperature.Text =
                        "Température : reconnexion OK";
                }
            }
        }
        private void RefreshComPorts()
        {
            string? currentPort = comboBoxPorts.SelectedItem?.ToString();
            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports);
            comboBoxPorts.Items.Clear();
            comboBoxPorts.Items.AddRange(ports);
            if (currentPort != null && ports.Contains(currentPort))
            {
                comboBoxPorts.SelectedItem = currentPort;
            }
            else if (ports.Length > 0)
            {
                comboBoxPorts.SelectedIndex = 0;
            }
        }
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (serialPort == null || !serialPort.IsOpen)
                {
                    return;
                }
                string data = serialPort.ReadExisting();
                receiveBuffer += data;
                while (receiveBuffer.Contains("\n"))
                {
                    int index = receiveBuffer.IndexOf("\n");
                    string line = receiveBuffer.Substring(0, index);
                    receiveBuffer = receiveBuffer.Substring(index + 1);
                    line = line.Trim();
                    string[] fields = line.Split(';');

                    if (fields.Length == 0)
                    {
                        continue;
                    }

                    string type = fields[0];

                    if (type == "TEMP")
                    {
                        if (fields.Length >= 2 &&
                            double.TryParse(
                                fields[1],
                                NumberStyles.Float,
                                CultureInfo.InvariantCulture,
                                out double temperature))
                        {
                            temperatures.Add(temperature);

                            Invoke(() =>
                            {
                                labelTemperature.Text =
                                    "Température : " +
                                    temperature.ToString("0.0") +
                                    " °C";

                                labelSamples.Text =
                                    "Mesures : " +
                                    temperatures.Count;

                                var series =
                                    chart1.Series["Température"];

                                series.Points.AddXY(
                                    temperatures.Count,
                                    temperature);

                                if (series.Points.Count > WINDOW_SIZE)
                                {
                                    series.Points.RemoveAt(0);
                                }

                                chart1.ChartAreas["ChartArea1"].AxisX.Minimum =
                                    Math.Max(
                                        0,
                                        temperatures.Count -
                                        WINDOW_SIZE + 1);

                                chart1.ChartAreas["ChartArea1"].AxisX.Maximum =
                                    Math.Max(
                                        WINDOW_SIZE,
                                        temperatures.Count + 1);

                                chart1.Invalidate();
                            });
                        }
                    }
                    else
                    {
                        BeginInvoke(() =>
                        {
                            textBoxResponse.AppendText(
                                line + Environment.NewLine);
                        });
                    }
                }
            }
            catch
            {
                // Le port a probablement été débranché
                BeginInvoke(() =>
                {
                    if (!intentionalDisconnect)
                    {
                        DisconnectSerialPort();
                        labelTemperature.Text = "Température : déconnecté";
                        reconnectTimer.Start();
                    }
                });
            }
        }
 #endregion
        private void buttonConnect_Click(object sender, EventArgs e)
        {
            intentionalDisconnect = false;
            if (ConnectSerialPort())
            {
                MessageBox.Show("Port " + comboBoxPorts.SelectedItem + " ouvert !");
            }
            else
            {
                MessageBox.Show("Impossible de se connecter au port " + comboBoxPorts.SelectedItem);
            }
        }
        private void labelTemperature_Click(object sender, EventArgs e)
        {
        }
        private void buttonDisconnect_Click(object sender, EventArgs e)
        {
            intentionalDisconnect = true;
            autoReconnect = false;
            reconnectTimer.Stop();
            DisconnectSerialPort();
        }
        private void SendCommand(string commande, string texte, double valeur)
        {
            if (serialPort == null || !serialPort.IsOpen)
            {
                BeginInvoke(() =>
                {  textBoxResponse.AppendText(
                       "Port " + comboBoxPorts.SelectedItem + " non ouvert"
                       + Environment.NewLine); 
                    
                   return;
                });
            }
            string message =
                commande + ";" +
                texte + ";" +
                valeur.ToString(CultureInfo.InvariantCulture);
            serialPort.WriteLine(message);
            }
        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (serialPort == null || !serialPort.IsOpen)
            {
                MessageBox.Show("Le XIAO n'est pas connecté.");
                return;
            }
            string commande = "SET";
            string texte = textBoxCommand.Text;
            double valeur = (double)numericUpDownValue.Value;
            string message = "SET;" + commande + ";" + valeur.ToString(CultureInfo.InvariantCulture);
            SendCommand(commande, texte, valeur);
        }
        private void buttonCW_Click(object sender, EventArgs e) { SendCommand("SET", "V", 1); }
        private void buttonCCW_Click(object sender, EventArgs e) { SendCommand("SET", "V", -1); }
        private void buttonStop_Click(object sender, EventArgs e) { SendCommand("SET", "V", 0); }
    }
}
