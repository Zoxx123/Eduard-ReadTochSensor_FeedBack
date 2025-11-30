using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

//Eduard-H9ReadTouchSensorFeedBack
//Program that reads bytes from ESP32 and shows if our sensor was toched

namespace Eduard_ReadTochSensor_FeedBack
{
    public partial class Form1 : Form
    {
        private int touchValue = 0;        // Huidige waarde van de touch-sensor
        private int highByte = 0;          // Eerste ontvangen byte (bovenste deel van het getal)
        private bool gotHighByte = false;  // Geeft aan of we al een highByte hebben opgeslagen

        private int touchThreshold = 15;   // Onder deze waarde is de sensor "Touched"
        private int maxTouchValue = 50;    // Maximale waarde die de TrackBar mag weergeven

        public Form1()
        {
            InitializeComponent(); // Initialiseert alle UI-elementen op het formulier

            // -----------------------------
            // COM-poorten inladen in dropdown
            // -----------------------------
            foreach (string port in SerialPort.GetPortNames())
            {
                PortDomain.Items.Add(port); // Elke gevonden COM-poort toevoegen aan de lijst
            }

            // Als er minstens één COM-poort is, selecteer de eerste
            if (PortDomain.Items.Count > 0)
            {
                PortDomain.SelectedIndex = 0;
            }

            // -----------------------------
            // TrackBar instellingen
            // -----------------------------
            TochValueBar.Minimum = 0;           // Minimale waarde van de sensor
            TochValueBar.Maximum = maxTouchValue; // Maximale waarde instellen
            lblStatus.Text = "Not Touched";     // Standaard beginstatus

            // -----------------------------
            // Events koppelen aan functies
            // -----------------------------
            PortDomain.SelectedItemChanged += PortDomain_SelectedItemChanged; // Bij veranderde COM-poort
            btnRefresh.Click += btnRefresh_Click;                             // Bij klik op Refresh knop
        }

        // Functie wordt uitgevoerd wanneer gebruiker een andere COM-poort kiest
        private void PortDomain_SelectedItemChanged(object sender, EventArgs e)
        {
            OpenPort(); // De gekozen COM-poort openen
        }

        // Functie wordt uitgevoerd wanneer gebruiker op de Refresh-knop klikt
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string previousSelection = PortDomain.SelectedItem?.ToString(); // Bewaar huidige selectie

            PortDomain.Items.Clear(); // Lijst leegmaken

            // Alle COM-poorten opnieuw ophalen
            foreach (string port in SerialPort.GetPortNames())
            {
                PortDomain.Items.Add(port); // Voeg ze opnieuw toe aan de lijst
            }

            // Probeer dezelfde poort weer te selecteren
            if (previousSelection != null && PortDomain.Items.Contains(previousSelection))
            {
                PortDomain.SelectedItem = previousSelection;
            }
            else if (PortDomain.Items.Count > 0)
            {
                PortDomain.SelectedIndex = 0; // Kies de eerste poort als backup
            }
        }

        // Deze functie opent de door de gebruiker geselecteerde COM-poort
        private void OpenPort()
        {
            // Als de poort al open is, sluit hem eerst
            if (serialPort1.IsOpen)
            {
                serialPort1.Close();
            }

            // De geselecteerde COM-poort ophalen
            string port = PortDomain.SelectedItem.ToString();
            serialPort1.PortName = port;

            // Seriële communicatie-instellingen
            serialPort1.BaudRate = 115200;        // Snelheid moet overeenkomen met Arduino
            serialPort1.DataBits = 8;             // Standaard: 8 databitjes
            serialPort1.Parity = Parity.None;     // Geen pariteitscontrole
            serialPort1.StopBits = StopBits.One;  // 1 stopbit

            serialPort1.Open(); // Poort daadwerkelijk openen

            // Koppel data-ontvangst event
            serialPort1.DataReceived += SerialPort_DataReceived;
        }

        // Functie wordt uitgevoerd wanneer er data van de Arduino binnenkomt
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // Zolang er bytes beschikbaar zijn
            while (serialPort1.BytesToRead > 0)
            {
                int b = serialPort1.ReadByte(); // Lees één byte

                // Als we nog geen highByte hebben ontvangen
                if (!gotHighByte)
                {
                    highByte = b;        // Sla eerste byte op (bovenste deel)
                    gotHighByte = true;  // Markeer dat de volgende byte lowByte wordt
                }
                else
                {
                    // Combineer high en low byte tot één getal (16-bit)
                    touchValue = (highByte << 8) | b;

                    gotHighByte = false; // Reset zodat een nieuw pakketje kan worden opgebouwd

                    // UI updaten (moet op hoofdthread gebeuren)
                    BeginInvoke(new EventHandler(UpdateUI));
                }
            }
        }

        // Update de UI: TrackBar en Status-label
        private void UpdateUI(object sender, EventArgs e)
        {
            // Zorg dat waarde binnen de grens blijft
            if (touchValue < 0)
            {
                touchValue = 0; // Minimum
            }

            if (touchValue > maxTouchValue)
            {
                touchValue = maxTouchValue; // Maximum
            }

            TochValueBar.Value = touchValue; // TrackBar bijwerken

            // Statuslabel veranderen op basis van sensorwaarde
            if (touchValue < touchThreshold)
            {
                lblStatus.Text = "Touched"; // Sensor wordt aangeraakt
            }
            else
            {
                lblStatus.Text = "Not Touched"; // Geen aanraking
            }
        }
    }
}

