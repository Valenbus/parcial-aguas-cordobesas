using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Parcial1w1.Datos;
using Parcial1w1.Negocio;

//1w3 - Busceni - Valentina

namespace Parcial1w1.Presentacion
{
    public partial class FrmDetalle : Form
    {
        AccesoDatos oBD;
        public FrmDetalle()
        {
            oBD = new AccesoDatos();
            InitializeComponent();
            CargarCombo();
        }


        public bool Validar()
        {
            if (string.IsNullOrWhiteSpace(TxtUsuario.Text))
            {
                MessageBox.Show("Campo Usuario Vacio.");
                TxtUsuario.Focus();
                return false;
            }
            if (CboServicio.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un servicio.");
                CboServicio.Focus();
                return false;
            }
            if (RbtCortado.Checked == false && RbtIntimado.Checked == false)
            {
                MessageBox.Show("Debe seleccionar un motivo.");
                return false;
            }

            if (DtpFecha.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha no puede ser posterior a hoy.");
                DtpFecha.Focus();
                return false;
            }
            if (CboServicio.Text == "Social" && RbtCortado.Checked == true)
            {
                MessageBox.Show("Los usuarios Social no pueden tener servicio Cortado.");
                return false;
            }
            return true;
        }

        public void CargarCombo()
        {
            CboServicio.DataSource = oBD.ConsultarTabla("Servicios");
            CboServicio.ValueMember = "idservicio";
            CboServicio.DisplayMember = "NombreServicio";
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancelar operacion", "Cancelar?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            {
                Reclamo reclamo = new Reclamo();
                if (Validar() == true)
                {
                    reclamo.Usuario = TxtUsuario.Text.Trim();

                    reclamo.Servicio = (int)CboServicio.SelectedValue;
                    if (RbtCortado.Checked)
                    {
                        reclamo.Motivo = 2;
                    }
                    else { reclamo.Motivo = 1; }
                    reclamo.Fecha = DtpFecha.Value.Date;

                    if (oBD.NuevoDetalle(reclamo)  < 0)
                    {
                        MessageBox.Show("No se ingresaron datos");
                    }
                    else
                    {
                        MessageBox.Show("Datos ingresados con Exito!");

                        ((FrmReclamo)this.Owner).CargarGrilla();
                        this.Close();
                    }
                }

            }
        }

        private void FrmDetalle_Load(object sender, EventArgs e)
        {
          TxtNumero.Enabled = false;
        }
    }
}
