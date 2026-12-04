using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPedido
    {
        public int idPedido { get; set; }
        public int idAsignacionMesa { get; set; }
        public int idMozo { get; set; }
        public DateTime fechaHoraRegistro { get; set; }
        public entEstadoPedido estadoPedido { get; set; }

        public List<entDetallePedido> detalle { get; set; }

        public entPedido()
        {
            detalle = new List<entDetallePedido>();
        }
    }

    public enum entEstadoPedido
    {
        Borrador = 1,
        EnviadoACocina = 2,
        EnPreparacion = 3,
        Preparado = 4,
        Entregado = 5,
        Cancelado = 6
    }
}
