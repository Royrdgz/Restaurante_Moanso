namespace RestauranteMoanso
{
    partial class DespachoAlmacen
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
            this.cboSolicitud = new System.Windows.Forms.ComboBox();
            this.nudIdEmpleado = new System.Windows.Forms.NumericUpDown();
            this.dgvDetalleDespacho = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtObservacion = new System.Windows.Forms.TextBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnDespachar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEmpleado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleDespacho)).BeginInit();
            this.SuspendLayout();
            // 
            // cboSolicitud
            // 
            this.cboSolicitud.FormattingEnabled = true;
            this.cboSolicitud.Location = new System.Drawing.Point(136, 40);
            this.cboSolicitud.Name = "cboSolicitud";
            this.cboSolicitud.Size = new System.Drawing.Size(121, 21);
            this.cboSolicitud.TabIndex = 1;
            // 
            // nudIdEmpleado
            // 
            this.nudIdEmpleado.Location = new System.Drawing.Point(480, 41);
            this.nudIdEmpleado.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudIdEmpleado.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudIdEmpleado.Name = "nudIdEmpleado";
            this.nudIdEmpleado.Size = new System.Drawing.Size(120, 20);
            this.nudIdEmpleado.TabIndex = 2;
            this.nudIdEmpleado.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dgvDetalleDespacho
            // 
            this.dgvDetalleDespacho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleDespacho.Location = new System.Drawing.Point(34, 112);
            this.dgvDetalleDespacho.Name = "dgvDetalleDespacho";
            this.dgvDetalleDespacho.Size = new System.Drawing.Size(669, 150);
            this.dgvDetalleDespacho.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(385, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "ID Empleado:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Solicitud:";
            // 
            // txtObservacion
            // 
            this.txtObservacion.Location = new System.Drawing.Point(104, 296);
            this.txtObservacion.Name = "txtObservacion";
            this.txtObservacion.Size = new System.Drawing.Size(100, 20);
            this.txtObservacion.TabIndex = 6;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(363, 302);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(75, 23);
            this.btnActualizar.TabIndex = 7;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(628, 302);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 9;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnDespachar
            // 
            this.btnDespachar.Location = new System.Drawing.Point(494, 302);
            this.btnDespachar.Name = "btnDespachar";
            this.btnDespachar.Size = new System.Drawing.Size(75, 23);
            this.btnDespachar.TabIndex = 10;
            this.btnDespachar.Text = "Despachar";
            this.btnDespachar.UseVisualStyleBackColor = true;
            // 
            // DespachoAlmacen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDespachar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.txtObservacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvDetalleDespacho);
            this.Controls.Add(this.nudIdEmpleado);
            this.Controls.Add(this.cboSolicitud);
            this.Name = "DespachoAlmacen";
            this.Text = "DespachoAlmacen";
            ((System.ComponentModel.ISupportInitialize)(this.nudIdEmpleado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleDespacho)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboSolicitud;
        private System.Windows.Forms.NumericUpDown nudIdEmpleado;
        private System.Windows.Forms.DataGridView dgvDetalleDespacho;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtObservacion;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnDespachar;
    }
}