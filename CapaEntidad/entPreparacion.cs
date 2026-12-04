using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPreparacion
    {
        public int idPreparacion { get; set; }
        public string nombre { get; set; }

        // Ejemplos: porción, ml o unidad.
        public string unidadMedida { get; set; }

        public bool activa { get; set; }
    }
}

