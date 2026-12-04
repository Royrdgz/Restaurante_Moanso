using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logDespachoAlmacen
    {
        private static readonly logDespachoAlmacen _instancia =
            new logDespachoAlmacen();

        public static logDespachoAlmacen Instancia
        {
            get { return _instancia; }
        }

        private logDespachoAlmacen()
        {
        }

        public entDespachoAlmacen DespacharSolicitud(
            int idSolicitud,
            int idEmpleadoDespacho,
            string observacion)
        {
            if (idEmpleadoDespacho <= 0)
                throw new Exception(
                    "Indique el identificador del empleado de almacén.");

            entSolicitudInsumos solicitud =
                datSolicitudInsumos.Instancia.ObtenerPorId(idSolicitud);

            if (solicitud == null)
                throw new Exception("La solicitud no existe.");

            if (solicitud.estado != entEstadoSolicitudInsumos.Registrada)
                throw new Exception(
                    "La solicitud ya fue atendida o cancelada.");

            if (solicitud.detalles == null || solicitud.detalles.Count == 0)
                throw new Exception("La solicitud no tiene insumos.");

            entDespachoAlmacen despacho = new entDespachoAlmacen
            {
                idSolicitudInsumos = idSolicitud,
                idEmpleadoDespacho = idEmpleadoDespacho,
                fechaHoraRegistro = DateTime.Now,
                observacion = observacion == null ? "" : observacion.Trim()
            };

            bool faltaAlgunInsumo = false;
            bool hayCantidadDespachada = false;

            // Primero calcula y valida todas las cantidades.
            foreach (entDetalleSolicitudInsumos detalle in solicitud.detalles)
            {
                entExistenciaAlmacen existencia =
                    datInsumo.Instancia.ObtenerExistencia(detalle.idInsumo);

                if (existencia == null)
                    throw new Exception(
                        "No se encontró la existencia de un insumo solicitado.");

                if (existencia.cantidadDisponible < 0)
                    throw new Exception(
                        "La existencia de un insumo no puede ser negativa.");

                decimal cantidadDespachada = Math.Min(
                    detalle.cantidadSolicitada,
                    existencia.cantidadDisponible);

                if (cantidadDespachada < detalle.cantidadSolicitada)
                    faltaAlgunInsumo = true;

                if (cantidadDespachada > 0)
                    hayCantidadDespachada = true;

                despacho.detalles.Add(new entDetalleDespachoAlmacen
                {
                    idDetalleSolicitudInsumos =
                        detalle.idDetalleSolicitudInsumos,
                    cantidadDespachada = cantidadDespachada
                });
            }

            // Descuenta de almacén y registra la cantidad en cocina.
            for (int i = 0; i < solicitud.detalles.Count; i++)
            {
                entDetalleSolicitudInsumos detalleSolicitud =
                    solicitud.detalles[i];

                entExistenciaAlmacen existencia =
                    datInsumo.Instancia.ObtenerExistencia(
                        detalleSolicitud.idInsumo);

                decimal cantidadDespachada =
                    despacho.detalles[i].cantidadDespachada;

                existencia.cantidadDisponible -= cantidadDespachada;

                if (cantidadDespachada > 0)
                {
                    datExistenciaCocina.Instancia.AgregarCantidad(
                        detalleSolicitud.idInsumo,
                        cantidadDespachada);
                }
            }

            if (!hayCantidadDespachada)
            {
                solicitud.estado = entEstadoSolicitudInsumos.SinStock;
            }
            else if (faltaAlgunInsumo)
            {
                solicitud.estado =
                    entEstadoSolicitudInsumos.DespachadaParcial;
            }
            else
            {
                solicitud.estado =
                    entEstadoSolicitudInsumos.DespachadaCompleta;
            }

            return datDespachoAlmacen.Instancia.Registrar(despacho);
        }

        public List<entDespachoAlmacen> ListarDespachos()
        {
            return datDespachoAlmacen.Instancia.Listar();
        }
    }
}
