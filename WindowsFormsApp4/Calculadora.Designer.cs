namespace WindowsFormsApp4
{
    partial class Calculadora
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.conversorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mACmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmAMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kAGmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gmAKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.txbPantalla = new System.Windows.Forms.TextBox();
            this.btnUno = new System.Windows.Forms.Button();
            this.btnDos = new System.Windows.Forms.Button();
            this.btnTres = new System.Windows.Forms.Button();
            this.btnSeis = new System.Windows.Forms.Button();
            this.btnCinco = new System.Windows.Forms.Button();
            this.btnCuatro = new System.Windows.Forms.Button();
            this.btnNueve = new System.Windows.Forms.Button();
            this.btnOcho = new System.Windows.Forms.Button();
            this.btnSiete = new System.Windows.Forms.Button();
            this.btnMenos = new System.Windows.Forms.Button();
            this.btnPor = new System.Windows.Forms.Button();
            this.btnDivision = new System.Windows.Forms.Button();
            this.btnMas = new System.Windows.Forms.Button();
            this.btnIgual = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCero = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.conversorToolStripMenuItem,
            this.salirToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(631, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // conversorToolStripMenuItem
            // 
            this.conversorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mACmToolStripMenuItem,
            this.cmAMToolStripMenuItem,
            this.kAGmToolStripMenuItem,
            this.gmAKToolStripMenuItem});
            this.conversorToolStripMenuItem.Name = "conversorToolStripMenuItem";
            this.conversorToolStripMenuItem.Size = new System.Drawing.Size(109, 29);
            this.conversorToolStripMenuItem.Text = "Conversor";
            this.conversorToolStripMenuItem.Click += new System.EventHandler(this.conversorToolStripMenuItem_Click);
            // 
            // mACmToolStripMenuItem
            // 
            this.mACmToolStripMenuItem.Name = "mACmToolStripMenuItem";
            this.mACmToolStripMenuItem.Size = new System.Drawing.Size(173, 34);
            this.mACmToolStripMenuItem.Text = "m a cm";
            // 
            // cmAMToolStripMenuItem
            // 
            this.cmAMToolStripMenuItem.Name = "cmAMToolStripMenuItem";
            this.cmAMToolStripMenuItem.Size = new System.Drawing.Size(173, 34);
            this.cmAMToolStripMenuItem.Text = "cm a m";
            // 
            // kAGmToolStripMenuItem
            // 
            this.kAGmToolStripMenuItem.Name = "kAGmToolStripMenuItem";
            this.kAGmToolStripMenuItem.Size = new System.Drawing.Size(173, 34);
            this.kAGmToolStripMenuItem.Text = "k a gm";
            // 
            // gmAKToolStripMenuItem
            // 
            this.gmAKToolStripMenuItem.Name = "gmAKToolStripMenuItem";
            this.gmAKToolStripMenuItem.Size = new System.Drawing.Size(173, 34);
            this.gmAKToolStripMenuItem.Text = "gm a k";
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(61, 29);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // txbPantalla
            // 
            this.txbPantalla.Location = new System.Drawing.Point(77, 66);
            this.txbPantalla.Name = "txbPantalla";
            this.txbPantalla.Size = new System.Drawing.Size(495, 26);
            this.txbPantalla.TabIndex = 1;
            // 
            // btnUno
            // 
            this.btnUno.Location = new System.Drawing.Point(90, 289);
            this.btnUno.Name = "btnUno";
            this.btnUno.Size = new System.Drawing.Size(116, 47);
            this.btnUno.TabIndex = 2;
            this.btnUno.Text = "1";
            this.btnUno.UseVisualStyleBackColor = true;
            this.btnUno.Click += new System.EventHandler(this.btnUno_Click);
            // 
            // btnDos
            // 
            this.btnDos.Location = new System.Drawing.Point(212, 289);
            this.btnDos.Name = "btnDos";
            this.btnDos.Size = new System.Drawing.Size(116, 47);
            this.btnDos.TabIndex = 3;
            this.btnDos.Text = "2";
            this.btnDos.UseVisualStyleBackColor = true;
            this.btnDos.Click += new System.EventHandler(this.btnDos_Click);
            // 
            // btnTres
            // 
            this.btnTres.Location = new System.Drawing.Point(334, 289);
            this.btnTres.Name = "btnTres";
            this.btnTres.Size = new System.Drawing.Size(116, 47);
            this.btnTres.TabIndex = 4;
            this.btnTres.Text = "3";
            this.btnTres.UseVisualStyleBackColor = true;
            this.btnTres.Click += new System.EventHandler(this.btnTres_Click);
            // 
            // btnSeis
            // 
            this.btnSeis.Location = new System.Drawing.Point(334, 226);
            this.btnSeis.Name = "btnSeis";
            this.btnSeis.Size = new System.Drawing.Size(116, 47);
            this.btnSeis.TabIndex = 5;
            this.btnSeis.Text = "6";
            this.btnSeis.UseVisualStyleBackColor = true;
            this.btnSeis.Click += new System.EventHandler(this.btnSeis_Click);
            // 
            // btnCinco
            // 
            this.btnCinco.Location = new System.Drawing.Point(212, 226);
            this.btnCinco.Name = "btnCinco";
            this.btnCinco.Size = new System.Drawing.Size(116, 47);
            this.btnCinco.TabIndex = 6;
            this.btnCinco.Text = "5";
            this.btnCinco.UseVisualStyleBackColor = true;
            this.btnCinco.Click += new System.EventHandler(this.btnCinco_Click);
            // 
            // btnCuatro
            // 
            this.btnCuatro.Location = new System.Drawing.Point(90, 226);
            this.btnCuatro.Name = "btnCuatro";
            this.btnCuatro.Size = new System.Drawing.Size(116, 47);
            this.btnCuatro.TabIndex = 7;
            this.btnCuatro.Text = "4";
            this.btnCuatro.UseVisualStyleBackColor = true;
            this.btnCuatro.Click += new System.EventHandler(this.btnCuatro_Click);
            // 
            // btnNueve
            // 
            this.btnNueve.Location = new System.Drawing.Point(334, 163);
            this.btnNueve.Name = "btnNueve";
            this.btnNueve.Size = new System.Drawing.Size(116, 47);
            this.btnNueve.TabIndex = 8;
            this.btnNueve.Text = "9";
            this.btnNueve.UseVisualStyleBackColor = true;
            this.btnNueve.Click += new System.EventHandler(this.btnNueve_Click);
            // 
            // btnOcho
            // 
            this.btnOcho.Location = new System.Drawing.Point(212, 163);
            this.btnOcho.Name = "btnOcho";
            this.btnOcho.Size = new System.Drawing.Size(116, 47);
            this.btnOcho.TabIndex = 9;
            this.btnOcho.Text = "8";
            this.btnOcho.UseVisualStyleBackColor = true;
            this.btnOcho.Click += new System.EventHandler(this.btnOcho_Click);
            // 
            // btnSiete
            // 
            this.btnSiete.Location = new System.Drawing.Point(90, 163);
            this.btnSiete.Name = "btnSiete";
            this.btnSiete.Size = new System.Drawing.Size(116, 47);
            this.btnSiete.TabIndex = 10;
            this.btnSiete.Text = "7";
            this.btnSiete.UseVisualStyleBackColor = true;
            this.btnSiete.Click += new System.EventHandler(this.btnSiete_Click);
            // 
            // btnMenos
            // 
            this.btnMenos.Location = new System.Drawing.Point(456, 226);
            this.btnMenos.Name = "btnMenos";
            this.btnMenos.Size = new System.Drawing.Size(116, 47);
            this.btnMenos.TabIndex = 11;
            this.btnMenos.Text = "-";
            this.btnMenos.UseVisualStyleBackColor = true;
            this.btnMenos.Click += new System.EventHandler(this.btnMenos_Click);
            // 
            // btnPor
            // 
            this.btnPor.AllowDrop = true;
            this.btnPor.Location = new System.Drawing.Point(456, 163);
            this.btnPor.Name = "btnPor";
            this.btnPor.Size = new System.Drawing.Size(116, 47);
            this.btnPor.TabIndex = 12;
            this.btnPor.Text = "X";
            this.btnPor.UseVisualStyleBackColor = true;
            this.btnPor.Click += new System.EventHandler(this.btnPor_Click);
            // 
            // btnDivision
            // 
            this.btnDivision.Location = new System.Drawing.Point(456, 110);
            this.btnDivision.Name = "btnDivision";
            this.btnDivision.Size = new System.Drawing.Size(116, 47);
            this.btnDivision.TabIndex = 13;
            this.btnDivision.Text = "/";
            this.btnDivision.UseVisualStyleBackColor = true;
            this.btnDivision.Click += new System.EventHandler(this.btnDivision_Click);
            // 
            // btnMas
            // 
            this.btnMas.Location = new System.Drawing.Point(456, 289);
            this.btnMas.Name = "btnMas";
            this.btnMas.Size = new System.Drawing.Size(116, 47);
            this.btnMas.TabIndex = 14;
            this.btnMas.Text = "+";
            this.btnMas.UseVisualStyleBackColor = true;
            this.btnMas.Click += new System.EventHandler(this.btnMas_Click);
            // 
            // btnIgual
            // 
            this.btnIgual.Location = new System.Drawing.Point(456, 353);
            this.btnIgual.Name = "btnIgual";
            this.btnIgual.Size = new System.Drawing.Size(116, 47);
            this.btnIgual.TabIndex = 15;
            this.btnIgual.Text = "=";
            this.btnIgual.UseVisualStyleBackColor = true;
            this.btnIgual.Click += new System.EventHandler(this.btnIgual_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(334, 110);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(116, 47);
            this.btnLimpiar.TabIndex = 16;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCero
            // 
            this.btnCero.Location = new System.Drawing.Point(212, 353);
            this.btnCero.Name = "btnCero";
            this.btnCero.Size = new System.Drawing.Size(116, 47);
            this.btnCero.TabIndex = 17;
            this.btnCero.Text = "0";
            this.btnCero.UseVisualStyleBackColor = true;
            this.btnCero.Click += new System.EventHandler(this.btnCero_Click);
            // 
            // Calculadora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(631, 568);
            this.Controls.Add(this.btnCero);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnIgual);
            this.Controls.Add(this.btnMas);
            this.Controls.Add(this.btnDivision);
            this.Controls.Add(this.btnPor);
            this.Controls.Add(this.btnMenos);
            this.Controls.Add(this.btnSiete);
            this.Controls.Add(this.btnOcho);
            this.Controls.Add(this.btnNueve);
            this.Controls.Add(this.btnCuatro);
            this.Controls.Add(this.btnCinco);
            this.Controls.Add(this.btnSeis);
            this.Controls.Add(this.btnTres);
            this.Controls.Add(this.btnDos);
            this.Controls.Add(this.btnUno);
            this.Controls.Add(this.txbPantalla);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Calculadora";
            this.Text = "Calculadora";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem conversorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mACmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cmAMToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kAGmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gmAKToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.TextBox txbPantalla;
        private System.Windows.Forms.Button btnUno;
        private System.Windows.Forms.Button btnDos;
        private System.Windows.Forms.Button btnTres;
        private System.Windows.Forms.Button btnSeis;
        private System.Windows.Forms.Button btnCinco;
        private System.Windows.Forms.Button btnCuatro;
        private System.Windows.Forms.Button btnNueve;
        private System.Windows.Forms.Button btnOcho;
        private System.Windows.Forms.Button btnSiete;
        private System.Windows.Forms.Button btnMenos;
        private System.Windows.Forms.Button btnPor;
        private System.Windows.Forms.Button btnDivision;
        private System.Windows.Forms.Button btnMas;
        private System.Windows.Forms.Button btnIgual;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCero;
    }
}