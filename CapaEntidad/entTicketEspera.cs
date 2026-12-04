using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class entTicketEspera
    {
        public int idTicketEspera { get; set; }
        public string numeroTicket { get; set; }
        public int? idCliente { get; set; }
        public string nombreCliente { get; set; }
        public int cantidadPersonas { get; set; }
        public DateTime fechaHoraRegistro { get; set; }
        public DateTime? fechaHoraLlamado { get; set; }
        public DateTime? fechaHoraSalida { get; set; }
        public entEstadoTicket estadoTicket { get; set; }
    }

    public enum entEstadoTicket
    {
        EnEspera = 1,
        Llamado = 2,
        Asignado = 3,
        Cancelado = 4,
        SeRetiro = 5,
        Finalizado = 6
    }
}
