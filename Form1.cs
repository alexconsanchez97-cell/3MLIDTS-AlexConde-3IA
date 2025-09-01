using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AlexConde_3IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presionó el botón Convertir", "🌡️", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Validar que solo un campo esté lleno
            int filledCount = 0;
            if (!string.IsNullOrEmpty(txtCelsius.Text)) filledCount++;
            if (!string.IsNullOrEmpty(txtFahrenheit.Text)) filledCount++;
            if (!string.IsNullOrEmpty(txtKelvin.Text)) filledCount++;

            if (filledCount != 1)
            {
                MessageBox.Show("Por favor, llena solo un campo para convertir.", "⚠️ Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Convertir desde Celsius
            if (!string.IsNullOrEmpty(txtCelsius.Text))
            {
                txtCelsius.BackColor = Color.LightGreen;
                txtFahrenheit.BackColor = Color.White;
                txtKelvin.BackColor = Color.White;

                if (float.TryParse(txtCelsius.Text, out float celsius))
                {
                    float fahrenheit = (celsius * 9.0f / 5.0f) + 32;
                    float kelvin = celsius + 273.15f;

                    txtFahrenheit.Text = fahrenheit.ToString("0.00");
                    txtKelvin.Text = kelvin.ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Valor inválido en Celsius.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // Convertir desde Fahrenheit
            else if (!string.IsNullOrEmpty(txtFahrenheit.Text))
            {
                txtFahrenheit.BackColor = Color.LightGreen;
                txtCelsius.BackColor = Color.White;
                txtKelvin.BackColor = Color.White;

                if (float.TryParse(txtFahrenheit.Text, out float fahrenheit))
                {
                    float celsius = (fahrenheit - 32) * 5.0f / 9.0f;
                    float kelvin = celsius + 273.15f;

                    txtCelsius.Text = celsius.ToString("0.00");
                    txtKelvin.Text = kelvin.ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Valor inválido en Fahrenheit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // Convertir desde Kelvin
            else if (!string.IsNullOrEmpty(txtKelvin.Text))
            {
                txtKelvin.BackColor = Color.LightGreen;
                txtCelsius.BackColor = Color.White;
                txtFahrenheit.BackColor = Color.White;

                if (float.TryParse(txtKelvin.Text, out float kelvin))
                {
                    float celsius = kelvin - 273.15f;
                    float fahrenheit = (celsius * 9.0f / 5.0f) + 32;

                    txtCelsius.Text = celsius.ToString("0.00");
                    txtFahrenheit.Text = fahrenheit.ToString("0.00");
                }
                else
                {
                    MessageBox.Show("Valor inválido en Kelvin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            
                // Mensaje informativo
                MessageBox.Show("Presionó el botón Limpiar", "🧹", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar campos
                txtCelsius.Clear();
                txtFahrenheit.Clear();
                txtKelvin.Clear();

                // Restaurar colores
                txtCelsius.BackColor = Color.White;
                txtFahrenheit.BackColor = Color.White;
                txtKelvin.BackColor = Color.White;

                // Enfocar el primer campo
                txtCelsius.Focus();

            }
        }
}
