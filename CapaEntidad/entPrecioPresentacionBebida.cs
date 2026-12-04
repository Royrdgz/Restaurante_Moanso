using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entPrecioPresentacionBebida
    {
        public int idPrecioPresentacionBebida { get; set; }
        public int idBebidaPreparada { get; set; }
        public int idPresentacionBebida { get; set; }
        public decimal precio { get; set; }
        public bool activa { get; set; }
    }
}
