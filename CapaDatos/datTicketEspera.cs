using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    namespace CapaDatos
    {
        public class datTicketEspera
        {
            private static readonly datTicketEspera _instancia = new datTicketEspera();
            private readonly List<entTicketEspera> listaTickets = new List<entTicketEspera>();
            private int correlativo = 0;

            public static datTicketEspera Instancia
            {
                get { return _instancia; }
            }

            public entTicketEspera Registrar(entTicketEspera ticket)
            {
                correlativo++;

                ticket.idTicketEspera = correlativo;
                ticket.numeroTicket = correlativo.ToString("D4");

                listaTickets.Add(ticket);
                return ticket;
            }

            public List<entTicketEspera> Listar()
            {
                return listaTickets
                    .OrderBy(x => x.fechaHoraRegistro)
                    .ToList();
            }

            public entTicketEspera ObtenerPorId(int idTicketEspera)
            {
                return listaTickets
                    .FirstOrDefault(x => x.idTicketEspera == idTicketEspera);
            }

            public bool Actualizar(entTicketEspera ticket)
            {
                entTicketEspera ticketActual = ObtenerPorId(ticket.idTicketEspera);

                if (ticketActual == null)
                    return false;

                ticketActual.numeroTicket = ticket.numeroTicket;
                ticketActual.idCliente = ticket.idCliente;
                ticketActual.nombreCliente = ticket.nombreCliente;
                ticketActual.cantidadPersonas = ticket.cantidadPersonas;
                ticketActual.fechaHoraRegistro = ticket.fechaHoraRegistro;
                ticketActual.fechaHoraLlamado = ticket.fechaHoraLlamado;
                ticketActual.fechaHoraSalida = ticket.fechaHoraSalida;
                ticketActual.estadoTicket = ticket.estadoTicket;

                return true;
            }
        }
    }
}
