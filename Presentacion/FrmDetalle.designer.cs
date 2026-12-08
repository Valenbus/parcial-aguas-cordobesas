namespace Parcial1w1.Presentacion
{
    partial class FrmDetalle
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
            this.GrbDetalles = new System.Windows.Forms.GroupBox();
            this.DtpFecha = new System.Windows.Forms.DateTimePicker();
            this.RbtCortado = new System.Windows.Forms.RadioButton();
            this.RbtIntimado = new System.Windows.Forms.RadioButton();
            this.CboServicio = new System.Windows.Forms.ComboBox();
            this.TxtUsuario = new System.Windows.Forms.TextBox();
            this.TxtNumero = new System.Windows.Forms.TextBox();
            this.LblFecha = new System.Windows.Forms.Label();
            this.LblMotivo = new System.Windows.Forms.Label();
            this.LblServicio = new System.Windows.Forms.Label();
            this.LblUsuario = new System.Windows.Forms.Label();
            this.LblNumero = new System.Windows.Forms.Label();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.BtnAceptar = new System.Windows.Forms.Button();
            this.GrbDetalles.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrbDetalles
            // 
            this.GrbDetalles.Controls.Add(this.DtpFecha);
            this.GrbDetalles.Controls.Add(this.RbtCortado);
            this.GrbDetalles.Controls.Add(this.RbtIntimado);
            this.GrbDetalles.Controls.Add(this.CboServicio);
            this.GrbDetalles.Controls.Add(this.TxtUsuario);
            this.GrbDetalles.Controls.Add(this.TxtNumero);
            this.GrbDetalles.Controls.Add(this.LblFecha);
            this.GrbDetalles.Controls.Add(this.LblMotivo);
            this.GrbDetalles.Controls.Add(this.LblServicio);
            this.GrbDetalles.Controls.Add(this.LblUsuario);
            this.GrbDetalles.Controls.Add(this.LblNumero);
            this.GrbDetalles.Location = new System.Drawing.Point(27, 25);
            this.GrbDetalles.Name = "GrbDetalles";
            this.GrbDetalles.Size = new System.Drawing.Size(360, 274);
            this.GrbDetalles.TabIndex = 0;
            this.GrbDetalles.TabStop = false;
            this.GrbDetalles.Text = "Detalles";
            // 
            // DtpFecha
            // 
            this.DtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFecha.Location = new System.Drawing.Point(134, 218);
            this.DtpFecha.Name = "DtpFecha";
            this.DtpFecha.Size = new System.Drawing.Size(100, 20);
            this.DtpFecha.TabIndex = 10;
            // 
            // RbtCortado
            // 
            this.RbtCortado.AutoSize = true;
            this.RbtCortado.Location = new System.Drawing.Point(136, 174);
            this.RbtCortado.Name = "RbtCortado";
            this.RbtCortado.Size = new System.Drawing.Size(77, 17);
            this.RbtCortado.TabIndex = 8;
            this.RbtCortado.TabStop = true;
            this.RbtCortado.Text = "2 - Cortado";
            this.RbtCortado.UseVisualStyleBackColor = true;
            // 
            // RbtIntimado
            // 
            this.RbtIntimado.AutoSize = true;
            this.RbtIntimado.Location = new System.Drawing.Point(136, 142);
            this.RbtIntimado.Name = "RbtIntimado";
            this.RbtIntimado.Size = new System.Drawing.Size(80, 17);
            this.RbtIntimado.TabIndex = 7;
            this.RbtIntimado.TabStop = true;
            this.RbtIntimado.Text = "1 - Intimado";
            this.RbtIntimado.UseVisualStyleBackColor = true;
            // 
            // CboServicio
            // 
            this.CboServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboServicio.FormattingEnabled = true;
            this.CboServicio.Location = new System.Drawing.Point(134, 103);
            this.CboServicio.Name = "CboServicio";
            this.CboServicio.Size = new System.Drawing.Size(185, 21);
            this.CboServicio.TabIndex = 5;
            // 
            // TxtUsuario
            // 
            this.TxtUsuario.Location = new System.Drawing.Point(134, 66);
            this.TxtUsuario.MaxLength = 50;
            this.TxtUsuario.Name = "TxtUsuario";
            this.TxtUsuario.Size = new System.Drawing.Size(185, 20);
            this.TxtUsuario.TabIndex = 3;
            // 
            // TxtNumero
            // 
            this.TxtNumero.Location = new System.Drawing.Point(134, 30);
            this.TxtNumero.Name = "TxtNumero";
            this.TxtNumero.Size = new System.Drawing.Size(100, 20);
            this.TxtNumero.TabIndex = 1;
            // 
            // LblFecha
            // 
            this.LblFecha.AutoSize = true;
            this.LblFecha.Location = new System.Drawing.Point(71, 222);
            this.LblFecha.Name = "LblFecha";
            this.LblFecha.Size = new System.Drawing.Size(37, 13);
            this.LblFecha.TabIndex = 9;
            this.LblFecha.Text = "Fecha";
            // 
            // LblMotivo
            // 
            this.LblMotivo.AutoSize = true;
            this.LblMotivo.Location = new System.Drawing.Point(70, 157);
            this.LblMotivo.Name = "LblMotivo";
            this.LblMotivo.Size = new System.Drawing.Size(39, 13);
            this.LblMotivo.TabIndex = 6;
            this.LblMotivo.Text = "Motivo";
            // 
            // LblServicio
            // 
            this.LblServicio.AutoSize = true;
            this.LblServicio.Location = new System.Drawing.Point(63, 107);
            this.LblServicio.Name = "LblServicio";
            this.LblServicio.Size = new System.Drawing.Size(45, 13);
            this.LblServicio.TabIndex = 4;
            this.LblServicio.Text = "Servicio";
            // 
            // LblUsuario
            // 
            this.LblUsuario.AutoSize = true;
            this.LblUsuario.Location = new System.Drawing.Point(65, 68);
            this.LblUsuario.Name = "LblUsuario";
            this.LblUsuario.Size = new System.Drawing.Size(43, 13);
            this.LblUsuario.TabIndex = 2;
            this.LblUsuario.Text = "Usuario";
            // 
            // LblNumero
            // 
            this.LblNumero.AutoSize = true;
            this.LblNumero.Location = new System.Drawing.Point(64, 33);
            this.LblNumero.Name = "LblNumero";
            this.LblNumero.Size = new System.Drawing.Size(44, 13);
            this.LblNumero.TabIndex = 0;
            this.LblNumero.Text = "Número";
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.Location = new System.Drawing.Point(222, 324);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(130, 32);
            this.BtnCancelar.TabIndex = 2;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = true;
            this.BtnCancelar.Click += new System.EventHandler(this.BtnCancelar_Click);
            // 
            // BtnAceptar
            // 
            this.BtnAceptar.Location = new System.Drawing.Point(59, 324);
            this.BtnAceptar.Name = "BtnAceptar";
            this.BtnAceptar.Size = new System.Drawing.Size(130, 32);
            this.BtnAceptar.TabIndex = 1;
            this.BtnAceptar.Text = "Aceptar";
            this.BtnAceptar.UseVisualStyleBackColor = true;
            this.BtnAceptar.Click += new System.EventHandler(this.BtnAceptar_Click);
            // 
            // FrmDetalle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(428, 387);
            this.Controls.Add(this.GrbDetalles);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.BtnAceptar);
            this.MaximumSize = new System.Drawing.Size(444, 426);
            this.MinimumSize = new System.Drawing.Size(444, 426);
            this.Name = "FrmDetalle";
            this.Text = "Nuevo Reclamo";
            this.Load += new System.EventHandler(this.FrmDetalle_Load);
            this.GrbDetalles.ResumeLayout(false);
            this.GrbDetalles.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GrbDetalles;
        private System.Windows.Forms.DateTimePicker DtpFecha;
        private System.Windows.Forms.RadioButton RbtCortado;
        private System.Windows.Forms.RadioButton RbtIntimado;
        private System.Windows.Forms.ComboBox CboServicio;
        private System.Windows.Forms.TextBox TxtUsuario;
        private System.Windows.Forms.TextBox TxtNumero;
        private System.Windows.Forms.Label LblFecha;
        private System.Windows.Forms.Label LblMotivo;
        private System.Windows.Forms.Label LblServicio;
        private System.Windows.Forms.Label LblUsuario;
        private System.Windows.Forms.Label LblNumero;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button BtnAceptar;
    }
}