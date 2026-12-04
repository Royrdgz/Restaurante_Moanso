using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos.CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logColaEspera
    {
        private static readonly logColaEspera _instancia = new logColaEspera();

        public static logColaEspera Instancia
        {
            get { return _instancia; }
        }

        public entTicketEspera RegistrarTurno(
            string nombreCliente,
            int cantidadPersonas,
            int? idCliente = null)
        {
            if (string.IsNullOrWhiteSpace(nombreCliente))
                throw new Exception("Debe registrar el nombre del cliente.");

            if (cantidadPersonas <= 0)
                throw new Exception("La cantidad de personas debe ser mayor a cero.");

            entTicketEspera ticket = new entTicketEspera
            {
                idCliente = idCliente,
                nombreCliente = nombreCliente.Trim(),
                cantidadPersonas = cantidadPersonas,
                fechaHoraRegistro = DateTime.Now,
                estadoTicket = entEstadoTicket.EnEspera
            };

            return datTicketEspera.Instancia.Registrar(ticket);
        }

        public List<entTicketEspera> ListarTickets()
        {
            return datTicketEspera.Instancia.Listar();
        }

        public List<entTicketEspera> ListarEnEspera()
        {
            return datTicketEspera.Instancia.Listar()
                .Where(x => x.estadoTicket == entEstadoTicket.EnEspera)
                .ToList();
        }

        public entTicketEspera LlamarTurno(int idTicketEspera)
        {
            entTicketEspera ticket =
                datTicketEspera.Instancia.ObtenerPorId(idTicketEspera);

            if (ticket == null)
                throw new Exception("El ticket no existe.");

            if (ticket.estadoTicket != entEstadoTicket.EnEspera)
                throw new Exception("Solo se pueden llamar tickets que están en espera.");

            ticket.estadoTicket = entEstadoTicket.Llamado;
            ticket.fechaHoraLlamado = DateTime.Now;

            datTicketEspera.Instancia.Actualizar(ticket);
            return ticket;
        }

        public void CancelarTurno(int idTicketEspera)
        {
            CambiarEstadoSalida(idTicketEspera, entEstadoTicket.Cancelado);
        }

        public void RegistrarRetiro(int idTicketEspera)
        {
            CambiarEstadoSalida(idTicketEspera, entEstadoTicket.SeRetiro);
        }

        private void CambiarEstadoSalida(
            int idTicketEspera,
            entEstadoTicket nuevoEstado)
        {
            entTicketEspera ticket =
                datTicketEspera.Instancia.ObtenerPorId(idTicketEspera);

            if (ticket == null)
                throw new Exception("El ticket no existe.");

            if (ticket.estadoTicket == entEstadoTicket.Asignado ||
                ticket.estadoTicket == entEstadoTicket.Finalizado)
                throw new Exception("No se puede cancelar un ticket que ya fue asignado.");

            ticket.estadoTicket = nuevoEstado;
            ticket.fechaHoraSalida = DateTime.Now;

            datTicketEspera.Instancia.Actualizar(ticket);
        }
    }
}
