using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logPago
    {
        private static readonly logPago _instancia = new logPago();

        public static logPago Instancia
        {
            get { return _instancia; }
        }

        private logPago()
        {
        }

        public decimal CalcularTotal(int idAsignacionMesa)
        {
            entAsignacionMesa asignacion =
                datAsignacionMesa.Instancia.ObtenerPorId(idAsignacionMesa);

            if (asignacion == null || !asignacion.activa)
                throw new Exception("La asignación no existe o ya está cerrada.");

            List<entPedido> pedidos = datPedido.Instancia.Listar()
                .Where(x => x.idAsignacionMesa == idAsignacionMesa)
                .ToList();

            return pedidos
                .SelectMany(x => x.detalle)
                .Where(x => x.estadoPreparacion != entEstadoPreparacion.Cancelado)
                .Sum(x => x.subtotal);
        }

        public entPago RegistrarPago(
            int idAsignacionMesa,
            entMedioPago medioPago)
        {
            entAsignacionMesa asignacion =
                datAsignacionMesa.Instancia.ObtenerPorId(idAsignacionMesa);

            if (asignacion == null || !asignacion.activa)
                throw new Exception("La asignación no existe o ya está cerrada.");

            if (datPago.Instancia.ObtenerPorAsignacion(idAsignacionMesa) != null)
                throw new Exception("Esta cuenta ya tiene un pago registrado.");

            if (!Enum.IsDefined(typeof(entMedioPago), medioPago))
                throw new Exception("Seleccione un medio de pago válido.");

            List<entPedido> pedidos = datPedido.Instancia.Listar()
                .Where(x => x.idAsignacionMesa == idAsignacionMesa)
                .ToList();

            if (pedidos.Count == 0)
                throw new Exception("La asignación no tiene pedidos.");

            var detallesVigentes = pedidos
                .SelectMany(x => x.detalle)
                .Where(x => x.estadoPreparacion != entEstadoPreparacion.Cancelado)
                .ToList();

            if (detallesVigentes.Count == 0)
                throw new Exception(
                    "No hay productos para cobrar. La atención deberá cerrarse sin pago.");

            if (detallesVigentes.Any(
                x => x.estadoPreparacion != entEstadoPreparacion.Entregado))
            {
                throw new Exception(
                    "Todos los productos vigentes deben estar entregados antes del cobro.");
            }

            decimal total = detallesVigentes.Sum(x => x.subtotal);

            if (total <= 0)
                throw new Exception("El total debe ser mayor a cero.");

            entPago pago = new entPago
            {
                idAsignacionMesa = idAsignacionMesa,
                montoTotal = total,
                medioPago = medioPago,
                fechaHoraPago = DateTime.Now
            };

            datPago.Instancia.Registrar(pago);

            // Cierra la atención y libera todas las mesas de la asignación.
            logAsignacionMesa.Instancia.FinalizarAtencion(idAsignacionMesa);

            return pago;
        }
        public void CerrarSinPago(int idAsignacionMesa)
        {
            entAsignacionMesa asignacion =
                datAsignacionMesa.Instancia.ObtenerPorId(idAsignacionMesa);

            if (asignacion == null || !asignacion.activa)
                throw new Exception("La asignación no existe o ya está cerrada.");

            if (datPago.Instancia.ObtenerPorAsignacion(idAsignacionMesa) != null)
                throw new Exception("La cuenta ya tiene un pago registrado.");

            bool hayProductosVigentes = datPedido.Instancia.Listar()
                .Where(x => x.idAsignacionMesa == idAsignacionMesa)
                .SelectMany(x => x.detalle)
                .Any(x => x.estadoPreparacion != entEstadoPreparacion.Cancelado);

            if (hayProductosVigentes)
            {
                throw new Exception(
                    "No se puede cerrar sin pago mientras existan productos " +
                    "que no estén cancelados.");
            }

            logAsignacionMesa.Instancia.FinalizarAtencion(idAsignacionMesa);
        }
    }
}