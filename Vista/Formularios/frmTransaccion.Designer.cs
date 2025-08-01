namespace Vista.Formularios
{
    partial class frmTransaccion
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
            this.cmbCuenta = new System.Windows.Forms.ComboBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCrearClientes = new System.Windows.Forms.Button();
            this.dgvTransacciones = new System.Windows.Forms.DataGridView();
            this.txtTipoCuenta = new System.Windows.Forms.TextBox();
            this.txtSaldoCuenta = new System.Windows.Forms.TextBox();
            this.lblMontoTransaccion = new System.Windows.Forms.Label();
            this.lblTipoTransaccion = new System.Windows.Forms.Label();
            this.lblCuenta = new System.Windows.Forms.Label();
            this.lblFechaTransaccion = new System.Windows.Forms.Label();
            this.dtpFechaTransaccion = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacciones)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbCuenta
            // 
            this.cmbCuenta.FormattingEnabled = true;
            this.cmbCuenta.Location = new System.Drawing.Point(185, 94);
            this.cmbCuenta.Name = "cmbCuenta";
            this.cmbCuenta.Size = new System.Drawing.Size(236, 21);
            this.cmbCuenta.TabIndex = 22;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(607, 242);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(163, 50);
            this.btnLimpiar.TabIndex = 20;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCrearClientes
            // 
            this.btnCrearClientes.Location = new System.Drawing.Point(250, 242);
            this.btnCrearClientes.Name = "btnCrearClientes";
            this.btnCrearClientes.Size = new System.Drawing.Size(163, 50);
            this.btnCrearClientes.TabIndex = 21;
            this.btnCrearClientes.Text = "Crear cuenta";
            this.btnCrearClientes.UseVisualStyleBackColor = true;
            // 
            // dgvTransacciones
            // 
            this.dgvTransacciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransacciones.Location = new System.Drawing.Point(232, 317);
            this.dgvTransacciones.Name = "dgvTransacciones";
            this.dgvTransacciones.Size = new System.Drawing.Size(556, 260);
            this.dgvTransacciones.TabIndex = 19;
            // 
            // txtTipoCuenta
            // 
            this.txtTipoCuenta.Location = new System.Drawing.Point(589, 94);
            this.txtTipoCuenta.Name = "txtTipoCuenta";
            this.txtTipoCuenta.Size = new System.Drawing.Size(236, 20);
            this.txtTipoCuenta.TabIndex = 17;
            // 
            // txtSaldoCuenta
            // 
            this.txtSaldoCuenta.Location = new System.Drawing.Point(185, 194);
            this.txtSaldoCuenta.Name = "txtSaldoCuenta";
            this.txtSaldoCuenta.Size = new System.Drawing.Size(236, 20);
            this.txtSaldoCuenta.TabIndex = 18;
            // 
            // lblMontoTransaccion
            // 
            this.lblMontoTransaccion.AutoSize = true;
            this.lblMontoTransaccion.Location = new System.Drawing.Point(182, 164);
            this.lblMontoTransaccion.Name = "lblMontoTransaccion";
            this.lblMontoTransaccion.Size = new System.Drawing.Size(121, 13);
            this.lblMontoTransaccion.TabIndex = 14;
            this.lblMontoTransaccion.Text = "Monto de la transacción";
            // 
            // lblTipoTransaccion
            // 
            this.lblTipoTransaccion.AutoSize = true;
            this.lblTipoTransaccion.Location = new System.Drawing.Point(586, 65);
            this.lblTipoTransaccion.Name = "lblTipoTransaccion";
            this.lblTipoTransaccion.Size = new System.Drawing.Size(101, 13);
            this.lblTipoTransaccion.TabIndex = 15;
            this.lblTipoTransaccion.Text = "Tipo de transacción";
            // 
            // lblCuenta
            // 
            this.lblCuenta.AutoSize = true;
            this.lblCuenta.Location = new System.Drawing.Point(182, 65);
            this.lblCuenta.Name = "lblCuenta";
            this.lblCuenta.Size = new System.Drawing.Size(41, 13);
            this.lblCuenta.TabIndex = 16;
            this.lblCuenta.Text = "Cuenta";
            // 
            // lblFechaTransaccion
            // 
            this.lblFechaTransaccion.AutoSize = true;
            this.lblFechaTransaccion.Location = new System.Drawing.Point(586, 164);
            this.lblFechaTransaccion.Name = "lblFechaTransaccion";
            this.lblFechaTransaccion.Size = new System.Drawing.Size(121, 13);
            this.lblFechaTransaccion.TabIndex = 14;
            this.lblFechaTransaccion.Text = "Fecha de la transacción";
            // 
            // dtpFechaTransaccion
            // 
            this.dtpFechaTransaccion.Location = new System.Drawing.Point(589, 194);
            this.dtpFechaTransaccion.Name = "dtpFechaTransaccion";
            this.dtpFechaTransaccion.Size = new System.Drawing.Size(236, 20);
            this.dtpFechaTransaccion.TabIndex = 23;
            // 
            // frmTransaccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 643);
            this.Controls.Add(this.dtpFechaTransaccion);
            this.Controls.Add(this.cmbCuenta);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCrearClientes);
            this.Controls.Add(this.dgvTransacciones);
            this.Controls.Add(this.txtTipoCuenta);
            this.Controls.Add(this.txtSaldoCuenta);
            this.Controls.Add(this.lblFechaTransaccion);
            this.Controls.Add(this.lblMontoTransaccion);
            this.Controls.Add(this.lblTipoTransaccion);
            this.Controls.Add(this.lblCuenta);
            this.Name = "frmTransaccion";
            this.Text = "frmTransaccion";
            this.Load += new System.EventHandler(this.frmTransaccion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCuenta;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCrearClientes;
        private System.Windows.Forms.DataGridView dgvTransacciones;
        private System.Windows.Forms.TextBox txtTipoCuenta;
        private System.Windows.Forms.TextBox txtSaldoCuenta;
        private System.Windows.Forms.Label lblMontoTransaccion;
        private System.Windows.Forms.Label lblTipoTransaccion;
        private System.Windows.Forms.Label lblCuenta;
        private System.Windows.Forms.Label lblFechaTransaccion;
        private System.Windows.Forms.DateTimePicker dtpFechaTransaccion;
    }
}