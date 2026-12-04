using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entInsumo
    {
        public int idInsumo { get; set; }
        public string nombre { get; set; }

        // Ejemplos: kg, g, litro, ml, unidad.
        public string unidadMedida { get; set; }

        public bool activo { get; set; }
    }
}
