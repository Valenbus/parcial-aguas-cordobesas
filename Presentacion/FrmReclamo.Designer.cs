namespace Parcial1w1.Presentacion
{
    partial class FrmReclamo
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
            this.GrpFiltros = new System.Windows.Forms.GroupBox();
            this.LblUsuario = new System.Windows.Forms.Label();
            this.TxtUsuario = new System.Windows.Forms.TextBox();
            this.DgvReclamos = new System.Windows.Forms.DataGridView();
            this.BtnConsultar = new System.Windows.Forms.Button();
            this.BtnSalir = new System.Windows.Forms.Button();
            this.BtnNuevo = new System.Windows.Forms.Button();
            this.Numero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Usuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Servicio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GrpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvReclamos)).BeginInit();
            this.SuspendLayout();
            // 
            // GrpFiltros
            // 
            this.GrpFiltros.Controls.Add(this.LblUsuario);
            this.GrpFiltros.Controls.Add(this.TxtUsuario);
            this.GrpFiltros.Controls.Add(this.DgvReclamos);
            this.GrpFiltros.Controls.Add(this.BtnConsultar);
            this.GrpFiltros.Location = new System.Drawing.Point(21, 21);
            this.GrpFiltros.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.GrpFiltros.Name = "GrpFiltros";
            this.GrpFiltros.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.GrpFiltros.Size = new System.Drawing.Size(831, 432);
            this.GrpFiltros.TabIndex = 0;
            this.GrpFiltros.TabStop = false;
            this.GrpFiltros.Text = "Filtros";
            // 
            // LblUsuario
            // 
            this.LblUsuario.AutoSize = true;
            this.LblUsuario.Location = new System.Drawing.Point(26, 46);
            this.LblUsuario.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblUsuario.Name = "LblUsuario";
            this.LblUsuario.Size = new System.Drawing.Size(64, 20);
            this.LblUsuario.TabIndex = 0;
            this.LblUsuario.Text = "Usuario";
            // 
            // TxtUsuario
            // 
            this.TxtUsuario.Location = new System.Drawing.Point(110, 43);
            this.TxtUsuario.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TxtUsuario.Name = "TxtUsuario";
            this.TxtUsuario.Size = new System.Drawing.Size(376, 26);
            this.TxtUsuario.TabIndex = 1;
            // 
            // DgvReclamos
            // 
            this.DgvReclamos.AllowUserToAddRows = false;
            this.DgvReclamos.AllowUserToDeleteRows = false;
            this.DgvReclamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvReclamos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Numero,
            this.Usuario,
            this.Servicio});
            this.DgvReclamos.Location = new System.Drawing.Point(29, 99);
            this.DgvReclamos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.DgvReclamos.Name = "DgvReclamos";
            this.DgvReclamos.ReadOnly = true;
            this.DgvReclamos.RowHeadersWidth = 51;
            this.DgvReclamos.RowTemplate.Height = 24;
            this.DgvReclamos.Size = new System.Drawing.Size(780, 309);
            this.DgvReclamos.TabIndex = 3;
            // 
            // BtnConsultar
            // 
            this.BtnConsultar.Location = new System.Drawing.Point(696, 36);
            this.BtnConsultar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnConsultar.Name = "BtnConsultar";
            this.BtnConsultar.Size = new System.Drawing.Size(112, 35);
            this.BtnConsultar.TabIndex = 2;
            this.BtnConsultar.Text = "Consultar";
            this.BtnConsultar.UseVisualStyleBackColor = true;
            this.BtnConsultar.Click += new System.EventHandler(this.BtnConsultar_Click);
            // 
            // BtnSalir
            // 
            this.BtnSalir.Location = new System.Drawing.Point(718, 480);
            this.BtnSalir.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Size = new System.Drawing.Size(112, 35);
            this.BtnSalir.TabIndex = 2;
            this.BtnSalir.Text = "Salir";
            this.BtnSalir.UseVisualStyleBackColor = true;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // BtnNuevo
            // 
            this.BtnNuevo.Location = new System.Drawing.Point(51, 480);
            this.BtnNuevo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnNuevo.Name = "BtnNuevo";
            this.BtnNuevo.Size = new System.Drawing.Size(112, 35);
            this.BtnNuevo.TabIndex = 1;
            this.BtnNuevo.Text = "Nuevo";
            this.BtnNuevo.UseVisualStyleBackColor = true;
            this.BtnNuevo.Click += new System.EventHandler(this.BtnNuevo_Click);
            // 
            // Numero
            // 
            this.Numero.HeaderText = "Numero";
            this.Numero.MinimumWidth = 8;
            this.Numero.Name = "Numero";
            this.Numero.ReadOnly = true;
            this.Numero.Width = 150;
            // 
            // Usuario
            // 
            this.Usuario.HeaderText = "Usuario";
            this.Usuario.MinimumWidth = 8;
            this.Usuario.Name = "Usuario";
            this.Usuario.ReadOnly = true;
            this.Usuario.Width = 150;
            // 
            // Servicio
            // 
            this.Servicio.HeaderText = "Servicio";
            this.Servicio.MinimumWidth = 8;
            this.Servicio.Name = "Servicio";
            this.Servicio.ReadOnly = true;
            this.Servicio.Width = 150;
            // 
            // FrmReclamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(876, 536);
            this.Controls.Add(this.GrpFiltros);
            this.Controls.Add(this.BtnSalir);
            this.Controls.Add(this.BtnNuevo);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximumSize = new System.Drawing.Size(898, 592);
            this.MinimumSize = new System.Drawing.Size(898, 592);
            this.Name = "FrmReclamo";
            this.Text = "Reclamos Aguas Cordobesas";
            this.Load += new System.EventHandler(this.FrmReclamo_Load);
            this.GrpFiltros.ResumeLayout(false);
            this.GrpFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvReclamos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GrpFiltros;
        private System.Windows.Forms.Label LblUsuario;
        private System.Windows.Forms.TextBox TxtUsuario;
        private System.Windows.Forms.DataGridView DgvReclamos;
        private System.Windows.Forms.Button BtnConsultar;
        private System.Windows.Forms.Button BtnSalir;
        private System.Windows.Forms.Button BtnNuevo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Numero;
        private System.Windows.Forms.DataGridViewTextBoxColumn Usuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Servicio;
    }
}