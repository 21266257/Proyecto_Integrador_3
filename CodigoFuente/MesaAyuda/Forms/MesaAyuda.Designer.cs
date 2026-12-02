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
            this.btnRegistrar = new Button();
            this.btnBuscar = new Button();
            btnLimpiar = new Button();
            dgvTickets = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // txtFolio
            // 
            txtFolio.Location = new Point(84, 49);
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
            cmbTipo.Location = new Point(363, 58);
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
            this.btnRegistrar.Location = new Point(59, 335);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new Size(109, 27);
            this.btnRegistrar.TabIndex = 6;
            this.btnRegistrar.Text = "Registrar Ticket";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new Point(202, 335);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new Size(118, 27);
            this.btnBuscar.TabIndex = 7;
            this.btnBuscar.Text = "Buscar Por Folio";
            this.btnBuscar.UseVisualStyleBackColor = true;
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
            // MesaAyuda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvTickets);
            Controls.Add(btnLimpiar);
            Controls.Add(this.btnBuscar);
            Controls.Add(this.btnRegistrar);
            Controls.Add(cmbPrioridad);
            Controls.Add(cmbTipo);
            Controls.Add(txtDatoExtra);
            Controls.Add(txtTitulo);
            Controls.Add(txtDescripcion);
            Controls.Add(txtFolio);
            Name = "MesaAyuda";
            Text = "Mesa de Ayuda";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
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
    }
}
