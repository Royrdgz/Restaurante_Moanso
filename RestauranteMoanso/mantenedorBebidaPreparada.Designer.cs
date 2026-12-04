namespace RestauranteMoanso
{
    partial class mantenedorBebidaPreparada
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
            this.Presentaciones = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtNombrePresentacion = new System.Windows.Forms.TextBox();
            this.nudVolumenMl = new System.Windows.Forms.NumericUpDown();
            this.btnRegistrarPresentacion = new System.Windows.Forms.Button();
            this.dgvPresentaciones = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboProducto = new System.Windows.Forms.ComboBox();
            this.cboPreparacion = new System.Windows.Forms.ComboBox();
            this.btnVincularBebida = new System.Windows.Forms.Button();
            this.dgvBebidas = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cboBebida = new System.Windows.Forms.ComboBox();
            this.cboPresentacion = new System.Windows.Forms.ComboBox();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.btnRegistrarPrecio = new System.Windows.Forms.Button();
            this.dgvPrecios = new System.Windows.Forms.DataGridView();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.Presentaciones.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVolumenMl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPresentaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBebidas)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrecios)).BeginInit();
            this.SuspendLayout();
            // 
            // Presentaciones
            // 
            this.Presentaciones.Controls.Add(this.label2);
            this.Presentaciones.Controls.Add(this.label1);
            this.Presentaciones.Controls.Add(this.dgvPresentaciones);
            this.Presentaciones.Controls.Add(this.btnRegistrarPresentacion);
            this.Presentaciones.Controls.Add(this.nudVolumenMl);
            this.Presentaciones.Controls.Add(this.txtNombrePresentacion);
            this.Presentaciones.Location = new System.Drawing.Point(12, 12);
            this.Presentaciones.Name = "Presentaciones";
            this.Presentaciones.Size = new System.Drawing.Size(776, 177);
            this.Presentaciones.TabIndex = 0;
            this.Presentaciones.TabStop = false;
            this.Presentaciones.Text = "Presentaciones";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.dgvBebidas);
            this.groupBox2.Controls.Add(this.btnVincularBebida);
            this.groupBox2.Controls.Add(this.cboPreparacion);
            this.groupBox2.Controls.Add(this.cboProducto);
            this.groupBox2.Location = new System.Drawing.Point(12, 218);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(757, 169);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Bebida + Preparacion";
            // 
            // txtNombrePresentacion
            // 
            this.txtNombrePresentacion.Location = new System.Drawing.Point(140, 40);
            this.txtNombrePresentacion.Name = "txtNombrePresentacion";
            this.txtNombrePresentacion.Size = new System.Drawing.Size(100, 20);
            this.txtNombrePresentacion.TabIndex = 0;
            // 
            // nudVolumenMl
            // 
            this.nudVolumenMl.Location = new System.Drawing.Point(406, 39);
            this.nudVolumenMl.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudVolumenMl.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudVolumenMl.Name = "nudVolumenMl";
            this.nudVolumenMl.Size = new System.Drawing.Size(120, 20);
            this.nudVolumenMl.TabIndex = 1;
            this.nudVolumenMl.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // btnRegistrarPresentacion
            // 
            this.btnRegistrarPresentacion.Location = new System.Drawing.Point(607, 36);
            this.btnRegistrarPresentacion.Name = "btnRegistrarPresentacion";
            this.btnRegistrarPresentacion.Size = new System.Drawing.Size(126, 23);
            this.btnRegistrarPresentacion.TabIndex = 2;
            this.btnRegistrarPresentacion.Text = "Registrar Presentacion";
            this.btnRegistrarPresentacion.UseVisualStyleBackColor = true;
            // 
            // dgvPresentaciones
            // 
            this.dgvPresentaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPresentaciones.Location = new System.Drawing.Point(11, 73);
            this.dgvPresentaciones.Name = "dgvPresentaciones";
            this.dgvPresentaciones.Size = new System.Drawing.Size(746, 91);
            this.dgvPresentaciones.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nombre Presentacion:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(329, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Volumen:";
            // 
            // cboProducto
            // 
            this.cboProducto.FormattingEnabled = true;
            this.cboProducto.Location = new System.Drawing.Point(78, 43);
            this.cboProducto.Name = "cboProducto";
            this.cboProducto.Size = new System.Drawing.Size(121, 21);
            this.cboProducto.TabIndex = 2;
            // 
            // cboPreparacion
            // 
            this.cboPreparacion.FormattingEnabled = true;
            this.cboPreparacion.Location = new System.Drawing.Point(395, 41);
            this.cboPreparacion.Name = "cboPreparacion";
            this.cboPreparacion.Size = new System.Drawing.Size(121, 21);
            this.cboPreparacion.TabIndex = 3;
            // 
            // btnVincularBebida
            // 
            this.btnVincularBebida.Location = new System.Drawing.Point(621, 41);
            this.btnVincularBebida.Name = "btnVincularBebida";
            this.btnVincularBebida.Size = new System.Drawing.Size(75, 23);
            this.btnVincularBebida.TabIndex = 4;
            this.btnVincularBebida.Text = "Vincular";
            this.btnVincularBebida.UseVisualStyleBackColor = true;
            // 
            // dgvBebidas
            // 
            this.dgvBebidas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBebidas.Location = new System.Drawing.Point(19, 84);
            this.dgvBebidas.Name = "dgvBebidas";
            this.dgvBebidas.Size = new System.Drawing.Size(713, 71);
            this.dgvBebidas.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Bebida: ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(291, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Preparacion:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.dgvPrecios);
            this.groupBox1.Controls.Add(this.btnRegistrarPrecio);
            this.groupBox1.Controls.Add(this.nudPrecio);
            this.groupBox1.Controls.Add(this.cboPresentacion);
            this.groupBox1.Controls.Add(this.cboBebida);
            this.groupBox1.Location = new System.Drawing.Point(16, 410);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(752, 152);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Precios";
            // 
            // cboBebida
            // 
            this.cboBebida.FormattingEnabled = true;
            this.cboBebida.Location = new System.Drawing.Point(74, 40);
            this.cboBebida.Name = "cboBebida";
            this.cboBebida.Size = new System.Drawing.Size(121, 21);
            this.cboBebida.TabIndex = 0;
            // 
            // cboPresentacion
            // 
            this.cboPresentacion.FormattingEnabled = true;
            this.cboPresentacion.Location = new System.Drawing.Point(301, 43);
            this.cboPresentacion.Name = "cboPresentacion";
            this.cboPresentacion.Size = new System.Drawing.Size(121, 21);
            this.cboPresentacion.TabIndex = 1;
            // 
            // nudPrecio
            // 
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Location = new System.Drawing.Point(531, 43);
            this.nudPrecio.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudPrecio.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(64, 20);
            this.nudPrecio.TabIndex = 2;
            this.nudPrecio.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRegistrarPrecio
            // 
            this.btnRegistrarPrecio.Location = new System.Drawing.Point(644, 40);
            this.btnRegistrarPrecio.Name = "btnRegistrarPrecio";
            this.btnRegistrarPrecio.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrarPrecio.TabIndex = 3;
            this.btnRegistrarPrecio.Text = "Registrar";
            this.btnRegistrarPrecio.UseVisualStyleBackColor = true;
            // 
            // dgvPrecios
            // 
            this.dgvPrecios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrecios.Location = new System.Drawing.Point(16, 79);
            this.dgvPrecios.Name = "dgvPrecios";
            this.dgvPrecios.Size = new System.Drawing.Size(724, 63);
            this.dgvPrecios.TabIndex = 4;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(704, 574);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 5;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Bebida:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(241, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(72, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Presentacion:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(482, 46);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 8;
            this.label7.Text = "Precio:";
            // 
            // mantenedorBebidaPreparada
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 609);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.Presentaciones);
            this.Name = "mantenedorBebidaPreparada";
            this.Text = "mantenedorBebidaPreparada";
            this.Presentaciones.ResumeLayout(false);
            this.Presentaciones.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVolumenMl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPresentaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBebidas)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrecios)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Presentaciones;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvPresentaciones;
        private System.Windows.Forms.Button btnRegistrarPresentacion;
        private System.Windows.Forms.NumericUpDown nudVolumenMl;
        private System.Windows.Forms.TextBox txtNombrePresentacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvBebidas;
        private System.Windows.Forms.Button btnVincularBebida;
        private System.Windows.Forms.ComboBox cboPreparacion;
        private System.Windows.Forms.ComboBox cboProducto;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnRegistrarPrecio;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.ComboBox cboPresentacion;
        private System.Windows.Forms.ComboBox cboBebida;
        private System.Windows.Forms.DataGridView dgvPrecios;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
    }
}