using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entProductoCarta
    {
        public int idProductoCarta { get; set; }
        public string nombre { get; set; }
        public string categoria { get; set; }
        public decimal precio { get; set; }
        public bool disponible { get; set; }
        public entAreaDestino areaDestino { get; set; }
        public string unidadVenta { get; set; }
        public int cantidadDisponible { get; set; }
    }

    public enum entAreaDestino
    {
        Cocina = 1,
        Bebidas = 2
    }
}
