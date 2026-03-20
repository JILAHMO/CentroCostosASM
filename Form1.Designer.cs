namespace CentroCostosASM
{
    partial class FormCentroCosto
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dataGridViewCentroCosto = new DataGridView();
            TextBoxCodigoAlm = new TextBox();
            TextBoxCliente = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            TextBoxTotalIngresado = new TextBox();
            TextBoxTotalVentas = new TextBox();
            ButtonActualizar = new Button();
            label6 = new Label();
            comboBox1 = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCentroCosto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label1.Location = new Point(50, 44);
            label1.Name = "label1";
            label1.Size = new Size(140, 23);
            label1.TabIndex = 0;
            label1.Text = "Codigo Almacen:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label2.Location = new Point(50, 98);
            label2.Name = "label2";
            label2.Size = new Size(67, 23);
            label2.TabIndex = 1;
            label2.Text = "Cliente:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label3.Location = new Point(50, 150);
            label3.Name = "label3";
            label3.Size = new Size(130, 23);
            label3.TabIndex = 2;
            label3.Text = "Fecha Almacen:";
            // 
            // dataGridViewCentroCosto
            // 
            dataGridViewCentroCosto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCentroCosto.Location = new Point(50, 265);
            dataGridViewCentroCosto.Name = "dataGridViewCentroCosto";
            dataGridViewCentroCosto.RowHeadersWidth = 51;
            dataGridViewCentroCosto.Size = new Size(1561, 480);
            dataGridViewCentroCosto.TabIndex = 3;
            // 
            // TextBoxCodigoAlm
            // 
            TextBoxCodigoAlm.Location = new Point(192, 41);
            TextBoxCodigoAlm.Name = "TextBoxCodigoAlm";
            TextBoxCodigoAlm.Size = new Size(248, 27);
            TextBoxCodigoAlm.TabIndex = 4;
            // 
            // TextBoxCliente
            // 
            TextBoxCliente.Location = new Point(192, 95);
            TextBoxCliente.Name = "TextBoxCliente";
            TextBoxCliente.Size = new Size(654, 27);
            TextBoxCliente.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(192, 146);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(403, 27);
            dateTimePicker1.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(943, 30);
            label4.Name = "label4";
            label4.Size = new Size(167, 20);
            label4.TabIndex = 7;
            label4.Text = "Total General Ingresado";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1178, 30);
            label5.Name = "label5";
            label5.Size = new Size(144, 20);
            label5.TabIndex = 8;
            label5.Text = "Total General Ventas";
            // 
            // TextBoxTotalIngresado
            // 
            TextBoxTotalIngresado.Location = new Point(943, 53);
            TextBoxTotalIngresado.Name = "TextBoxTotalIngresado";
            TextBoxTotalIngresado.Size = new Size(196, 27);
            TextBoxTotalIngresado.TabIndex = 9;
            // 
            // TextBoxTotalVentas
            // 
            TextBoxTotalVentas.Location = new Point(1178, 53);
            TextBoxTotalVentas.Name = "TextBoxTotalVentas";
            TextBoxTotalVentas.Size = new Size(212, 27);
            TextBoxTotalVentas.TabIndex = 10;
            // 
            // ButtonActualizar
            // 
            ButtonActualizar.Location = new Point(943, 95);
            ButtonActualizar.Name = "ButtonActualizar";
            ButtonActualizar.Size = new Size(196, 50);
            ButtonActualizar.TabIndex = 11;
            ButtonActualizar.Text = "Actualizar";
            ButtonActualizar.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label6.Location = new Point(50, 202);
            label6.Name = "label6";
            label6.Size = new Size(61, 23);
            label6.TabIndex = 12;
            label6.Text = "Status:";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(191, 194);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(404, 28);
            comboBox1.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label7.Location = new Point(943, 29);
            label7.Name = "label7";
            label7.Size = new Size(191, 23);
            label7.TabIndex = 7;
            label7.Text = "Total General Ingresado";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            label8.Location = new Point(1178, 29);
            label8.Name = "label8";
            label8.Size = new Size(166, 23);
            label8.TabIndex = 8;
            label8.Text = "Total General Ventas";
            // 
            // FormCentroCosto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1643, 801);
            Controls.Add(comboBox1);
            Controls.Add(label6);
            Controls.Add(ButtonActualizar);
            Controls.Add(TextBoxTotalVentas);
            Controls.Add(TextBoxTotalIngresado);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(dateTimePicker1);
            Controls.Add(TextBoxCliente);
            Controls.Add(TextBoxCodigoAlm);
            Controls.Add(dataGridViewCentroCosto);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCentroCosto";
            Text = "Centro de Costos ASM";
            ((System.ComponentModel.ISupportInitialize)dataGridViewCentroCosto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView dataGridViewCentroCosto;
        private TextBox TextBoxCodigoAlm;
        private TextBox TextBoxCliente;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private Label label5;
        private TextBox TextBoxTotalIngresado;
        private TextBox TextBoxTotalVentas;
        private Button ButtonActualizar;
        private Label label6;
        private ComboBox comboBox1;
        private Label label7;
        private Label label8;
    }
}
