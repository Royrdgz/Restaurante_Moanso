namespace RestauranteMoanso
{
    partial class PantallaCocina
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
            this.dgvPedidosCocina = new System.Windows.Forms.DataGridView();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnEnPreparacion = new System.Windows.Forms.Button();
            this.btnPreparado = new System.Windows.Forms.Button();
            this.cboAreaCocina = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAvanzarEstado = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidosCocina)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPedidosCocina
            // 
            this.dgvPedidosCocina.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidosCocina.Location = new System.Drawing.Point(54, 65);
            this.dgvPedidosCocina.Name = "dgvPedidosCocina";
            this.dgvPedidosCocina.Size = new System.Drawing.Size(688, 279);
            this.dgvPedidosCocina.TabIndex = 0;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(492, 387);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(75, 23);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(647, 387);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 2;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            // 
            // btnEnPreparacion
            // 
            this.btnEnPreparacion.Location = new System.Drawing.Point(110, 387);
            this.btnEnPreparacion.Name = "btnEnPreparacion";
            this.btnEnPreparacion.Size = new System.Drawing.Size(95, 23);
            this.btnEnPreparacion.TabIndex = 3;
            this.btnEnPreparacion.Text = "EnPreparacion";
            this.btnEnPreparacion.UseVisualStyleBackColor = true;
            // 
            // btnPreparado
            // 
            this.btnPreparado.Location = new System.Drawing.Point(291, 387);
            this.btnPreparado.Name = "btnPreparado";
            this.btnPreparado.Size = new System.Drawing.Size(75, 23);
            this.btnPreparado.TabIndex = 4;
            this.btnPreparado.Text = "Preparado";
            this.btnPreparado.UseVisualStyleBackColor = true;
            // 
            // cboAreaCocina
            // 
            this.cboAreaCocina.FormattingEnabled = true;
            this.cboAreaCocina.Location = new System.Drawing.Point(174, 25);
            this.cboAreaCocina.Name = "cboAreaCocina";
            this.cboAreaCocina.Size = new System.Drawing.Size(121, 21);
            this.cboAreaCocina.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Area Cocina:";
            // 
            // btnAvanzarEstado
            // 
            this.btnAvanzarEstado.Location = new System.Drawing.Point(446, 23);
            this.btnAvanzarEstado.Name = "btnAvanzarEstado";
            this.btnAvanzarEstado.Size = new System.Drawing.Size(121, 23);
            this.btnAvanzarEstado.TabIndex = 8;
            this.btnAvanzarEstado.Text = "AvanzarEstado";
            this.btnAvanzarEstado.UseVisualStyleBackColor = true;
            // 
            // PantallaCocina
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAvanzarEstado);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboAreaCocina);
            this.Controls.Add(this.btnPreparado);
            this.Controls.Add(this.btnEnPreparacion);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.dgvPedidosCocina);
            this.Name = "PantallaCocina";
            this.Text = "PantallaCocina";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidosCocina)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPedidosCocina;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnEnPreparacion;
        private System.Windows.Forms.Button btnPreparado;
        private System.Windows.Forms.ComboBox cboAreaCocina;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAvanzarEstado;
    }
}