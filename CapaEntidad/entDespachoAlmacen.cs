using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDespachoAlmacen
    {
        public int idDespachoAlmacen { get; set; }
        public int idSolicitudInsumos { get; set; }

        // Empleado de almacén que registra el despacho.
        public int idEmpleadoDespacho { get; set; }

        public DateTime fechaHoraRegistro { get; set; }
        public string observacion { get; set; }

        public List<entDetalleDespachoAlmacen> detalles { get; set; }

        public entDespachoAlmacen()
        {
            detalles = new List<entDetalleDespachoAlmacen>();
        }
    }
}
