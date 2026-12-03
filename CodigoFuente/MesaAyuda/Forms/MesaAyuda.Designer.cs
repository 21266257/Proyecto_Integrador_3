namespace MesaAyuda
{
    partial class MesaAyuda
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
            txtFolio = new TextBox();
            txtDescripcion = new TextBox();
            txtTitulo = new TextBox();
            txtDatoExtra = new TextBox();
            cmbTipo = new ComboBox();
            cmbPrioridad = new ComboBox();
            btnRegistrar = new Button();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            dgvTickets = new DataGridView();
            lblEstado = new StatusStrip();
            panel1 = new Panel();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtFolio
            // 
            txtFolio.Location = new Point(84, 70);
            txtFolio.Name = "txtFolio";
            txtFolio.Size = new Size(200, 23);
            txtFolio.TabIndex = 0;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(84, 176);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(200, 23);
            txtDescripcion.TabIndex = 1;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(84, 112);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(200, 23);
            txtTitulo.TabIndex = 2;
            // 
            // txtDatoExtra
            // 
            txtDatoExtra.Location = new Point(84, 245);
            txtDatoExtra.Name = "txtDatoExtra";
            txtDatoExtra.Size = new Size(200, 23);
            txtDatoExtra.TabIndex = 3;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Location = new Point(362, 70);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(191, 23);
            cmbTipo.TabIndex = 4;
            // 
            // cmbPrioridad
            // 
            cmbPrioridad.FormattingEnabled = true;
            cmbPrioridad.Location = new Point(363, 112);
            cmbPrioridad.Name = "cmbPrioridad";
            cmbPrioridad.Size = new Size(191, 23);
            cmbPrioridad.TabIndex = 5;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(59, 335);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(109, 27);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar Ticket";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(202, 335);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(118, 27);
            btnBuscar.TabIndex = 7;
            btnBuscar.Text = "Buscar Por Folio";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(343, 335);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(58, 27);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(367, 173);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.Size = new Size(186, 95);
            dgvTickets.TabIndex = 9;
            // 
            // lblEstado
            // 
            lblEstado.Location = new Point(0, 559);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(944, 22);
            lblEstado.TabIndex = 10;
            lblEstado.Text = "Listo";
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(944, 64);
            panel1.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(421, 23);
            label1.Name = "label1";
            label1.Size = new Size(91, 15);
            label1.TabIndex = 0;
            label1.Text = "Mesa de Ayuda ";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.89407F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.10593F));
            tableLayoutPanel1.Controls.Add(label3, 1, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 64);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 98.3838348F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 1.61616158F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(944, 495);
            tableLayoutPanel1.TabIndex = 12;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 0);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 0;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(474, 0);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 1;
            label3.Text = "label3";
            // 
            // MesaAyuda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(944, 581);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Controls.Add(lblEstado);
            Controls.Add(dgvTickets);
            Controls.Add(btnLimpiar);
            Controls.Add(btnBuscar);
            Controls.Add(btnRegistrar);
            Controls.Add(cmbPrioridad);
            Controls.Add(cmbTipo);
            Controls.Add(txtDatoExtra);
            Controls.Add(txtTitulo);
            Controls.Add(txtDescripcion);
            Controls.Add(txtFolio);
            MinimumSize = new Size(960, 620);
            Name = "MesaAyuda";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mesa de Ayuda";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFolio;
        private TextBox txtDescripcion;
        private TextBox txtTitulo;
        private TextBox txtDatoExtra;
        private ComboBox cmbTipo;
        private ComboBox cmbPrioridad;
        private Button btnRegistrar;
        private Button btnBuscar;
        private Button btnLimpiar;
        private DataGridView dgvTickets;
        private StatusStrip lblEstado;
        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label2;
        private Label label3;
    }
}
