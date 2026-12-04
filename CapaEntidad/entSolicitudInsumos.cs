using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entSolicitudInsumos
    {
        public int idSolicitudInsumos { get; set; }

        // Es opcional: puede ser una solicitud general para cocina.
        public int? idPedido { get; set; }

        public int idSolicitante { get; set; }
        public int idEmpleadoRegistro { get; set; }

        public DateTime fechaHoraRegistro { get; set; }
        public string observacion { get; set; }
        public entEstadoSolicitudInsumos estado { get; set; }

        public List<entDetalleSolicitudInsumos> detalles { get; set; }

        public entSolicitudInsumos()
        {
            detalles = new List<entDetalleSolicitudInsumos>();
        }
    }

    public enum entEstadoSolicitudInsumos
    {
        Registrada = 1,
        DespachadaCompleta = 2,
        DespachadaParcial = 3,
        SinStock = 4,
        Cancelada = 5
    }
}
