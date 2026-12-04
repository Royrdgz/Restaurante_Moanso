using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPago
    {
        public int idPago { get; set; }
        public int idAsignacionMesa { get; set; }

        public decimal montoTotal { get; set; }
        public entMedioPago medioPago { get; set; }
        public DateTime fechaHoraPago { get; set; }
    }

    public enum entMedioPago
    {
        Efectivo = 1,
        Tarjeta = 2,
        Transferencia = 3
    }
}
