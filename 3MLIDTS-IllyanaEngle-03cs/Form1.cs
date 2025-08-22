using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_IllyanaEngle_03cs
{
    public partial class Practica3 : Form
    {
        public Practica3()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Presiono el boton de CALCULAR");
            if (txtCelsius.Text != ""||txtFahrenheit.Text != ""||txtKelvin.Text != "")
            {
                //MessageBox.Show("Celsius");
                if (!string.IsNullOrEmpty(txtCelsius.Text)) {
                    MessageBox.Show("Celsius");
                    //obtenemis el valor del textbox celsius y se coniverte de string a float
                    float Ce = float.Parse(txtCelsius.Text);
                    float Fa = (Ce * 9.0f / 5.0f) +32;
                    txtFahrenheit.Text = Fa.ToString();
                    float Ke = Ce + 273.15f;
                    txtKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtFahrenheit.Text)) {
                    MessageBox.Show("Fahrenheit");
                    float Fa = float.Parse(txtFahrenheit.Text);
                    float Ce = (Fa - 32) * 5.0f / 9.0f;
                    txtCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273.15f;
                    txtKelvin.Text = Ke.ToString(); 
                }
                else if (!string.IsNullOrEmpty(txtKelvin.Text)) {
                    MessageBox.Show("Kelvin");
                    float Ke = float.Parse(txtKelvin.Text);
                    float Ce = Ke - 273.15f;
                    txtCelsius.Text= Ce.ToString();
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    txtFahrenheit.Text= Fa.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores para el calculo de la temperatura");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presiono el boton de LIMPIAR");
            //reseteo de un dato
            //txtCelsius.Text = "0.0";
            //txtFahrenheit.Text = "0.0";
            //txtKelvin.Text = "0.0";
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }
    }
}
