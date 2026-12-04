using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entReservaDetallePedido
    {
        public int idReservaDetallePedido { get; set; }
        public int idDetallePedido { get; set; }

        public entTipoRecursoReserva tipoRecurso { get; set; }

        // Se usa cuando la reserva corresponde a un insumo.
        public int? idInsumo { get; set; }

        // Se usa cuando corresponde a una preparación.
        public int? idPreparacion { get; set; }

        public decimal cantidadReservada { get; set; }
        public entEstadoReserva estado { get; set; }
    }

    public enum entTipoRecursoReserva
    {
        InsumoCocina = 1,
        Preparacion = 2
    }

    public enum entEstadoReserva
    {
        Reservada = 1,
        Consumida = 2,
        Liberada = 3
    }
}
