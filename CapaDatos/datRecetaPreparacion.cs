using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datRecetaPreparacion
    {
        private static readonly datRecetaPreparacion _instancia =
            new datRecetaPreparacion();

        private readonly List<entRecetaPreparacion> recetas =
            new List<entRecetaPreparacion>();

        private int correlativoReceta = 0;
        private int correlativoDetalle = 0;

        public static datRecetaPreparacion Instancia
        {
            get { return _instancia; }
        }

        private datRecetaPreparacion()
        {
        }

        public entRecetaPreparacion Registrar(entRecetaPreparacion receta)
        {
            correlativoReceta++;
            receta.idRecetaPreparacion = correlativoReceta;

            foreach (entDetalleRecetaPreparacion detalle in receta.detalles)
            {
                correlativoDetalle++;
                detalle.idDetalleRecetaPreparacion = correlativoDetalle;
                detalle.idRecetaPreparacion = receta.idRecetaPreparacion;
            }

            recetas.Add(receta);
            return receta;
        }

        public List<entRecetaPreparacion> Listar()
        {
            return recetas.ToList();
        }

        public entRecetaPreparacion ObtenerPorPreparacion(int idPreparacion)
        {
            return recetas.FirstOrDefault(
                x => x.idPreparacion == idPreparacion && x.activa);
        }
    }
}