using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datSolicitudInsumos
    {
        private static readonly datSolicitudInsumos _instancia =
            new datSolicitudInsumos();

        private readonly List<entSolicitudInsumos> solicitudes =
            new List<entSolicitudInsumos>();

        private int correlativoSolicitud = 0;
        private int correlativoDetalle = 0;

        public static datSolicitudInsumos Instancia
        {
            get { return _instancia; }
        }

        private datSolicitudInsumos()
        {
        }

        public entSolicitudInsumos Registrar(
            entSolicitudInsumos solicitud)
        {
            correlativoSolicitud++;
            solicitud.idSolicitudInsumos = correlativoSolicitud;

            foreach (entDetalleSolicitudInsumos detalle in solicitud.detalles)
            {
                correlativoDetalle++;
                detalle.idDetalleSolicitudInsumos = correlativoDetalle;
                detalle.idSolicitudInsumos = solicitud.idSolicitudInsumos;
            }

            solicitudes.Add(solicitud);
            return solicitud;
        }

        public List<entSolicitudInsumos> Listar()
        {
            return solicitudes
                .OrderBy(x => x.fechaHoraRegistro)
                .ToList();
        }

        public entSolicitudInsumos ObtenerPorId(int idSolicitud)
        {
            return solicitudes.FirstOrDefault(
                x => x.idSolicitudInsumos == idSolicitud);
        }
    }
}
