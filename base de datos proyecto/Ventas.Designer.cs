namespace base_de_datos_proyecto
{
    partial class Ventas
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
            dataGridView1 = new DataGridView();
            label2 = new Label();
            textBox1 = new TextBox();
            checkBox1 = new CheckBox();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            button2 = new Button();
            textBox2 = new TextBox();
            label5 = new Label();
            button3 = new Button();
            button4 = new Button();
            panel1 = new Panel();
            label7 = new Label();
            label6 = new Label();
            label8 = new Label();
            label9 = new Label();
            textBox3 = new TextBox();
            label10 = new Label();
            dateTimePicker1 = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(301, 121);
            label1.Name = "label1";
            label1.Size = new Size(60, 23);
            label1.TabIndex = 0;
            label1.Text = "Fecha";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(23, 254);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(524, 188);
            dataGridView1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(7, 203);
            label2.Name = "label2";
            label2.Size = new Size(68, 23);
            label2.TabIndex = 3;
            label2.Text = "Buscar";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(81, 196);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 4;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            checkBox1.ForeColor = Color.Navy;
            checkBox1.Location = new Point(4, 467);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(332, 27);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Aplicar descuento automaticamente";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 192, 255);
            button1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(272, 589);
            button1.Name = "button1";
            button1.Size = new Size(192, 36);
            button1.TabIndex = 6;
            button1.Text = "Registrar venta";
            button1.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(342, 472);
            label3.Name = "label3";
            label3.Size = new Size(126, 23);
            label3.TabIndex = 7;
            label3.Text = "Total a pagar ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(463, 474);
            label4.Name = "label4";
            label4.Size = new Size(26, 20);
            label4.TabIndex = 8;
            label4.Text = "C$";
            label4.Click += label4_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(192, 192, 255);
            button2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            button2.Location = new Point(485, 589);
            button2.Name = "button2";
            button2.Size = new Size(157, 36);
            button2.TabIndex = 9;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = false;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(97, 111);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(23, 118);
            label5.Name = "label5";
            label5.Size = new Size(71, 23);
            label5.TabIndex = 10;
            label5.Text = "Cliente";
            // 
            // button3
            // 
            button3.BackColor = Color.Teal;
            button3.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(247, 189);
            button3.Name = "button3";
            button3.Size = new Size(133, 37);
            button3.TabIndex = 12;
            button3.Text = "Agregar";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(192, 192, 255);
            button4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold);
            button4.Location = new Point(4, 543);
            button4.Name = "button4";
            button4.Size = new Size(221, 35);
            button4.TabIndex = 13;
            button4.Text = "imprimir factura";
            button4.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(-1, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(731, 76);
            panel1.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(386, 12);
            label7.Name = "label7";
            label7.Size = new Size(326, 51);
            label7.TabIndex = 1;
            label7.Text = "  Realizar venta ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(61, 12);
            label6.Name = "label6";
            label6.Size = new Size(324, 51);
            label6.TabIndex = 0;
            label6.Text = "Farmacia MIA  ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(463, 545);
            label8.Name = "label8";
            label8.Size = new Size(26, 20);
            label8.TabIndex = 16;
            label8.Text = "C$";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Navy;
            label9.Location = new Point(318, 543);
            label9.Name = "label9";
            label9.Size = new Size(146, 23);
            label9.TabIndex = 15;
            label9.Text = "Total a devolver";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(463, 504);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label10.ForeColor = Color.Navy;
            label10.Location = new Point(367, 508);
            label10.Name = "label10";
            label10.Size = new Size(89, 23);
            label10.TabIndex = 18;
            label10.Text = "paga con ";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(367, 118);
            dateTimePicker1.MinDate = new DateTime(2025, 10, 19, 0, 0, 0, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(275, 27);
            dateTimePicker1.TabIndex = 19;
            dateTimePicker1.Value = new DateTime(2025, 10, 19, 11, 42, 50, 0);
            // 
            // Ventas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(713, 649);
            Controls.Add(dateTimePicker1);
            Controls.Add(label10);
            Controls.Add(textBox3);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(button2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(checkBox1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Ventas";
            Text = "Ventas";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private Label label2;
        private TextBox textBox1;
        private CheckBox checkBox1;
        private Button button1;
        private Label label3;
        private Label label4;
        private Button button2;
        private TextBox textBox2;
        private Label label5;
        private Button button3;
        private Button button4;
        private Panel panel1;
        private Label label7;
        private Label label6;
        private Label label8;
        private Label label9;
        private TextBox textBox3;
        private Label label10;
        private DateTimePicker dateTimePicker1;
    }
}