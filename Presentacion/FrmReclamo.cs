using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Parcial1w1.Datos;
using Parcial1w1.Negocio;

//1w3 - Busceni - Valentina

namespace Parcial1w1.Presentacion
{
    public partial class FrmReclamo : Form
    {
        AccesoDatos oBD;
        List<Reclamo> listReclamos;

        public FrmReclamo()
        {
            oBD = new AccesoDatos();
            InitializeComponent();
            listReclamos = new List<Reclamo>();

        }



        public void CargarGrilla()
        {
            DataTable tabla = oBD.TraerReclamo(TxtUsuario.Text);
            DgvReclamos.Rows.Clear();
            foreach (DataRow fila in tabla.Rows)
            {
                DgvReclamos.Rows.Add(fila[0], fila[1], fila[2]);
            }


            tabla = oBD.ConsultarTabla("Reclamos");
            listReclamos.Clear();
            foreach (DataRow fila in tabla.Rows)
            {
                listReclamos.Add(new Reclamo()
                {
                    Numero = Convert.ToInt32(fila[0]),
                    Usuario = fila[1].ToString(),
                    Servicio = Convert.ToInt32(fila[2]),
                    Motivo = Convert.ToInt32(fila[3]),
                    Fecha = Convert.ToDateTime(fila[4])
                });
            }
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Salir de la app?", "Seguro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void FrmReclamo_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmDetalle detalle = new FrmDetalle();
            detalle.ShowDialog(this);

        }
    }
}
