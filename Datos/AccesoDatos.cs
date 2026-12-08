using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Parcial1w1.Negocio;

namespace Parcial1w1.Datos
{
    public class AccesoDatos
    {

        private string CadenaConexion = Properties.Resources.cadenaConexion;
        private SqlConnection conexion;
        private SqlCommand comando;
        private SqlDataReader lector;
        public AccesoDatos()
        {
            conexion = new SqlConnection(CadenaConexion);
        }
        private void Conectar()
        {
            conexion.Open();
            comando = new SqlCommand();
            comando.Connection = conexion;
            comando.CommandType = CommandType.Text;
        }
        public void Desconectar()
        {
            conexion.Close();
        }
        public DataTable ConsultarTabla(string nombreTabla)
        {
            DataTable tabla = new DataTable();
            this.Conectar();
            comando.CommandText = "SELECT * FROM " + nombreTabla;
            tabla.Load(comando.ExecuteReader());
            this.Desconectar();
            return tabla;
        }


        public DataTable ConsultarBD(string consultaSQL)
        {
            DataTable tabla = new DataTable();
            this.Conectar();
            comando.CommandText = consultaSQL;
            tabla.Load(comando.ExecuteReader());
            this.Desconectar();
            return tabla;
        }
        public int ActualizarBD(string consultaSQL)
        {
            int filasAfectadas = 0;
            this.Conectar();
            comando.CommandText = consultaSQL;
            filasAfectadas = comando.ExecuteNonQuery();
            this.Desconectar();
            return filasAfectadas;
        }
        public int ActualizarBD(string consultaSQL, List<Parametro> lista)
        {
            int filasAfectadas = 0;
            this.Conectar();
            comando.CommandText = consultaSQL;
            foreach (Parametro p in lista)
            {
                comando.Parameters.AddWithValue(p.Nombre, p.Valor);
            }
            filasAfectadas = comando.ExecuteNonQuery();
            this.Desconectar();
            return filasAfectadas;
        }
        public DataTable TraerReclamo(string filtro)
        {
            SqlConnection conexion = new SqlConnection(CadenaConexion);
            try
            {

                conexion.Open();

                string consultaSQL = @" select r.IdReclamo, r.Usuario, s.NombreServicio
                                      from reclamos r, servicios s
                                      where 1 = 1
                                      AND r.Servicio = s.IdServicio";

                if (!string.IsNullOrEmpty(filtro))
                {
                    consultaSQL += " AND Usuario like '%" + filtro + "%' ";
                }
                SqlCommand cmd = new SqlCommand(consultaSQL, conexion);
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                conexion.Close();
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la bd" + ex.Message);
                throw;
            }
        }

        public int NuevoDetalle(Reclamo reclamo)
        {
            int filasAfectadas = 0;
            SqlConnection con = new SqlConnection(CadenaConexion);

            try
            {
                con.Open();
                string consultaSQL = @" INSERT INTO RECLAMOS ( Usuario, Servicio, Motivo, Fecha)
                                     values ( @Usuario, @Servicio, @Motivo, @Fecha)";

                SqlCommand cmd = new SqlCommand(consultaSQL, con);
                cmd.Parameters.AddWithValue("@Usuario", reclamo.Usuario);
                cmd.Parameters.AddWithValue("@Servicio", reclamo.Servicio);
                cmd.Parameters.AddWithValue("@Motivo", reclamo.Motivo);
                cmd.Parameters.AddWithValue("@Fecha", reclamo.Fecha.Date);

                filasAfectadas = cmd.ExecuteNonQuery();
                con.Close();
                return filasAfectadas;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de la BD" + ex.Message);
                throw;
            }
        }

    }  
}
