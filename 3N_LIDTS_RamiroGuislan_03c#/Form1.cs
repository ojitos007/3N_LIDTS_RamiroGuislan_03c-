using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3N_LIDTS_RamiroGuislan_03c_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double celsius, fahrenheit, kelvin;
            bool tieneCelsius = !string.IsNullOrWhiteSpace(txtCelsius.Text);
            bool tieneFahrenheit = !string.IsNullOrWhiteSpace(txtFahrenheit.Text);
            bool tieneKelvin = !string.IsNullOrWhiteSpace(txtKelvin.Text);

            // Validación: solo debe haber un campo con valor
            if ((tieneCelsius && tieneFahrenheit) || (tieneCelsius && tieneKelvin) || (tieneFahrenheit && tieneKelvin))
            {
                MessageBox.Show("Por favor, llena solo un campo para convertir.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tieneCelsius)
            {
                if (double.TryParse(txtCelsius.Text, out celsius))
                {
                    fahrenheit = (celsius * 9 / 5) + 32;
                    kelvin = celsius + 273.15;

                    txtFahrenheit.Text = fahrenheit.ToString("F2");
                    txtKelvin.Text = kelvin.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingresa un valor numérico válido en Celsius.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (tieneFahrenheit)
            {
                if (double.TryParse(txtFahrenheit.Text, out fahrenheit))
                {
                    celsius = (fahrenheit - 32) * 5 / 9;
                    kelvin = celsius + 273.15;

                    txtCelsius.Text = celsius.ToString("F2");
                    txtKelvin.Text = kelvin.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingresa un valor numérico válido en Fahrenheit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (tieneKelvin)
            {
                if (double.TryParse(txtKelvin.Text, out kelvin))
                {
                    celsius = kelvin - 273.15;
                    fahrenheit = (celsius * 9 / 5) + 32;

                    txtCelsius.Text = celsius.ToString("F2");
                    txtFahrenheit.Text = fahrenheit.ToString("F2");
                }
                else
                {
                    MessageBox.Show("Ingresa un valor numérico válido en Kelvin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Por favor, ingresa un valor en uno de los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }
    }
}
