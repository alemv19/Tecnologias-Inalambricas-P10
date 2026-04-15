using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LectorNFC
{
    public partial class Form1: Form
    {
        SerialPort puerto;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            puerto = new SerialPort("COM4", 115200);
            puerto.DataReceived += Puerto_DataReceived;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!puerto.IsOpen)
                {
                    puerto.Open();
                    MessageBox.Show("Lectura iniciada correctamente");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el puerto: " + ex.Message);
            }
        }
        private void Puerto_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string dato = puerto.ReadLine().Trim();

                // Separar datos
                string[] partes = dato.Split('|');

                string hex = partes[0].Replace("HEX=", "");
                string dec = partes[1].Replace("DEC=", "");
                string bin = partes[2].Replace("BIN=", "");

                this.Invoke(new MethodInvoker(delegate
                {
                    labelHEX.Text =  hex;
                    labelDEC.Text = dec;
                    labelBIN.Text = bin;
                }));
            }
            catch { }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (puerto != null && puerto.IsOpen)
            {
                puerto.Close();
            }
        }

        private void labelHEX_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
