using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entMesa
    {
        public int idMesa { get; set; }
        public string codigoMesa { get; set; }
        public int capacidad { get; set; }
        public bool estMesa { get; set; }
        public entEstadoMesa estadoMesa { get; set; }
    }

    public enum entEstadoMesa
    {
        Disponible = 1,
        Ocupada = 2,
        Inactiva = 3
    }
}
