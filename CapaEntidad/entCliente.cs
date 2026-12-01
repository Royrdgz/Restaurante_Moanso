using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entCliente
    {
        public int idCliente { get; set; }
        public string documento { get; set; }
        public int idTipoCliente { get; set; }
        public int idTipoDocumento { get; set; }
        public DateTime fecRegCliente { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string telefono { get; set; }
        public Boolean estCliente { get; set; }
        public string correo {  get; set; }
    }
}
