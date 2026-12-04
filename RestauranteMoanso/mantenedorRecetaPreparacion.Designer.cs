namespace RestauranteMoanso
{
    partial class mantenedorRecetaPreparacion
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
            this.cboPreparacion = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nudRendimiento = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.lblUnidadPreparacion = new System.Windows.Forms.Label();
            this.cboInsumo = new System.Windows.Forms.ComboBox();
            this.lblInsumo = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUnidadInsumo = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dgvDetalles = new System.Windows.Forms.DataGridView();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudRendimiento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).BeginInit();
            this.SuspendLayout();
            // 
            // cboPreparacion
            // 
            this.cboPreparacion.FormattingEnabled = true;
            this.cboPreparacion.Location = new System.Drawing.Point(131, 35);
            this.cboPreparacion.Name = "cboPreparacion";
            this.cboPreparacion.Size = new System.Drawing.Size(121, 21);
            this.cboPreparacion.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Prepracion:";
            // 
            // nudRendimiento
            // 
            this.nudRendimiento.DecimalPlaces = 3;
            this.nudRendimiento.Location = new System.Drawing.Point(461, 36);
            this.nudRendimiento.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudRendimiento.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.nudRendimiento.Name = "nudRendimiento";
            this.nudRendimiento.Size = new System.Drawing.Size(120, 20);
            this.nudRendimiento.TabIndex = 2;
            this.nudRendimiento.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(374, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Rendimiento:";
            // 
            // lblUnidadPreparacion
            // 
            this.lblUnidadPreparacion.AutoSize = true;
            this.lblUnidadPreparacion.Location = new System.Drawing.Point(611, 38);
            this.lblUnidadPreparacion.Name = "lblUnidadPreparacion";
            this.lblUnidadPreparacion.Size = new System.Drawing.Size(101, 13);
            this.lblUnidadPreparacion.TabIndex = 4;
            this.lblUnidadPreparacion.Text = "Unidad Preparacion";
            // 
            // cboInsumo
            // 
            this.cboInsumo.FormattingEnabled = true;
            this.cboInsumo.Location = new System.Drawing.Point(131, 89);
            this.cboInsumo.Name = "cboInsumo";
            this.cboInsumo.Size = new System.Drawing.Size(121, 21);
            this.cboInsumo.TabIndex = 5;
            // 
            // lblInsumo
            // 
            this.lblInsumo.AutoSize = true;
            this.lblInsumo.Location = new System.Drawing.Point(23, 89);
            this.lblInsumo.Name = "lblInsumo";
            this.lblInsumo.Size = new System.Drawing.Size(44, 13);
            this.lblInsumo.TabIndex = 6;
            this.lblInsumo.Text = "Insumo:";
            // 
            // nudCantidad
            // 
            this.nudCantidad.DecimalPlaces = 3;
            this.nudCantidad.Location = new System.Drawing.Point(461, 90);
            this.nudCantidad.Maximum = new decimal(new int[] {
            100000,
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
            this.nudCantidad.TabIndex = 7;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(374, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Cantidad:";
            // 
            // lblUnidadInsumo
            // 
            this.lblUnidadInsumo.AutoSize = true;
            this.lblUnidadInsumo.Location = new System.Drawing.Point(611, 92);
            this.lblUnidadInsumo.Name = "lblUnidadInsumo";
            this.lblUnidadInsumo.Size = new System.Drawing.Size(78, 13);
            this.lblUnidadInsumo.TabIndex = 9;
            this.lblUnidadInsumo.Text = "Unidad Insumo";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(478, 144);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 10;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            // 
            // dgvDetalles
            // 
            this.dgvDetalles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalles.Location = new System.Drawing.Point(26, 210);
            this.dgvDetalles.Name = "dgvDetalles";
            this.dgvDetalles.Size = new System.Drawing.Size(730, 150);
            this.dgvDetalles.TabIndex = 11;
            // 
            // btnQuitar
            // 
            this.btnQuitar.Location = new System.Drawing.Point(131, 388);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(75, 23);
            this.btnQuitar.TabIndex = 12;
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(351, 388);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrar.TabIndex = 13;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(614, 388);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 14;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // mantenedorRecetaPreparacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.dgvDetalles);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.lblUnidadInsumo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.lblInsumo);
            this.Controls.Add(this.cboInsumo);
            this.Controls.Add(this.lblUnidadPreparacion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nudRendimiento);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboPreparacion);
            this.Name = "mantenedorRecetaPreparacion";
            this.Text = "mantenedorRecetaPreparacion";
            ((System.ComponentModel.ISupportInitialize)(this.nudRendimiento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboPreparacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudRendimiento;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblUnidadPreparacion;
        private System.Windows.Forms.ComboBox cboInsumo;
        private System.Windows.Forms.Label lblInsumo;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblUnidadInsumo;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dgvDetalles;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnCerrar;
    }
}