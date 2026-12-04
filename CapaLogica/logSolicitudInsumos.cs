using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logSolicitudInsumos
    {
        private static readonly logSolicitudInsumos _instancia =
            new logSolicitudInsumos();

        public static logSolicitudInsumos Instancia
        {
            get { return _instancia; }
        }

        private logSolicitudInsumos()
        {
        }

        public entSolicitudInsumos RegistrarSolicitud(
            int? idPedido,
            int idSolicitante,
            int idEmpleadoRegistro,
            string observacion,
            List<entDetalleSolicitudInsumos> detalles)
        {
            if (idSolicitante <= 0)
                throw new Exception("Indique el identificador del solicitante.");

            if (idEmpleadoRegistro <= 0)
                throw new Exception(
                    "Indique el identificador del empleado de almacén.");

            if (idPedido.HasValue && idPedido.Value <= 0)
                throw new Exception("El identificador del pedido no es válido.");

            if (idPedido.HasValue &&
                datPedido.Instancia.ObtenerPorId(idPedido.Value) == null)
                throw new Exception("El pedido indicado no existe.");

            if (detalles == null || detalles.Count == 0)
                throw new Exception(
                    "Agregue al menos un insumo a la solicitud.");

            if (detalles.Any(x => x == null))
                throw new Exception("Hay un detalle de solicitud inválido.");

            if (detalles.GroupBy(x => x.idInsumo).Any(g => g.Count() > 1))
                throw new Exception(
                    "Un insumo no puede aparecer dos veces en la solicitud.");

            List<entDetalleSolicitudInsumos> detallesValidados =
                new List<entDetalleSolicitudInsumos>();

            foreach (entDetalleSolicitudInsumos detalle in detalles)
            {
                entInsumo insumo =
                    datInsumo.Instancia.ObtenerPorId(detalle.idInsumo);

                if (insumo == null || !insumo.activo)
                    throw new Exception(
                        "Uno de los insumos no existe o está inactivo.");

                if (detalle.cantidadSolicitada <= 0)
                    throw new Exception(
                        "La cantidad solicitada debe ser mayor a cero.");

                detallesValidados.Add(new entDetalleSolicitudInsumos
                {
                    idInsumo = detalle.idInsumo,
                    cantidadSolicitada = detalle.cantidadSolicitada
                });
            }

            entSolicitudInsumos solicitud = new entSolicitudInsumos
            {
                idPedido = idPedido,
                idSolicitante = idSolicitante,
                idEmpleadoRegistro = idEmpleadoRegistro,
                fechaHoraRegistro = DateTime.Now,
                observacion = observacion == null
                    ? ""
                    : observacion.Trim(),
                estado = entEstadoSolicitudInsumos.Registrada,
                detalles = detallesValidados
            };

            return datSolicitudInsumos.Instancia.Registrar(solicitud);
        }

        public List<entSolicitudInsumos> ListarSolicitudes()
        {
            return datSolicitudInsumos.Instancia.Listar();
        }
    }
}
