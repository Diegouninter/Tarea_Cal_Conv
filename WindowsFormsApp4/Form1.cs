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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Calculadora frmCalc = new Calculadora();
            frmCalc.MdiParent = this; 
            frmCalc.Show();
        }

        private void conversorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Conversor frmConv = new Conversor();
            frmConv.MdiParent = this; 
            frmConv.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

     
    }
}


