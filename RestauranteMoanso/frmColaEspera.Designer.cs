namespace RestauranteMoanso
{
    partial class frmColaEspera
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
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.nudcantPersonas = new System.Windows.Forms.NumericUpDown();
            this.btnRegistrarTicket = new System.Windows.Forms.Button();
            this.dgvTickets = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnRetiro = new System.Windows.Forms.Button();
            this.btnLlamarTicket = new System.Windows.Forms.Button();
            this.btnCancelarTicket = new System.Windows.Forms.Button();
            this.btnAsignarMesa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudcantPersonas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNombreCliente
            // 
            this.txtNombreCliente.Location = new System.Drawing.Point(123, 36);
            this.txtNombreCliente.Name = "txtNombreCliente";
            this.txtNombreCliente.Size = new System.Drawing.Size(100, 20);
            this.txtNombreCliente.TabIndex = 0;
            // 
            // nudcantPersonas
            // 
            this.nudcantPersonas.Location = new System.Drawing.Point(482, 37);
            this.nudcantPersonas.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudcantPersonas.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudcantPersonas.Name = "nudcantPersonas";
            this.nudcantPersonas.Size = new System.Drawing.Size(68, 20);
            this.nudcantPersonas.TabIndex = 1;
            this.nudcantPersonas.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRegistrarTicket
            // 
            this.btnRegistrarTicket.Location = new System.Drawing.Point(644, 31);
            this.btnRegistrarTicket.Name = "btnRegistrarTicket";
            this.btnRegistrarTicket.Size = new System.Drawing.Size(75, 23);
            this.btnRegistrarTicket.TabIndex = 2;
            this.btnRegistrarTicket.Text = "Registrar Turno";
            this.btnRegistrarTicket.UseVisualStyleBackColor = true;
            // 
            // dgvTickets
            // 
            this.dgvTickets.AllowUserToAddRows = false;
            this.dgvTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTickets.Location = new System.Drawing.Point(29, 137);
            this.dgvTickets.MultiSelect = false;
            this.dgvTickets.Name = "dgvTickets";
            this.dgvTickets.ReadOnly = true;
            this.dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTickets.Size = new System.Drawing.Size(736, 205);
            this.dgvTickets.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AccessibleRole = System.Windows.Forms.AccessibleRole.MenuPopup;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(29, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Nombre:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(331, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cantidad de Personas:";
            // 
            // btnRetiro
            // 
            this.btnRetiro.Location = new System.Drawing.Point(272, 394);
            this.btnRetiro.Name = "btnRetiro";
            this.btnRetiro.Size = new System.Drawing.Size(75, 23);
            this.btnRetiro.TabIndex = 6;
            this.btnRetiro.Text = "Retiro";
            this.btnRetiro.UseVisualStyleBackColor = true;
            // 
            // btnLlamarTicket
            // 
            this.btnLlamarTicket.Location = new System.Drawing.Point(70, 394);
            this.btnLlamarTicket.Name = "btnLlamarTicket";
            this.btnLlamarTicket.Size = new System.Drawing.Size(81, 23);
            this.btnLlamarTicket.TabIndex = 7;
            this.btnLlamarTicket.Text = "Llamar Turno";
            this.btnLlamarTicket.UseVisualStyleBackColor = true;
            // 
            // btnCancelarTicket
            // 
            this.btnCancelarTicket.Location = new System.Drawing.Point(454, 394);
            this.btnCancelarTicket.Name = "btnCancelarTicket";
            this.btnCancelarTicket.Size = new System.Drawing.Size(75, 23);
            this.btnCancelarTicket.TabIndex = 8;
            this.btnCancelarTicket.Text = "Cancelar";
            this.btnCancelarTicket.UseVisualStyleBackColor = true;
            // 
            // btnAsignarMesa
            // 
            this.btnAsignarMesa.Location = new System.Drawing.Point(624, 394);
            this.btnAsignarMesa.Name = "btnAsignarMesa";
            this.btnAsignarMesa.Size = new System.Drawing.Size(106, 23);
            this.btnAsignarMesa.TabIndex = 9;
            this.btnAsignarMesa.Text = "Asignar Mesa";
            this.btnAsignarMesa.UseVisualStyleBackColor = true;
            // 
            // frmColaEspera
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAsignarMesa);
            this.Controls.Add(this.btnCancelarTicket);
            this.Controls.Add(this.btnLlamarTicket);
            this.Controls.Add(this.btnRetiro);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvTickets);
            this.Controls.Add(this.btnRegistrarTicket);
            this.Controls.Add(this.nudcantPersonas);
            this.Controls.Add(this.txtNombreCliente);
            this.Name = "frmColaEspera";
            this.Text = "frmColaEspera";
            ((System.ComponentModel.ISupportInitialize)(this.nudcantPersonas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTickets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.NumericUpDown nudcantPersonas;
        private System.Windows.Forms.Button btnRegistrarTicket;
        private System.Windows.Forms.DataGridView dgvTickets;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRetiro;
        private System.Windows.Forms.Button btnLlamarTicket;
        private System.Windows.Forms.Button btnCancelarTicket;
        private System.Windows.Forms.Button btnAsignarMesa;
    }
}