using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp4
{
    public partial class Conversor : Form
    {
        public Conversor()
        {
            InitializeComponent();
            ConfigurarComboBox();
        }

        private void ConfigurarComboBox()
        {
            cbxConversiones.Items.Clear();
            cbxConversiones.Items.Add("Metros a centímetros");
            cbxConversiones.Items.Add("Centímetros a metros");
            cbxConversiones.Items.Add("Kilos a gramos");
            cbxConversiones.Items.Add("Gramos a kilos");

            cbxConversiones.SelectedIndex = 0;

            cbxConversiones.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            if (double.TryParse(tbxConvertir.Text, out double valorEntrada))
            {
                double resultado = 0;
                string seleccion = cbxConversiones.SelectedItem.ToString();

                switch (seleccion)
                {
                    case "Metros a centímetros":
                        resultado = valorEntrada * 100;
                        break;
                    case "Centímetros a metros":
                        resultado = valorEntrada / 100;
                        break;
                    case "Kilos a gramos":
                        resultado = valorEntrada * 1000;
                        break;
                    case "Gramos a kilos":
                        resultado = valorEntrada / 1000;
                        break;
                }

                lbResultado.Text = "Resultado: " + resultado.ToString();
            }
            else
            {
                MessageBox.Show("Por favor, ingresa un número válido para convertir.");
            }
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Calculadora frmCalc = new Calculadora();

            frmCalc.MdiParent = this.MdiParent;

            frmCalc.Show();
            this.Close();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

