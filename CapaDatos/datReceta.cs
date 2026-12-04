using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datReceta
    {
        private static readonly datReceta _instancia = new datReceta();

        private readonly List<entReceta> recetas = new List<entReceta>();

        private int correlativoReceta = 0;
        private int correlativoDetalle = 0;

        public static datReceta Instancia
        {
            get { return _instancia; }
        }

        private datReceta()
        {
        }

        public entReceta Registrar(entReceta receta)
        {
            correlativoReceta++;
            receta.idReceta = correlativoReceta;

            foreach (entDetalleReceta detalle in receta.detalles)
            {
                correlativoDetalle++;
                detalle.idDetalleReceta = correlativoDetalle;
                detalle.idReceta = receta.idReceta;
            }

            recetas.Add(receta);
            return receta;
        }

        public List<entReceta> Listar()
        {
            return recetas.ToList();
        }

        public entReceta ObtenerPorProducto(int idProductoCarta)
        {
            return recetas.FirstOrDefault(
                x => x.idProductoCarta == idProductoCarta && x.activa);
        }
    }
}
