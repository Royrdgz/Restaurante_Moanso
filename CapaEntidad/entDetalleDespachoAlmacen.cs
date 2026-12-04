using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetalleDespachoAlmacen
    {
        public int idDetalleDespachoAlmacen { get; set; }
        public int idDespachoAlmacen { get; set; }

        // Identifica la línea de la solicitud que se está atendiendo.
        public int idDetalleSolicitudInsumos { get; set; }

        public decimal cantidadDespachada { get; set; }
    }
}
