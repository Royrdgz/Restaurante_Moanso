using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entConsumoProduccion
    {
        public int idConsumoProduccion { get; set; }
        public int idProduccion { get; set; }
        public int idInsumo { get; set; }
        public decimal cantidadConsumida { get; set; }
    }
}
