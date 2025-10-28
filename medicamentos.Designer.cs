namespace base_de_datos_proyecto
{
    partial class medicamentos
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            panel1 = new Panel();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            Seleccionar_proveedor = new ListBox();
            btnguardar = new Button();
            btnagregarproveedor = new Button();
            btncancelar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(158, 24);
            label1.Name = "label1";
            label1.Size = new Size(335, 38);
            label1.TabIndex = 0;
            label1.Text = "Agregar medicmentos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(30, 129);
            label2.Name = "label2";
            label2.Size = new Size(269, 25);
            label2.TabIndex = 1;
            label2.Text = "Nombre del medicamento";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(30, 300);
            label3.Name = "label3";
            label3.Size = new Size(135, 25);
            label3.TabIndex = 2;
            label3.Text = "Precio (C$):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(335, 300);
            label4.Name = "label4";
            label4.Size = new Size(197, 25);
            label4.TabIndex = 3;
            label4.Text = "Cantidad en Stock";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(30, 204);
            label5.Name = "label5";
            label5.Size = new Size(129, 25);
            label5.TabIndex = 4;
            label5.Text = "Descripcion";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.White;
            label6.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(24, 392);
            label6.Name = "label6";
            label6.Size = new Size(123, 25);
            label6.TabIndex = 5;
            label6.Text = "Proveedor ";
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-7, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(613, 98);
            panel1.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(30, 157);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(561, 27);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(30, 232);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(561, 27);
            textBox2.TabIndex = 8;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(359, 328);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 9;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(30, 328);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(150, 27);
            numericUpDown2.TabIndex = 10;
            // 
            // Seleccionar_proveedor
            // 
            Seleccionar_proveedor.BackColor = Color.White;
            Seleccionar_proveedor.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Seleccionar_proveedor.ForeColor = Color.Navy;
            Seleccionar_proveedor.FormattingEnabled = true;
            Seleccionar_proveedor.ItemHeight = 25;
            Seleccionar_proveedor.Location = new Point(165, 392);
            Seleccionar_proveedor.Name = "Seleccionar_proveedor";
            Seleccionar_proveedor.Size = new Size(239, 29);
            Seleccionar_proveedor.TabIndex = 11;
            // 
            // btnguardar
            // 
            btnguardar.BackColor = Color.SeaGreen;
            btnguardar.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnguardar.ForeColor = Color.White;
            btnguardar.Location = new Point(42, 474);
            btnguardar.Name = "btnguardar";
            btnguardar.Size = new Size(117, 40);
            btnguardar.TabIndex = 12;
            btnguardar.Text = "Guardar";
            btnguardar.UseVisualStyleBackColor = false;
            // 
            // btnagregarproveedor
            // 
            btnagregarproveedor.BackColor = Color.Navy;
            btnagregarproveedor.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnagregarproveedor.ForeColor = Color.White;
            btnagregarproveedor.Location = new Point(354, 474);
            btnagregarproveedor.Name = "btnagregarproveedor";
            btnagregarproveedor.Size = new Size(237, 40);
            btnagregarproveedor.TabIndex = 13;
            btnagregarproveedor.Text = "Agregar proveedor";
            btnagregarproveedor.UseVisualStyleBackColor = false;
            // 
            // btncancelar
            // 
            btncancelar.BackColor = Color.White;
            btncancelar.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btncancelar.ForeColor = Color.Navy;
            btncancelar.Location = new Point(209, 474);
            btncancelar.Name = "btncancelar";
            btncancelar.Size = new Size(117, 40);
            btncancelar.TabIndex = 14;
            btncancelar.Text = "Cancelar  ";
            btncancelar.UseVisualStyleBackColor = false;
            // 
            // medicamentos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(603, 569);
            Controls.Add(btncancelar);
            Controls.Add(btnagregarproveedor);
            Controls.Add(btnguardar);
            Controls.Add(Seleccionar_proveedor);
            Controls.Add(numericUpDown2);
            Controls.Add(numericUpDown1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "medicamentos";
            Text = "medicamentos";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Panel panel1;
        private TextBox textBox1;
        private TextBox textBox2;
        private NumericUpDown numericUpDown1;
        private NumericUpDown numericUpDown2;
        private ListBox Seleccionar_proveedor;
        private Button btnguardar;
        private Button btnagregarproveedor;
        private Button btncancelar;
    }
}