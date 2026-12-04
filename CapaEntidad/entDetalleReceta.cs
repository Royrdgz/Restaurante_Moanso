using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetalleReceta
    {
        public int idDetalleReceta { get; set; }
        public int idReceta { get; set; }
        public int idInsumo { get; set; }

        // Cantidad necesaria para el rendimiento de la receta.
        public decimal cantidadNecesaria { get; set; }
    }
}
