using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;
using static CapaEntidad.entDetallePedido;

namespace CapaLogica
{
    public class logPedido
    {
        private static readonly logPedido _instancia = new logPedido();

        public static logPedido Instancia
        {
            get { return _instancia; }
        }

        private logPedido()
        {
        }

        public entPedido ConfirmarPedido(
            int idAsignacionMesa,
            int idMozo,
            List<entDetallePedido> detalles)
        {
            entAsignacionMesa asignacion =
                datAsignacionMesa.Instancia.ObtenerPorId(idAsignacionMesa);

            if (asignacion == null || !asignacion.activa)
                throw new Exception(
                    "La asignación de mesa no existe o ya no está activa.");

            if (idMozo <= 0)
                throw new Exception("Debe indicar el identificador del mozo.");

            if (detalles == null || detalles.Count == 0)
                throw new Exception(
                    "El pedido debe contener al menos un producto.");

            List<entDetallePedido> detallesConfirmados =
                new List<entDetallePedido>();

            List<List<entReservaDetallePedido>> reservasPorDetalle =
    new List<List<entReservaDetallePedido>>();

            // Acumula el volumen total solicitado por cada preparación.
            Dictionary<int, decimal> volumenPorPreparacion =
                new Dictionary<int, decimal>();
            // Preparaciones usadas como componentes de platos.
            Dictionary<int, decimal> preparacionesParaPlatos =
                new Dictionary<int, decimal>();

            // Insumos usados directamente en los platos.
            Dictionary<int, decimal> insumosParaPlatos =
                new Dictionary<int, decimal>();

            foreach (entDetallePedido detalle in detalles)
            {
                List<entReservaDetallePedido> reservasLinea =
    new List<entReservaDetallePedido>();
                if (detalle == null || detalle.cantidad <= 0)
                    throw new Exception(
                        "Cada producto debe tener una cantidad mayor a cero.");

                entProductoCarta producto = datProductoCarta.Instancia
                    .ObtenerPorId(detalle.idProductoCarta);

                if (producto == null || !producto.disponible)
                    throw new Exception(
                        "Uno de los productos no existe o no está disponible.");

                entBebidaPreparada bebida = datBebidaPreparada.Instancia
                    .ListarBebidas()
                    .FirstOrDefault(x => x.idProductoCarta == producto.idProductoCarta);

                entDetallePedido confirmado = new entDetallePedido
                {
                    idProductoCarta = producto.idProductoCarta,
                    nombreProducto = producto.nombre,
                    cantidad = detalle.cantidad,
                    observacion = detalle.observacion
                };

                if (bebida != null)
                {
                    if (!detalle.idPrecioPresentacionBebida.HasValue)
                        throw new Exception(
                            "Seleccione una presentación para " + producto.nombre + ".");

                    entPrecioPresentacionBebida precio =
                        datBebidaPreparada.Instancia.ListarPrecios()
                            .FirstOrDefault(x =>
                                x.idPrecioPresentacionBebida ==
                                    detalle.idPrecioPresentacionBebida.Value &&
                                x.idBebidaPreparada == bebida.idBebidaPreparada &&
                                x.activa);

                    if (precio == null)
                        throw new Exception(
                            "La presentación elegida no tiene un precio activo " +
                            "para " + producto.nombre + ".");

                    entPresentacionBebida presentacion =
                        datBebidaPreparada.Instancia.ListarPresentaciones()
                            .FirstOrDefault(x =>
                                x.idPresentacionBebida == precio.idPresentacionBebida &&
                                x.activa);

                    if (presentacion == null)
                        throw new Exception(
                            "La presentación de " + producto.nombre + " no está activa.");

                    confirmado.idPrecioPresentacionBebida =
                        precio.idPrecioPresentacionBebida;
                    confirmado.nombrePresentacion = presentacion.nombre;
                    confirmado.volumenUnitarioMl = presentacion.volumenMl;
                    confirmado.precioUnitario = precio.precio;

                    decimal volumenSolicitado =
                        presentacion.volumenMl * detalle.cantidad;
                    reservasLinea.Add(new entReservaDetallePedido
                    {
                        tipoRecurso = entTipoRecursoReserva.Preparacion,
                        idPreparacion = bebida.idPreparacion,
                        cantidadReservada = volumenSolicitado,
                        estado = entEstadoReserva.Reservada
                    });

                    if (!volumenPorPreparacion.ContainsKey(bebida.idPreparacion))
                        volumenPorPreparacion[bebida.idPreparacion] = 0;

                    volumenPorPreparacion[bebida.idPreparacion] += volumenSolicitado;
                }
                else
                {
                    if (detalle.idPrecioPresentacionBebida.HasValue)
                        throw new Exception(
                            "El producto " + producto.nombre +
                            " no usa una presentación de bebida preparada.");

                    confirmado.precioUnitario = producto.precio;
                }
                if (producto.areaDestino == entAreaDestino.Cocina)
                {
                    entReceta receta = datReceta.Instancia
                        .ObtenerPorProducto(producto.idProductoCarta);

                    if (receta == null || receta.rendimiento <= 0)
                    {
                        throw new Exception(
                            "El producto " + producto.nombre +
                            " no tiene una receta activa válida.");
                    }

                    decimal factor = detalle.cantidad / receta.rendimiento;

                    // Calcula los insumos directos de la receta.
                    foreach (entDetalleReceta insumoReceta in receta.detalles)
                    {
                        decimal cantidad =
                            insumoReceta.cantidadNecesaria * factor;
                        reservasLinea.Add(new entReservaDetallePedido
                        {
                            tipoRecurso = entTipoRecursoReserva.InsumoCocina,
                            idInsumo = insumoReceta.idInsumo,
                            cantidadReservada = cantidad,
                            estado = entEstadoReserva.Reservada
                        });

                        if (!insumosParaPlatos.ContainsKey(insumoReceta.idInsumo))
                            insumosParaPlatos[insumoReceta.idInsumo] = 0;

                        insumosParaPlatos[insumoReceta.idInsumo] += cantidad;
                    }

                    // Calcula las preparaciones compartidas de la receta.
                    List<entPreparacionReceta> preparaciones =
                        datPreparacionReceta.Instancia.ListarPorReceta(receta.idReceta);

                    foreach (entPreparacionReceta preparacionReceta in preparaciones)
                    {
                        decimal cantidad =
                            preparacionReceta.cantidadNecesaria * factor;
                        reservasLinea.Add(new entReservaDetallePedido
                        {
                            tipoRecurso = entTipoRecursoReserva.Preparacion,
                            idPreparacion = preparacionReceta.idPreparacion,
                            cantidadReservada = cantidad,
                            estado = entEstadoReserva.Reservada
                        });

                        if (!preparacionesParaPlatos.ContainsKey(
                            preparacionReceta.idPreparacion))
                        {
                            preparacionesParaPlatos[preparacionReceta.idPreparacion] = 0;
                        }

                        preparacionesParaPlatos[preparacionReceta.idPreparacion] += cantidad;
                    }
                }
                detallesConfirmados.Add(confirmado);
                reservasPorDetalle.Add(reservasLinea);
            }
            // Comprueba insumos directos disponibles en cocina.
            foreach (KeyValuePair<int, decimal> item in insumosParaPlatos)
            {
                entExistenciaCocina existencia = datExistenciaCocina.Instancia
                    .ObtenerPorInsumo(item.Key);

                decimal disponible = existencia == null
                    ? 0
                    : existencia.cantidadDisponible;

                if (disponible < item.Value)
                {
                    entInsumo insumo = datInsumo.Instancia.ObtenerPorId(item.Key);
                    string nombre = insumo == null ? "un insumo" : insumo.nombre;

                    throw new Exception(
                        "No hay suficiente " + nombre +
                        " en cocina. Disponible: " + disponible +
                        "; necesario: " + item.Value + ".");
                }
            }

            // Suma la demanda de platos a la de bebidas para cada preparación.
            foreach (KeyValuePair<int, decimal> item in preparacionesParaPlatos)
            {
                if (!volumenPorPreparacion.ContainsKey(item.Key))
                    volumenPorPreparacion[item.Key] = 0;

                volumenPorPreparacion[item.Key] += item.Value;
            }
            // Comprueba el total por preparación antes de descontar.
            foreach (KeyValuePair<int, decimal> volumen in volumenPorPreparacion)
            {
                entExistenciaPreparacion existencia =
                    datExistenciaPreparacion.Instancia
                        .ObtenerPorPreparacion(volumen.Key);

                decimal disponible = existencia == null
                    ? 0
                    : existencia.cantidadDisponible;

                if (disponible < volumen.Value)
                {
                    entPreparacion preparacion = datPreparacion.Instancia
                        .ObtenerPorId(volumen.Key);

                    string nombre = preparacion == null
                        ? "la preparación"
                        : preparacion.nombre;

                    string unidad = preparacion == null
                        ? ""
                        : preparacion.unidadMedida;

                    throw new Exception(
                        "No hay suficiente " + nombre +
                        ". Disponible: " + disponible + " " + unidad +
                        "; necesario: " + volumen.Value + " " + unidad + ".");
                }
            }

            entPedido pedido = new entPedido
            {
                idAsignacionMesa = idAsignacionMesa,
                idMozo = idMozo,
                fechaHoraRegistro = DateTime.Now,
                estadoPedido = entEstadoPedido.EnviadoACocina,
                detalle = detallesConfirmados
            };

            // Registra el pedido y reserva el volumen en el prototipo.
            datPedido.Instancia.Registrar(pedido);
            for (int i = 0; i < pedido.detalle.Count; i++)
            {
                foreach (entReservaDetallePedido reserva in reservasPorDetalle[i])
                {
                    reserva.idDetallePedido = pedido.detalle[i].idDetallePedido;
                    datReservaDetallePedido.Instancia.Registrar(reserva);
                }
                pedido.detalle[i].reservasRegistradas = true;
            }

            foreach (KeyValuePair<int, decimal> volumen in volumenPorPreparacion)
            {
                entExistenciaPreparacion existencia =
                    datExistenciaPreparacion.Instancia
                        .ObtenerPorPreparacion(volumen.Key);

                existencia.cantidadDisponible -= volumen.Value;
            }
            foreach (KeyValuePair<int, decimal> item in insumosParaPlatos)
            {
                entExistenciaCocina existencia = datExistenciaCocina.Instancia
                    .ObtenerPorInsumo(item.Key);

                existencia.cantidadDisponible -= item.Value;
            }

            
            return pedido;
        }
        public void CambiarEstadoPreparacion(int idPedido,int idDetallePedido,entEstadoPreparacion nuevoEstado)
        {
            entPedido pedido = datPedido.Instancia.ObtenerPorId(idPedido);

            if (pedido == null)
                throw new Exception("El pedido no existe.");

            if (pedido.estadoPedido != entEstadoPedido.EnviadoACocina)
                throw new Exception("El pedido no está disponible para cocina.");

            entDetallePedido detalle = pedido.detalle
                .FirstOrDefault(x => x.idDetallePedido == idDetallePedido);

            if (detalle == null)
                throw new Exception("El producto no pertenece al pedido.");

            entProductoCarta producto = datProductoCarta.Instancia
                .ObtenerPorId(detalle.idProductoCarta);

            if (producto == null || producto.areaDestino != entAreaDestino.Cocina)
                throw new Exception("Este producto no corresponde a cocina.");

            bool transicionValida =
                (detalle.estadoPreparacion == entEstadoPreparacion.Pendiente &&
                 nuevoEstado == entEstadoPreparacion.EnPreparacion)
                ||
                (detalle.estadoPreparacion == entEstadoPreparacion.EnPreparacion &&
                 nuevoEstado == entEstadoPreparacion.Preparado);

            if (!transicionValida)
                throw new Exception(
                    "El producto debe pasar de pendiente a en preparación y luego a preparado.");

            detalle.estadoPreparacion = nuevoEstado;
        }

