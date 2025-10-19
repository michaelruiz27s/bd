namespace base_de_datos_proyecto
{
    partial class MdI
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            agregarMedicamentosToolStripMenuItem = new ToolStripMenuItem();
            realizarVentToolStripMenuItem = new ToolStripMenuItem();
            historialDeVentasToolStripMenuItem = new ToolStripMenuItem();
            devolucionesToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { agregarMedicamentosToolStripMenuItem, realizarVentToolStripMenuItem, historialDeVentasToolStripMenuItem, devolucionesToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1084, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // agregarMedicamentosToolStripMenuItem
            // 
            agregarMedicamentosToolStripMenuItem.Name = "agregarMedicamentosToolStripMenuItem";
            agregarMedicamentosToolStripMenuItem.Size = new Size(179, 24);
            agregarMedicamentosToolStripMenuItem.Text = "Agregar medicamentos";
            // 
            // realizarVentToolStripMenuItem
            // 
            realizarVentToolStripMenuItem.Name = "realizarVentToolStripMenuItem";
            realizarVentToolStripMenuItem.Size = new Size(114, 24);
            realizarVentToolStripMenuItem.Text = "Ralizar ventas";
            // 
            // historialDeVentasToolStripMenuItem
            // 
            historialDeVentasToolStripMenuItem.Name = "historialDeVentasToolStripMenuItem";
            historialDeVentasToolStripMenuItem.Size = new Size(146, 24);
            historialDeVentasToolStripMenuItem.Text = "Historial de ventas";
            // 
            // devolucionesToolStripMenuItem
            // 
            devolucionesToolStripMenuItem.Name = "devolucionesToolStripMenuItem";
            devolucionesToolStripMenuItem.Size = new Size(112, 24);
            devolucionesToolStripMenuItem.Text = "Devoluciones";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(56, 24);
            salirToolStripMenuItem.Text = "Salir ";
            // 
            // MdI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1084, 677);
            Controls.Add(menuStrip1);
            ForeColor = SystemColors.ControlLight;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MdI";
            Text = "Menu";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem agregarMedicamentosToolStripMenuItem;
        private ToolStripMenuItem realizarVentToolStripMenuItem;
        private ToolStripMenuItem historialDeVentasToolStripMenuItem;
        private ToolStripMenuItem devolucionesToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
    }
}
