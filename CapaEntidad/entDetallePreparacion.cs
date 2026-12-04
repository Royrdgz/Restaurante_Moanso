using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetalleRecetaPreparacion
    {
        public int idDetalleRecetaPreparacion { get; set; }
        public int idRecetaPreparacion { get; set; }
        public int idInsumo { get; set; }

        // Cantidad necesaria para el rendimiento completo de la receta.
        public decimal cantidadNecesaria { get; set; }
    }
}
