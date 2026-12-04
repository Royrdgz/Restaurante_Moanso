using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datAsignacionPreparacion
    {
        private static readonly datAsignacionPreparacion _instancia =
            new datAsignacionPreparacion();

        private readonly List<entAsignacionPreparacion> asignaciones =
            new List<entAsignacionPreparacion>();

        private int correlativo = 0;

        public static datAsignacionPreparacion Instancia
        {
            get { return _instancia; }
        }

        private datAsignacionPreparacion()
        {
        }

        public entAsignacionPreparacion Registrar(
            entAsignacionPreparacion asignacion)
        {
            correlativo++;
            asignacion.idAsignacionPreparacion = correlativo;

            asignaciones.Add(asignacion);
            return asignacion;
        }

        public List<entAsignacionPreparacion> Listar()
        {
            return asignaciones.ToList();
        }

        public entAsignacionPreparacion ObtenerPorDetalle(int idDetallePedido)
        {
            return asignaciones.FirstOrDefault(
                x => x.idDetallePedido == idDetallePedido);
        }
    }
}
