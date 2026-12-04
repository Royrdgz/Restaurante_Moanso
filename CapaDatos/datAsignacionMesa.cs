using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datAsignacionMesa
    {
        private static readonly datAsignacionMesa _instancia = new datAsignacionMesa();
        private readonly List<entAsignacionMesa> listaAsignaciones =
            new List<entAsignacionMesa>();

        private int correlativo = 0;

        public static datAsignacionMesa Instancia
        {
            get { return _instancia; }
        }

        public entAsignacionMesa Registrar(entAsignacionMesa asignacion)
        {
            correlativo++;
            asignacion.idAsignacionMesa = correlativo;

            listaAsignaciones.Add(asignacion);
            return asignacion;
        }

        public entAsignacionMesa ObtenerPorId(int idAsignacionMesa)
        {
            return listaAsignaciones
                .FirstOrDefault(x => x.idAsignacionMesa == idAsignacionMesa);
        }

        public List<entAsignacionMesa> ListarActivas()
        {
            return listaAsignaciones
                .Where(x => x.activa)
                .ToList();
        }

        public bool Actualizar(entAsignacionMesa asignacion)
        {
            entAsignacionMesa actual = ObtenerPorId(asignacion.idAsignacionMesa);

            if (actual == null)
                return false;

            actual.idTicketEspera = asignacion.idTicketEspera;
            actual.idsMesas = asignacion.idsMesas;
            actual.fechaHoraAsignacion = asignacion.fechaHoraAsignacion;
            actual.activa = asignacion.activa;

            return true;
        }
    }
}
