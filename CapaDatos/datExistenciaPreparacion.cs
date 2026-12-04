using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datExistenciaPreparacion
    {
        private static readonly datExistenciaPreparacion _instancia =
            new datExistenciaPreparacion();

        private readonly List<entExistenciaPreparacion> existencias =
            new List<entExistenciaPreparacion>();

        public static datExistenciaPreparacion Instancia
        {
            get { return _instancia; }
        }

        private datExistenciaPreparacion()
        {
        }

        public entExistenciaPreparacion ObtenerPorPreparacion(
            int idPreparacion)
        {
            return existencias.FirstOrDefault(
                x => x.idPreparacion == idPreparacion);
        }

        public List<entExistenciaPreparacion> Listar()
        {
            return existencias.ToList();
        }

        public void AgregarCantidad(int idPreparacion, decimal cantidad)
        {
            entExistenciaPreparacion existencia =
                ObtenerPorPreparacion(idPreparacion);

            if (existencia == null)
            {
                existencia = new entExistenciaPreparacion
                {
                    idPreparacion = idPreparacion,
                    cantidadDisponible = 0
                };

                existencias.Add(existencia);
            }

            existencia.cantidadDisponible += cantidad;
        }
    }
}
