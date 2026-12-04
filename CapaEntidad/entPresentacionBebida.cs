using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPresentacionBebida
    {
        public int idPresentacionBebida { get; set; }
        public string nombre { get; set; }

        // Cantidad que contiene la presentación, en mililitros.
        public decimal volumenMl { get; set; }

        public bool activa { get; set; }
    }
}
