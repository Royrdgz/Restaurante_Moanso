using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    internal class entIncidenciaPedido
    {
        public int idIncidenciaPedido { get; set; }

        // Producto del pedido que resultó afectado.
        public int idDetallePedido { get; set; }

        // Insumo faltante, si se ha identificado.
        public int? idInsumo { get; set; }

        public string motivo { get; set; }
        public DateTime fechaHoraRegistro { get; set; }

        public entEstadoIncidenciaPedido estado { get; set; }

        // Se completa cuando el cliente elige otro producto.
        public int? idDetallePedidoReemplazo { get; set; }

        // Se completa cuando se registra la respuesta del cliente.
        public DateTime? fechaHoraResolucion { get; set; }
    }

    public enum entEstadoIncidenciaPedido
    {
        PendienteDeAviso = 1,
        EsperandoRespuestaCliente = 2,
        ProductoReemplazado = 3,
        ProductoCancelado = 4
    }
}

