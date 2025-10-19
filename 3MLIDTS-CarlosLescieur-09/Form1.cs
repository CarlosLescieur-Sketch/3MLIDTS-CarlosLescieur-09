using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace _3MLIDTS_CarlosLescieur_09
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string value);
        public SerialPort ArduinoPort { get; }

        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM5";
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
        }

        private void EscribirTxt(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirTxt), dato);
                }
                catch {
                    System.Console.WriteLine("ERROR");
                }
            } else
            {
                lbTemperatura.Text = dato;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnDesconectar.Enabled = true;
            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }
                if (int.TryParse(txtLimTemp.Text, out int temperaaturaLimit))
                {
                    string LimiteString = temperaaturaLimit.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else
                {
                    MessageBox.Show("Ingrese los valores numeriocs en el limite de temperatura", "Error del valor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                lblConexxion.Text = "Conexion OK";
                lblConexxion.ForeColor = System.Drawing.Color.Lime;
            }
            catch
            {
                MessageBox.Show("Configure el puerto de comunicacion correcto o desconecte", "Error en el puerto de comunicacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = true;
            btnDesconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            lblConexxion.Text = "Desconectado";
            lblConexxion.ForeColor= System.Drawing.Color.Red;
            lbTemperatura.Text = "00.00";
        }
    }
}
