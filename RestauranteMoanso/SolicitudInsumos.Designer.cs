namespace RestauranteMoanso
{
    partial class SolicitudInsumos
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
            this.nudIdPedido = new System.Windows.Forms.NumericUpDown();
            this.lbIdPedido = new System.Windows.Forms.Label();
            this.nudIdSolicitante = new System.Windows.Forms.NumericUpDown();
            this.nudIdEmpleadoRegistro = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboInsumo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblExistencia = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvDetalles = new System.Windows.Forms.DataGridView();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.txtObservaciones = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdPedido)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdSolicitante)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEmpleadoRegistro)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).BeginInit();
            this.SuspendLayout();
            // 
            // nudIdPedido
            // 
            this.nudIdPedido.Location = new System.Drawing.Point(119, 36);
            this.nudIdPedido.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudIdPedido.Name = "nudIdPedido";
            this.nudIdPedido.Size = new System.Drawing.Size(120, 20);
            this.nudIdPedido.TabIndex = 0;
            // 
            // lbIdPedido
            // 
            this.lbIdPedido.AutoSize = true;
            this.lbIdPedido.Location = new System.Drawing.Point(31, 38);
            this.lbIdPedido.Name = "lbIdPedido";
            this.lbIdPedido.Size = new System.Drawing.Size(52, 13);
            this.lbIdPedido.TabIndex = 1;
            this.lbIdPedido.Text = "IdPedido:";
            // 
            // nudIdSolicitante
            // 
            this.nudIdSolicitante.Location = new System.Drawing.Point(441, 36);
            this.nudIdSolicitante.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudIdSolicitante.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudIdSolicitante.Name = "nudIdSolicitante";
            this.nudIdSolicitante.Size = new System.Drawing.Size(120, 20);
            this.nudIdSolicitante.TabIndex = 2;
            this.nudIdSolicitante.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudIdEmpleadoRegistro
            // 
            this.nudIdEmpleadoRegistro.Location = new System.Drawing.Point(119, 85);
            this.nudIdEmpleadoRegistro.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudIdEmpleadoRegistro.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudIdEmpleadoRegistro.Name = "nudIdEmpleadoRegistro";
            this.nudIdEmpleadoRegistro.Size = new System.Drawing.Size(120, 20);
            this.nudIdEmpleadoRegistro.TabIndex = 3;
            this.nudIdEmpleadoRegistro.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Jefe Almacen:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(340, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Jefe Cocina:";
            // 
            // cboInsumo
            // 
            this.cboInsumo.FormattingEnabled = true;
            this.cboInsumo.Location = new System.Drawing.Point(441, 85);
            this.cboInsumo.Name = "cboInsumo";
            this.cboInsumo.Size = new System.Drawing.Size(121, 21);
            this.cboInsumo.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(340, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Insumo:";
            // 
            // lblExistencia
            // 
            this.lblExistencia.AutoSize = true;
            this.lblExistencia.Location = new System.Drawing.Point(340, 136);
            this.lblExistencia.Name = "lblExistencia";
            this.lblExistencia.Size = new System.Drawing.Size(105, 13);
            this.lblExistencia.TabIndex = 8;
            this.lblExistencia.Text = "Cantidad disponible: ";
            // 
            // nudCantidad
            // 
            this.nudCantidad.DecimalPlaces = 2;
            this.nudCantidad.Location = new System.Drawing.Point(138, 134);
            this.nudCantidad.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(120, 20);
            this.nudCantidad.TabIndex = 9;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 136);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Cantidad Solicitada:";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(632, 136);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 11;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            // 
            // dgvDetalles
            // 
            this.dgvDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalles.Location = new System.Drawing.Point(34, 214);
            this.dgvDetalles.Name = "dgvDetalles";
            this.dgvDetalles.Size = new System.Drawing.Size(712, 150);
            this.dgvDetalles.TabIndex = 12;
            // 
            // btnQuitar
            // 
            this.btnQuitar.Location = new System.Drawing.Point(400, 394);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(75, 23);
            this.btnQuitar.TabIndex = 13;
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.UseVisualStyleBackColor = true;
            // 
            // txtObservaciones
            // 
            this.txtObservaciones.Location = new System.Drawing.Point(139, 394);
            this.txtObservaciones.Name = "txtObservaciones";
            this.txtObservaciones.Size = new System.Drawing.Size(192, 20);
            this.txtObservaciones.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 394);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Observaciones:";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(526, 394);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrar.TabIndex = 16;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(652, 394);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 17;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // SolicitudInsumos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtObservaciones);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.dgvDetalles);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.lblExistencia);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboInsumo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudIdEmpleadoRegistro);
            this.Controls.Add(this.nudIdSolicitante);
            this.Controls.Add(this.lbIdPedido);
            this.Controls.Add(this.nudIdPedido);
            this.Name = "SolicitudInsumos";
            this.Text = "SolicitudInsumos";
            ((System.ComponentModel.ISupportInitialize)(this.nudIdPedido)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdSolicitante)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEmpleadoRegistro)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudIdPedido;
        private System.Windows.Forms.Label lbIdPedido;
        private System.Windows.Forms.NumericUpDown nudIdSolicitante;
        private System.Windows.Forms.NumericUpDown nudIdEmpleadoRegistro;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboInsumo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblExistencia;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvDetalles;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCerrar;
    }
}