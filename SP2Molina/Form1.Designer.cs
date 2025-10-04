namespace SP2Molina
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            this.lblTipoCabaña = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblPersonas = new System.Windows.Forms.Label();
            this.cmbPersonas = new System.Windows.Forms.ComboBox();
            this.lblDìas = new System.Windows.Forms.Label();
            this.txtDias = new System.Windows.Forms.TextBox();
            this.lblAdicionales = new System.Windows.Forms.Label();
            this.chkCocina = new System.Windows.Forms.CheckBox();
            this.chkHeladeras = new System.Windows.Forms.CheckBox();
            this.chkTelevisor = new System.Windows.Forms.CheckBox();
            this.lblFormaPago = new System.Windows.Forms.Label();
            this.rtbTarjeta = new System.Windows.Forms.RadioButton();
            this.rbtEfectivo = new System.Windows.Forms.RadioButton();
            this.lblTarjetas = new System.Windows.Forms.Label();
            this.cmbTarjetas = new System.Windows.Forms.ComboBox();
            this.lblTitularReserva = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblTelèfono = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.mskTelefono = new System.Windows.Forms.MaskedTextBox();
            this.SuspendLayout();
            // 
            // lblTipoCabaña
            // 
            this.lblTipoCabaña.AutoSize = true;
            this.lblTipoCabaña.Location = new System.Drawing.Point(18, 18);
            this.lblTipoCabaña.Name = "lblTipoCabaña";
            this.lblTipoCabaña.Size = new System.Drawing.Size(105, 16);
            this.lblTipoCabaña.TabIndex = 0;
            this.lblTipoCabaña.Text = "Tipo de Cabaña";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(43, 76);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(35, 16);
            this.lblTipo.TabIndex = 1;
            this.lblTipo.Text = "Tipo";
            // 
            // cmbTipo
            // 
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(116, 68);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(121, 24);
            this.cmbTipo.TabIndex = 2;
            this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
            // 
            // lblPersonas
            // 
            this.lblPersonas.AutoSize = true;
            this.lblPersonas.Location = new System.Drawing.Point(275, 76);
            this.lblPersonas.Name = "lblPersonas";
            this.lblPersonas.Size = new System.Drawing.Size(65, 16);
            this.lblPersonas.TabIndex = 3;
            this.lblPersonas.Text = "Personas";
            // 
            // cmbPersonas
            // 
            this.cmbPersonas.FormattingEnabled = true;
            this.cmbPersonas.Location = new System.Drawing.Point(378, 68);
            this.cmbPersonas.Name = "cmbPersonas";
            this.cmbPersonas.Size = new System.Drawing.Size(56, 24);
            this.cmbPersonas.TabIndex = 4;
            // 
            // lblDìas
            // 
            this.lblDìas.AutoSize = true;
            this.lblDìas.Location = new System.Drawing.Point(472, 76);
            this.lblDìas.Name = "lblDìas";
            this.lblDìas.Size = new System.Drawing.Size(35, 16);
            this.lblDìas.TabIndex = 5;
            this.lblDìas.Text = "Dìas";
            // 
            // txtDias
            // 
            this.txtDias.Location = new System.Drawing.Point(535, 73);
            this.txtDias.Name = "txtDias";
            this.txtDias.Size = new System.Drawing.Size(63, 22);
            this.txtDias.TabIndex = 6;
            this.txtDias.TextChanged += new System.EventHandler(this.txtDias_TextChanged);
            this.txtDias.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDias_KeyPress);
            // 
            // lblAdicionales
            // 
            this.lblAdicionales.AutoSize = true;
            this.lblAdicionales.Location = new System.Drawing.Point(33, 144);
            this.lblAdicionales.Name = "lblAdicionales";
            this.lblAdicionales.Size = new System.Drawing.Size(70, 16);
            this.lblAdicionales.TabIndex = 7;
            this.lblAdicionales.Text = "Adicinales";
            // 
            // chkCocina
            // 
            this.chkCocina.AutoSize = true;
            this.chkCocina.Location = new System.Drawing.Point(52, 180);
            this.chkCocina.Name = "chkCocina";
            this.chkCocina.Size = new System.Drawing.Size(71, 20);
            this.chkCocina.TabIndex = 11;
            this.chkCocina.Text = "Cocina";
            this.chkCocina.UseVisualStyleBackColor = true;
            // 
            // chkHeladeras
            // 
            this.chkHeladeras.AutoSize = true;
            this.chkHeladeras.Location = new System.Drawing.Point(52, 220);
            this.chkHeladeras.Name = "chkHeladeras";
            this.chkHeladeras.Size = new System.Drawing.Size(86, 20);
            this.chkHeladeras.TabIndex = 12;
            this.chkHeladeras.Text = "Heladera";
            this.chkHeladeras.UseVisualStyleBackColor = true;
            // 
            // chkTelevisor
            // 
            this.chkTelevisor.AutoSize = true;
            this.chkTelevisor.Location = new System.Drawing.Point(52, 262);
            this.chkTelevisor.Name = "chkTelevisor";
            this.chkTelevisor.Size = new System.Drawing.Size(86, 20);
            this.chkTelevisor.TabIndex = 13;
            this.chkTelevisor.Text = "Televisor";
            this.chkTelevisor.UseVisualStyleBackColor = true;
            // 
            // lblFormaPago
            // 
            this.lblFormaPago.AutoSize = true;
            this.lblFormaPago.Location = new System.Drawing.Point(281, 144);
            this.lblFormaPago.Name = "lblFormaPago";
            this.lblFormaPago.Size = new System.Drawing.Size(101, 16);
            this.lblFormaPago.TabIndex = 14;
            this.lblFormaPago.Text = "Forma de Pago";
            // 
            // rtbTarjeta
            // 
            this.rtbTarjeta.AutoSize = true;
            this.rtbTarjeta.Location = new System.Drawing.Point(284, 180);
            this.rtbTarjeta.Name = "rtbTarjeta";
            this.rtbTarjeta.Size = new System.Drawing.Size(71, 20);
            this.rtbTarjeta.TabIndex = 15;
            this.rtbTarjeta.TabStop = true;
            this.rtbTarjeta.Text = "Tarjeta";
            this.rtbTarjeta.UseVisualStyleBackColor = true;
            this.rtbTarjeta.CheckedChanged += new System.EventHandler(this.rtbTarjeta_CheckedChanged);
            // 
            // rbtEfectivo
            // 
            this.rbtEfectivo.AutoSize = true;
            this.rbtEfectivo.Location = new System.Drawing.Point(284, 220);
            this.rbtEfectivo.Name = "rbtEfectivo";
            this.rbtEfectivo.Size = new System.Drawing.Size(76, 20);
            this.rbtEfectivo.TabIndex = 16;
            this.rbtEfectivo.TabStop = true;
            this.rbtEfectivo.Text = "Efectivo";
            this.rbtEfectivo.UseVisualStyleBackColor = true;
            this.rbtEfectivo.CheckedChanged += new System.EventHandler(this.rbtEfectivo_CheckedChanged);
            // 
            // lblTarjetas
            // 
            this.lblTarjetas.AutoSize = true;
            this.lblTarjetas.Location = new System.Drawing.Point(420, 224);
            this.lblTarjetas.Name = "lblTarjetas";
            this.lblTarjetas.Size = new System.Drawing.Size(57, 16);
            this.lblTarjetas.TabIndex = 17;
            this.lblTarjetas.Text = "Terjetas";
            // 
            // cmbTarjetas
            // 
            this.cmbTarjetas.FormattingEnabled = true;
            this.cmbTarjetas.Location = new System.Drawing.Point(420, 262);
            this.cmbTarjetas.Name = "cmbTarjetas";
            this.cmbTarjetas.Size = new System.Drawing.Size(225, 24);
            this.cmbTarjetas.TabIndex = 18;
            // 
            // lblTitularReserva
            // 
            this.lblTitularReserva.AutoSize = true;
            this.lblTitularReserva.Location = new System.Drawing.Point(59, 323);
            this.lblTitularReserva.Name = "lblTitularReserva";
            this.lblTitularReserva.Size = new System.Drawing.Size(118, 16);
            this.lblTitularReserva.TabIndex = 19;
            this.lblTitularReserva.Text = "Titular de Reserva";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(77, 375);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(56, 16);
            this.lblNombre.TabIndex = 20;
            this.lblNombre.Text = "Nombre";
            // 
            // lblTelèfono
            // 
            this.lblTelèfono.AutoSize = true;
            this.lblTelèfono.Location = new System.Drawing.Point(77, 447);
            this.lblTelèfono.Name = "lblTelèfono";
            this.lblTelèfono.Size = new System.Drawing.Size(61, 16);
            this.lblTelèfono.TabIndex = 21;
            this.lblTelèfono.Text = "Telèfono";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(172, 375);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(188, 22);
            this.txtNombre.TabIndex = 22;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Location = new System.Drawing.Point(506, 447);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(102, 37);
            this.btnAceptar.TabIndex = 24;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // mskTelefono
            // 
            this.mskTelefono.Location = new System.Drawing.Point(189, 447);
            this.mskTelefono.Mask = "(999)000-0000";
            this.mskTelefono.Name = "mskTelefono";
            this.mskTelefono.Size = new System.Drawing.Size(100, 22);
            this.mskTelefono.TabIndex = 25;
            this.mskTelefono.MaskChanged += new System.EventHandler(this.mskTelefono_MaskChanged);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(686, 508);
            this.Controls.Add(this.mskTelefono);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblTelèfono);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblTitularReserva);
            this.Controls.Add(this.cmbTarjetas);
            this.Controls.Add(this.lblTarjetas);
            this.Controls.Add(this.rbtEfectivo);
            this.Controls.Add(this.rtbTarjeta);
            this.Controls.Add(this.lblFormaPago);
            this.Controls.Add(this.chkTelevisor);
            this.Controls.Add(this.chkHeladeras);
            this.Controls.Add(this.chkCocina);
            this.Controls.Add(this.lblAdicionales);
            this.Controls.Add(this.txtDias);
            this.Controls.Add(this.lblDìas);
            this.Controls.Add(this.cmbPersonas);
            this.Controls.Add(this.lblPersonas);
            this.Controls.Add(this.cmbTipo);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.lblTipoCabaña);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmPrincipal";
            this.Text = "Reserva de Cabañas";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTipoCabaña;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.ComboBox cmbPersonas;
        private System.Windows.Forms.Label lblDìas;
        private System.Windows.Forms.TextBox txtDias;
        private System.Windows.Forms.Label lblAdicionales;
        private System.Windows.Forms.CheckBox chkCocina;
        private System.Windows.Forms.CheckBox chkHeladeras;
        private System.Windows.Forms.CheckBox chkTelevisor;
        private System.Windows.Forms.Label lblFormaPago;
        private System.Windows.Forms.RadioButton rtbTarjeta;
        private System.Windows.Forms.RadioButton rbtEfectivo;
        private System.Windows.Forms.Label lblTarjetas;
        private System.Windows.Forms.ComboBox cmbTarjetas;
        private System.Windows.Forms.Label lblTitularReserva;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblTelèfono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.MaskedTextBox mskTelefono;
    }
}

