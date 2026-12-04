using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logOrganizarPedidos
    {
        private static readonly logOrganizarPedidos _instancia =
            new logOrganizarPedidos();

        public static logOrganizarPedidos Instancia
        {
            get { return _instancia; }
        }

        private logOrganizarPedidos()
        {
        }

        public void AvanzarPreparacion(int idAsignacionPreparacion)
        {
            entAsignacionPreparacion asignacion =
                datAsignacionPreparacion.Instancia.Listar()
                    .FirstOrDefault(x =>
                        x.idAsignacionPreparacion == idAsignacionPreparacion);

            if (asignacion == null)
                throw new Exception("La asignación no existe.");

            entDetallePedido detalle = datPedido.Instancia.Listar()
                .SelectMany(p => p.detalle)
                .FirstOrDefault(d => d.idDetallePedido == asignacion.idDetallePedido);

            if (detalle == null)
                throw new Exception("No se encontró el producto del pedido.");

            if (asignacion.estado == entEstadoAsignacionPreparacion.Asignado)
            {
                asignacion.estado = entEstadoAsignacionPreparacion.EnAlistamiento;
                detalle.estadoPreparacion = entEstadoPreparacion.EnPreparacion;
            }
            else if (asignacion.estado ==
                     entEstadoAsignacionPreparacion.EnAlistamiento)
            {
                asignacion.estado = entEstadoAsignacionPreparacion.Listo;
                detalle.estadoPreparacion = entEstadoPreparacion.Preparado;
            }
            else
            {
                throw new Exception("El producto ya fue marcado como listo.");
            }
        }
        public entAsignacionPreparacion AsignarArea(
            int idPedido,
            int idDetallePedido,
            int idAreaCocina)
        {
            entPedido pedido = datPedido.Instancia.ObtenerPorId(idPedido);

            if (pedido == null)
                throw new Exception("El pedido no existe.");

            if (pedido.estadoPedido != entEstadoPedido.EnviadoACocina)
                throw new Exception(
                    "El pedido no está disponible para organizar.");

            entDetallePedido detalle = pedido.detalle
                .FirstOrDefault(x => x.idDetallePedido == idDetallePedido);

            if (detalle == null)
                throw new Exception("El producto no pertenece al pedido.");

            entProductoCarta producto = datProductoCarta.Instancia
                .ObtenerPorId(detalle.idProductoCarta);

            if (producto == null || producto.areaDestino != entAreaDestino.Cocina)
                throw new Exception(
                    "El producto no está destinado a cocina.");

            if (datAsignacionPreparacion.Instancia
                .ObtenerPorDetalle(idDetallePedido) != null)
                throw new Exception(
                    "Este producto ya fue asignado a un área.");

            entAreaCocina area = datAreaCocina.Instancia.Listar()
                .FirstOrDefault(x => x.idAreaCocina == idAreaCocina);

            if (area == null || !area.activa)
                throw new Exception(
                    "El área seleccionada no existe o está inactiva.");

            entAsignacionPreparacion asignacion =
                new entAsignacionPreparacion
                {
                    idDetallePedido = idDetallePedido,
                    idAreaCocina = idAreaCocina,
                    fechaHoraAsignacion = DateTime.Now,
                    estado = entEstadoAsignacionPreparacion.Asignado
                };

            return datAsignacionPreparacion.Instancia.Registrar(asignacion);
        }

        public List<entAsignacionPreparacion> ListarAsignaciones()
        {
            return datAsignacionPreparacion.Instancia.Listar();
        }
        
    }
}
