using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaDatos.CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logAsignacionMesa
    {
        private static readonly logAsignacionMesa _instancia =
            new logAsignacionMesa();

        public static logAsignacionMesa Instancia
        {
            get { return _instancia; }
        }

        public entAsignacionMesa AsignarMesas(
            int idTicketEspera,
            List<int> idsMesas)
        {
            if (idsMesas == null || idsMesas.Count == 0)
                throw new Exception("Debe seleccionar por lo menos una mesa.");

            List<int> mesasSeleccionadas = idsMesas.Distinct().ToList();

            entTicketEspera ticket =
                datTicketEspera.Instancia.ObtenerPorId(idTicketEspera);

            if (ticket == null)
                throw new Exception("El ticket no existe.");

            if (ticket.estadoTicket != entEstadoTicket.Llamado)
                throw new Exception("Primero debe llamar al ticket antes de asignar una mesa.");

            List<entMesa> mesas = new List<entMesa>();

            foreach (int idMesa in mesasSeleccionadas)
            {
                entMesa mesa = datMesa.Instancia.ObtenerPorId(idMesa);

                if (mesa == null)
                    throw new Exception("Una de las mesas seleccionadas no existe.");

                if (!mesa.estMesa ||
                    mesa.estadoMesa != entEstadoMesa.Disponible)
                    throw new Exception(
                        "La mesa " + mesa.codigoMesa + " no está disponible.");

                mesas.Add(mesa);
            }

            int capacidadTotal = mesas.Sum(x => x.capacidad);

            if (capacidadTotal < ticket.cantidadPersonas)
                throw new Exception(
                    "La capacidad de las mesas seleccionadas no es suficiente.");

            entAsignacionMesa asignacion = new entAsignacionMesa
            {
                idTicketEspera = idTicketEspera,
                idsMesas = mesasSeleccionadas,
                fechaHoraAsignacion = DateTime.Now,
                activa = true
            };

            datAsignacionMesa.Instancia.Registrar(asignacion);

            foreach (entMesa mesa in mesas)
            {
                mesa.estadoMesa = entEstadoMesa.Ocupada;
                datMesa.Instancia.Actualizar(mesa);
            }

            ticket.estadoTicket = entEstadoTicket.Asignado;
            datTicketEspera.Instancia.Actualizar(ticket);

            return asignacion;
        }

        public void FinalizarAtencion(int idAsignacionMesa)
        {
            entAsignacionMesa asignacion =
                datAsignacionMesa.Instancia.ObtenerPorId(idAsignacionMesa);

            if (asignacion == null || !asignacion.activa)
                throw new Exception("La asignación no existe o ya fue finalizada.");

            foreach (int idMesa in asignacion.idsMesas)
            {
                entMesa mesa = datMesa.Instancia.ObtenerPorId(idMesa);

                if (mesa != null)
                {
                    mesa.estadoMesa = entEstadoMesa.Disponible;
                    datMesa.Instancia.Actualizar(mesa);
                }
            }

            entTicketEspera ticket =
                datTicketEspera.Instancia
                    .ObtenerPorId(asignacion.idTicketEspera);

            if (ticket != null)
            {
                ticket.estadoTicket = entEstadoTicket.Finalizado;
                ticket.fechaHoraSalida = DateTime.Now;
                datTicketEspera.Instancia.Actualizar(ticket);
            }

            asignacion.activa = false;
            datAsignacionMesa.Instancia.Actualizar(asignacion);
        }

        public List<entAsignacionMesa> ListarAsignacionesActivas()
        {
            return datAsignacionMesa.Instancia.ListarActivas();
        }

    }

}
