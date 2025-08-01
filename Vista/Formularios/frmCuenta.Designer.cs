namespace Vista.Formularios
{
    partial class frmCuenta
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
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCrearClientes = new System.Windows.Forms.Button();
            this.dgvCuenta = new System.Windows.Forms.DataGridView();
            this.txtTipoCuenta = new System.Windows.Forms.TextBox();
            this.txtSaldoCuenta = new System.Windows.Forms.TextBox();
            this.lblSaldoCuenta = new System.Windows.Forms.Label();
            this.lblTipoCuenta = new System.Windows.Forms.Label();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuenta)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(584, 240);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(163, 50);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCrearClientes
            // 
            this.btnCrearClientes.Location = new System.Drawing.Point(227, 240);
            this.btnCrearClientes.Name = "btnCrearClientes";
            this.btnCrearClientes.Size = new System.Drawing.Size(163, 50);
            this.btnCrearClientes.TabIndex = 12;
            this.btnCrearClientes.Text = "Crear cuenta";
            this.btnCrearClientes.UseVisualStyleBackColor = true;
            // 
            // dgvCuenta
            // 
            this.dgvCuenta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCuenta.Location = new System.Drawing.Point(209, 315);
            this.dgvCuenta.Name = "dgvCuenta";
            this.dgvCuenta.Size = new System.Drawing.Size(556, 260);
            this.dgvCuenta.TabIndex = 10;
            // 
            // txtTipoCuenta
            // 
            this.txtTipoCuenta.Location = new System.Drawing.Point(566, 92);
            this.txtTipoCuenta.Name = "txtTipoCuenta";
            this.txtTipoCuenta.Size = new System.Drawing.Size(236, 20);
            this.txtTipoCuenta.TabIndex = 7;
            // 
            // txtSaldoCuenta
            // 
            this.txtSaldoCuenta.Location = new System.Drawing.Point(162, 192);
            this.txtSaldoCuenta.Name = "txtSaldoCuenta";
            this.txtSaldoCuenta.Size = new System.Drawing.Size(236, 20);
            this.txtSaldoCuenta.TabIndex = 8;
            // 
            // lblSaldoCuenta
            // 
            this.lblSaldoCuenta.AutoSize = true;
            this.lblSaldoCuenta.Location = new System.Drawing.Point(159, 162);
            this.lblSaldoCuenta.Name = "lblSaldoCuenta";
            this.lblSaldoCuenta.Size = new System.Drawing.Size(96, 13);
            this.lblSaldoCuenta.TabIndex = 4;
            this.lblSaldoCuenta.Text = "Saldo de la cuenta";
            // 
            // lblTipoCuenta
            // 
            this.lblTipoCuenta.AutoSize = true;
            this.lblTipoCuenta.Location = new System.Drawing.Point(563, 63);
            this.lblTipoCuenta.Name = "lblTipoCuenta";
            this.lblTipoCuenta.Size = new System.Drawing.Size(79, 13);
            this.lblTipoCuenta.TabIndex = 5;
            this.lblTipoCuenta.Text = "Tipo de cuenta";
            // 
            // lblNombreCliente
            // 
            this.lblNombreCliente.AutoSize = true;
            this.lblNombreCliente.Location = new System.Drawing.Point(159, 63);
            this.lblNombreCliente.Name = "lblNombreCliente";
            this.lblNombreCliente.Size = new System.Drawing.Size(39, 13);
            this.lblNombreCliente.TabIndex = 6;
            this.lblNombreCliente.Text = "Cliente";
            // 
            // cmbCliente
            // 
            this.cmbCliente.FormattingEnabled = true;
            this.cmbCliente.Location = new System.Drawing.Point(162, 92);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(236, 21);
            this.cmbCliente.TabIndex = 13;
            // 
            // frmCuenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 643);
            this.Controls.Add(this.cmbCliente);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCrearClientes);
            this.Controls.Add(this.dgvCuenta);
            this.Controls.Add(this.txtTipoCuenta);
            this.Controls.Add(this.txtSaldoCuenta);
            this.Controls.Add(this.lblSaldoCuenta);
            this.Controls.Add(this.lblTipoCuenta);
            this.Controls.Add(this.lblNombreCliente);
            this.Name = "frmCuenta";
            this.Text = "frmCuenta";
            this.Load += new System.EventHandler(this.frmCuenta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuenta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCrearClientes;
        private System.Windows.Forms.DataGridView dgvCuenta;
        private System.Windows.Forms.TextBox txtTipoCuenta;
        private System.Windows.Forms.TextBox txtSaldoCuenta;
        private System.Windows.Forms.Label lblSaldoCuenta;
        private System.Windows.Forms.Label lblTipoCuenta;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.ComboBox cmbCliente;
    }
}