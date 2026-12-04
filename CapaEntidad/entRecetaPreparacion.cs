using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entRecetaPreparacion
    {
        public int idRecetaPreparacion { get; set; }
        public int idPreparacion { get; set; }

        // Cantidad que se obtiene con los insumos indicados.
        public decimal rendimiento { get; set; }

        public bool activa { get; set; }

        public List<entDetalleRecetaPreparacion> detalles { get; set; }

        public entRecetaPreparacion()
        {
            detalles = new List<entDetalleRecetaPreparacion>();
        }
    }
}
