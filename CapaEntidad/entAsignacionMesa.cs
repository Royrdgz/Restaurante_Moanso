using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entAsignacionMesa
    {
        public int idAsignacionMesa { get; set; }
        public int idTicketEspera { get; set; }
        public List<int> idsMesas { get; set; }
        public DateTime fechaHoraAsignacion { get; set; }
        public bool activa { get; set; }

        public entAsignacionMesa()
        {
            idsMesas = new List<int>();
        }
    }
}
