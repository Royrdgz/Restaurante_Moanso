using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entAsignacionPreparacion
    {
        public int idAsignacionPreparacion { get; set; }
        public int idDetallePedido { get; set; }
        public int idAreaCocina { get; set; }
        public DateTime fechaHoraAsignacion { get; set; }
        public entEstadoAsignacionPreparacion estado { get; set; }
    }

    public enum entEstadoAsignacionPreparacion
    {
        Asignado = 1,
        EnAlistamiento = 2,
        Listo = 3
    }
}
