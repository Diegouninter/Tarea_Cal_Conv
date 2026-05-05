using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Calculadora : Form
    {
        public Calculadora()
        {
            InitializeComponent();
        }

        double valor1 = 0;
        double valor2 = 0;
        string operacion = "";
        bool nuevaOperacion = true;


        private void btnUno_Click(object sender, EventArgs e)
        {

            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnDos_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnTres_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnCuatro_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnSiete_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnOcho_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnNueve_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }
        private void btnCero_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;

            if (nuevaOperacion)
            {
                txbPantalla.Text = "";
                nuevaOperacion = false;
            }

            txbPantalla.Text += boton.Text;
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            valor1 = double.Parse(txbPantalla.Text);
            operacion = boton.Text;
            nuevaOperacion = true;
        }

        private void btnPor_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            valor1 = double.Parse(txbPantalla.Text);
            operacion = boton.Text;
            nuevaOperacion = true;
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            valor1 = double.Parse(txbPantalla.Text);
            operacion = boton.Text;
            nuevaOperacion = true;
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            valor1 = double.Parse(txbPantalla.Text);
            operacion = boton.Text;
            nuevaOperacion = true;
        }
       
        private void btnIgual_Click(object sender, EventArgs e)
        {
            valor2 = double.Parse(txbPantalla.Text);
            double resultado = 0;

            switch (operacion)
            {
                case "+":
                    resultado = valor1 + valor2;
                    break;
                case "-":
                    resultado = valor1 - valor2;
                    break;
                case "X":
                    resultado = valor1 * valor2;
                    break;
                case "/":
                    if (valor2 != 0)
                        resultado = valor1 / valor2;
                    else
                        MessageBox.Show("No se puede dividir por cero");
                    break;
            }

            txbPantalla.Text = resultado.ToString();
            nuevaOperacion = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txbPantalla.Clear();
            valor1 = 0;
            valor2 = 0;
            operacion = "";
            nuevaOperacion = true;
        }

        private void conversorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Conversor conversor = new Conversor();
            conversor.MdiParent = this.MdiParent; 
            conversor.Show();
            this.Close();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

