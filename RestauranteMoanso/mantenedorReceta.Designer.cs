namespace RestauranteMoanso
{
    partial class mantenedorReceta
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
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudRendimiento = new System.Windows.Forms.NumericUpDown();
            this.cboInsumo = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.lblUnidadMedida = new System.Windows.Forms.Label();
            this.btnAgregarPreparacion = new System.Windows.Forms.Button();
            this.dgvDetalles = new System.Windows.Forms.DataGridView();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.cboPreparacion = new System.Windows.Forms.ComboBox();
            this.nudCantidadPreparacion = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblUnidadPreparacion = new System.Windows.Forms.Label();
            this.dgvPreparaciones = new System.Windows.Forms.DataGridView();
            this.btnQuitarPreparacion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudRendimiento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadPreparacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreparaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // cboProducto
            // 
            this.cboProducto.FormattingEnabled = true;
            this.cboProducto.Location = new System.Drawing.Point(121, 44);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(121, 21);
            this.cboProducto.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Producto:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(358, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Porciones:";
            // 
            // nudRendimiento
            // 
            this.nudRendimiento.DecimalPlaces = 2;
            this.nudRendimiento.Location = new System.Drawing.Point(436, 45);
            this.nudRendimiento.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudRendimiento.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudRendimiento.Name = "nudRendimiento";
            this.nudRendimiento.Size = new System.Drawing.Size(120, 20);
            this.nudRendimiento.TabIndex = 3;
            this.nudRendimiento.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cboInsumo
            // 
            this.cboInsumo.FormattingEnabled = true;
            this.cboInsumo.Location = new System.Drawing.Point(121, 87);
            this.cboInsumo.Name = "cboInsumo";
            this.cboInsumo.Size = new System.Drawing.Size(121, 21);
            this.cboInsumo.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(37, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Insumo:";
            // 
            // nudCantidad
            // 
            this.nudCantidad.DecimalPlaces = 3;
            this.nudCantidad.Location = new System.Drawing.Point(436, 88);
            this.nudCantidad.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(120, 20);
            this.nudCantidad.TabIndex = 6;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(358, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Cantidad:";
            // 
            // lblUnidadMedida
            // 
            this.lblUnidadMedida.AutoSize = true;
            this.lblUnidadMedida.Location = new System.Drawing.Point(587, 90);
            this.lblUnidadMedida.Name = "lblUnidadMedida";
            this.lblUnidadMedida.Size = new System.Drawing.Size(85, 13);
            this.lblUnidadMedida.TabIndex = 8;
            this.lblUnidadMedida.Text = "Unidad Medida: ";
            // 
            // btnAgregarPreparacion
            // 
            this.btnAgregarPreparacion.Location = new System.Drawing.Point(681, 130);
            this.btnAgregarPreparacion.Name = "btnAgregarPreparacion";
            this.btnAgregarPreparacion.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarPreparacion.TabIndex = 9;
            this.btnAgregarPreparacion.Text = "Agregar";
            this.btnAgregarPreparacion.UseVisualStyleBackColor = true;
            // 
            // dgvDetalles
            // 
            this.dgvDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalles.Location = new System.Drawing.Point(40, 174);
            this.dgvDetalles.Name = "dgvDetalles";
            this.dgvDetalles.Size = new System.Drawing.Size(702, 150);
            this.dgvDetalles.TabIndex = 10;
            // 
            // btnQuitar
            // 
            this.btnQuitar.Location = new System.Drawing.Point(212, 356);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(75, 23);
            this.btnQuitar.TabIndex = 11;
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(481, 356);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrar.TabIndex = 12;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(628, 607);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 13;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // cboPreparacion
            // 
            this.cboPreparacion.FormattingEnabled = true;
            this.cboPreparacion.Location = new System.Drawing.Point(121, 429);
            this.cboPreparacion.Name = "cboPreparacion";
            this.cboPreparacion.Size = new System.Drawing.Size(121, 21);
            this.cboPreparacion.TabIndex = 14;
            // 
            // nudCantidadPreparacion
            // 
            this.nudCantidadPreparacion.DecimalPlaces = 3;
            this.nudCantidadPreparacion.Location = new System.Drawing.Point(436, 427);
            this.nudCantidadPreparacion.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudCantidadPreparacion.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nudCantidadPreparacion.Name = "nudCantidadPreparacion";
            this.nudCantidadPreparacion.Size = new System.Drawing.Size(120, 20);
            this.nudCantidadPreparacion.TabIndex = 15;
            this.nudCantidadPreparacion.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(37, 427);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Preparacion:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(303, 427);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 13);
            this.label6.TabIndex = 17;
            this.label6.Text = "Cantidad-Preparacion:";
            // 
            // lblUnidadPreparacion
            // 
            this.lblUnidadPreparacion.AutoSize = true;
            this.lblUnidadPreparacion.Location = new System.Drawing.Point(587, 429);
            this.lblUnidadPreparacion.Name = "lblUnidadPreparacion";
            this.lblUnidadPreparacion.Size = new System.Drawing.Size(85, 13);
            this.lblUnidadPreparacion.TabIndex = 18;
            this.lblUnidadPreparacion.Text = "Unidad Medida: ";
            // 
            // dgvPreparaciones
            // 
            this.dgvPreparaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreparaciones.Location = new System.Drawing.Point(40, 475);
            this.dgvPreparaciones.Name = "dgvPreparaciones";
            this.dgvPreparaciones.Size = new System.Drawing.Size(702, 114);
            this.dgvPreparaciones.TabIndex = 19;
            // 
            // btnQuitarPreparacion
            // 
            this.btnQuitarPreparacion.Location = new System.Drawing.Point(451, 607);
            this.btnQuitarPreparacion.Name = "btnQuitarPreparacion";
            this.btnQuitarPreparacion.Size = new System.Drawing.Size(75, 23);
            this.btnQuitarPreparacion.TabIndex = 20;
            this.btnQuitarPreparacion.Text = "Quitar";
            this.btnQuitarPreparacion.UseVisualStyleBackColor = true;
            // 
            // mantenedorReceta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 653);
            this.Controls.Add(this.btnQuitarPreparacion);
            this.Controls.Add(this.dgvPreparaciones);
            this.Controls.Add(this.lblUnidadPreparacion);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nudCantidadPreparacion);
            this.Controls.Add(this.cboPreparacion);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.dgvDetalles);
            this.Controls.Add(this.btnAgregarPreparacion);
            this.Controls.Add(this.lblUnidadMedida);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboInsumo);
            this.Controls.Add(this.nudRendimiento);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboProducto);
            this.Name = "mantenedorReceta";
            this.Text = "mantenedorReceta";
            ((System.ComponentModel.ISupportInitialize)(this.nudRendimiento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidadPreparacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreparaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudRendimiento;
        private System.Windows.Forms.ComboBox cboInsumo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblUnidadMedida;
        private System.Windows.Forms.Button btnAgregarPreparacion;
        private System.Windows.Forms.DataGridView dgvDetalles;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.ComboBox cboPreparacion;
        private System.Windows.Forms.NumericUpDown nudCantidadPreparacion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblUnidadPreparacion;
        private System.Windows.Forms.DataGridView dgvPreparaciones;
        private System.Windows.Forms.Button btnQuitarPreparacion;
    }
}