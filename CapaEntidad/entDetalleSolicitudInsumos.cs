using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetalleSolicitudInsumos
    {
        public int idDetalleSolicitudInsumos { get; set; }
        public int idSolicitudInsumos { get; set; }
        public int idInsumo { get; set; }
        public decimal cantidadSolicitada { get; set; }
    }
}
