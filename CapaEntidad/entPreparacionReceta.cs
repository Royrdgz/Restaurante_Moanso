using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPreparacionReceta
    {
        public int idPreparacionReceta { get; set; }

        // Receta del producto de la carta.
        public int idReceta { get; set; }

        // Preparación utilizada, por ejemplo arroz cocido.
        public int idPreparacion { get; set; }

        // Cantidad necesaria para el rendimiento completo de la receta.
        public decimal cantidadNecesaria { get; set; }
    }
}
