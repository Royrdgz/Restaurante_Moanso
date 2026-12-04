using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entDetallePedido
    {
        public int idDetallePedido { get; set; }
        public int idPedido { get; set; }
        public int idProductoCarta { get; set; }

        public string nombreProducto { get; set; }
        public int cantidad { get; set; }
        public decimal precioUnitario { get; set; }
        public string observacion { get; set; }
        public bool reservasRegistradas { get; set; }

        public entEstadoPreparacion estadoPreparacion { get; set; }

        public decimal subtotal
        {
            get { return cantidad * precioUnitario; }
        }
        // Se usa cuando el producto es una bebida preparada.
        public int? idPrecioPresentacionBebida { get; set; }

        // Se guarda el nombre para conservar cómo se vendió el producto.
        public string nombrePresentacion { get; set; }

        // Mililitros correspondientes a una unidad de esta presentación.
        public decimal? volumenUnitarioMl { get; set; }
    }

    // Fuera de la clase, pero dentro de CapaEntidad.
    public enum entEstadoPreparacion
    {
        Pendiente = 0,
        EnPreparacion = 1,
        Preparado = 2,
        Entregado = 3,
        Cancelado = 4
    }
}
