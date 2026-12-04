using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entReceta
    {
        public int idReceta { get; set; }
        public int idProductoCarta { get; set; }

        // Cantidad de producto que se obtiene con esta receta.
        public decimal rendimiento { get; set; }

        public bool activa { get; set; }

        public List<entDetalleReceta> detalles { get; set; }

        public entReceta()
        {
            detalles = new List<entDetalleReceta>();
        }
    }
}
