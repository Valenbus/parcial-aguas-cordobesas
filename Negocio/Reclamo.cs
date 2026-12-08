using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1w1.Negocio
{
    public class Reclamo
    {
        public int Numero { get; set; }
        public string Usuario { get; set; }
        public int Servicio { get; set; }
        public int Motivo { get; set; }
        public DateTime Fecha { get; set; }
    }
}
