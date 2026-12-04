using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entProduccion
    {
        public int idProduccion { get; set; }
        public int idPreparacion { get; set; }

        public decimal cantidadProducida { get; set; }
        public DateTime fechaHoraRegistro { get; set; }

        // Temporal hasta que registremos empleados.
        public int idEmpleadoRegistro { get; set; }

        public string observacion { get; set; }
        public int idRecetaPreparacion { get; set; }
    }
}