        public List<entPedido> ListarPedidos()
        {
            return datPedido.Instancia.Listar();
        }
        public void MarcarProductoEntregado(int idPedido, int idDetallePedido)
        {
            entPedido pedido = datPedido.Instancia.ObtenerPorId(idPedido);

            if (pedido == null)
                throw new Exception("El pedido no existe.");

            if (pedido.estadoPedido != entEstadoPedido.EnviadoACocina)
                throw new Exception("El pedido no está disponible para entrega.");

            entDetallePedido detalle = pedido.detalle
                .FirstOrDefault(x => x.idDetallePedido == idDetallePedido);

            if (detalle == null)
                throw new Exception("El producto no pertenece al pedido.");

            entProductoCarta producto = datProductoCarta.Instancia
                .ObtenerPorId(detalle.idProductoCarta);

            if (producto == null)
                throw new Exception("El producto no existe.");

            bool listoParaEntregar =
                (producto.areaDestino == entAreaDestino.Cocina &&
                 detalle.estadoPreparacion == entEstadoPreparacion.Preparado)
                ||
                (producto.areaDestino == entAreaDestino.Bebidas &&
                 detalle.estadoPreparacion == entEstadoPreparacion.Pendiente);

            if (!listoParaEntregar)
                throw new Exception(
                    "El producto aún no está listo o ya fue entregado.");

            detalle.estadoPreparacion = entEstadoPreparacion.Entregado;
        }
        public void CancelarProductoPendiente(int idPedido, int idDetallePedido)
        {
            entPedido pedido = datPedido.Instancia.ObtenerPorId(idPedido);

            if (pedido == null)
                throw new Exception("El pedido no existe.");

            if (pedido.estadoPedido != entEstadoPedido.EnviadoACocina)
                throw new Exception("El pedido no está disponible para modificar.");

            entDetallePedido detalle = pedido.detalle
                .FirstOrDefault(x => x.idDetallePedido == idDetallePedido);

            if (detalle == null)
                throw new Exception("El producto no pertenece al pedido.");

            if (detalle.estadoPreparacion != entEstadoPreparacion.Pendiente)
            {
                throw new Exception(
                    "Solo se puede cancelar un producto pendiente. " +
                    "Si cocina ya empezó a prepararlo, no se devolverán " +
                    "automáticamente sus ingredientes.");
            }

            if (!detalle.reservasRegistradas)
            {
                throw new Exception(
                    "Este detalle no tiene el registro de reservas necesario " +
                    "para cancelarlo de forma segura.");
            }

            List<entReservaDetallePedido> reservas = datReservaDetallePedido.Instancia
                .ListarPorDetalle(idDetallePedido);

            // Comprueba todos los destinos antes de devolver cantidades.
            foreach (entReservaDetallePedido reserva in reservas)
            {
                if (reserva.estado != entEstadoReserva.Reservada ||
                    reserva.cantidadReservada <= 0)
                {
                    throw new Exception("Una reserva no se encuentra en estado válido.");
                }

                if (reserva.tipoRecurso == entTipoRecursoReserva.InsumoCocina)
                {
                    if (!reserva.idInsumo.HasValue ||
                        datExistenciaCocina.Instancia
                            .ObtenerPorInsumo(reserva.idInsumo.Value) == null)
                    {
                        throw new Exception("No se encontró la existencia del insumo.");
                    }
                }
                else if (reserva.tipoRecurso == entTipoRecursoReserva.Preparacion)
                {
                    if (!reserva.idPreparacion.HasValue ||
                        datExistenciaPreparacion.Instancia
                            .ObtenerPorPreparacion(reserva.idPreparacion.Value) == null)
                    {
                        throw new Exception(
                            "No se encontró la existencia de la preparación.");
                    }
                }
                else
                {
                    throw new Exception("La reserva tiene un tipo de recurso inválido.");
                }
            }

            foreach (entReservaDetallePedido reserva in reservas)
            {
                if (reserva.tipoRecurso == entTipoRecursoReserva.InsumoCocina)
                {
                    entExistenciaCocina existencia = datExistenciaCocina.Instancia
                        .ObtenerPorInsumo(reserva.idInsumo.Value);

                    existencia.cantidadDisponible += reserva.cantidadReservada;
                }
                else
                {
                    entExistenciaPreparacion existencia =
                        datExistenciaPreparacion.Instancia
                            .ObtenerPorPreparacion(reserva.idPreparacion.Value);

                    existencia.cantidadDisponible += reserva.cantidadReservada;
                }

                reserva.estado = entEstadoReserva.Liberada;
            }

            detalle.estadoPreparacion = entEstadoPreparacion.Cancelado;
        }
    }
}
