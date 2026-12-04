using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logProduccion
    {
        private static readonly logProduccion _instancia =
            new logProduccion();

        public static logProduccion Instancia
        {
            get { return _instancia; }
        }

        private logProduccion()
        {
        }

        public entProduccion RegistrarProduccion(
            int idPreparacion,
            decimal cantidadProducida,
            int idEmpleadoRegistro,
            string observacion)
        {
            if (cantidadProducida <= 0)
                throw new Exception(
                    "La cantidad producida debe ser mayor a cero.");

            if (idEmpleadoRegistro <= 0)
                throw new Exception(
                    "Indique el identificador del empleado.");

            entPreparacion preparacion = datPreparacion.Instancia
                .ObtenerPorId(idPreparacion);

            if (preparacion == null || !preparacion.activa)
                throw new Exception(
                    "La preparación no existe o está inactiva.");

            entRecetaPreparacion receta = datRecetaPreparacion.Instancia
                .ObtenerPorPreparacion(idPreparacion);

            if (receta == null || receta.rendimiento <= 0)
                throw new Exception(
                    "La preparación no tiene una receta activa válida.");

            if (receta.detalles == null || receta.detalles.Count == 0)
                throw new Exception("La receta no contiene insumos.");

            decimal factor = cantidadProducida / receta.rendimiento;

            List<entConsumoProduccion> consumos =
                new List<entConsumoProduccion>();

            // Calcula y valida todos los insumos antes de descontar.
            foreach (entDetalleRecetaPreparacion detalle in receta.detalles)
            {
                entInsumo insumo = datInsumo.Instancia
                    .ObtenerPorId(detalle.idInsumo);

                if (insumo == null || !insumo.activo)
                    throw new Exception(
                        "Uno de los insumos no existe o está inactivo.");

                decimal cantidadNecesaria =
                    detalle.cantidadNecesaria * factor;

                entExistenciaCocina existencia = datExistenciaCocina.Instancia
                    .ObtenerPorInsumo(detalle.idInsumo);

                decimal disponible = existencia == null
                    ? 0
                    : existencia.cantidadDisponible;

                if (disponible < cantidadNecesaria)
                {
                    throw new Exception(
                        "Stock insuficiente de " + insumo.nombre +
                        ". Disponible: " + disponible +
                        " " + insumo.unidadMedida +
                        "; necesario: " + cantidadNecesaria +
                        " " + insumo.unidadMedida + ".");
                }

                consumos.Add(new entConsumoProduccion
                {
                    idInsumo = detalle.idInsumo,
                    cantidadConsumida = cantidadNecesaria
                });
            }

            entProduccion produccion = new entProduccion
            {
                idPreparacion = idPreparacion,
                idRecetaPreparacion = receta.idRecetaPreparacion,
                cantidadProducida = cantidadProducida,
                idEmpleadoRegistro = idEmpleadoRegistro,
                fechaHoraRegistro = DateTime.Now,
                observacion = observacion == null ? "" : observacion.Trim()
            };

            // Actualiza las existencias del prototipo en memoria.
            foreach (entConsumoProduccion consumo in consumos)
            {
                entExistenciaCocina existencia = datExistenciaCocina.Instancia
                    .ObtenerPorInsumo(consumo.idInsumo);

                existencia.cantidadDisponible -= consumo.cantidadConsumida;
            }

            datExistenciaPreparacion.Instancia.AgregarCantidad(
                idPreparacion,
                cantidadProducida);

            return datProduccion.Instancia.Registrar(produccion, consumos);
        }

        public List<entProduccion> ListarProducciones()
        {
            return datProduccion.Instancia.Listar();
        }

        public List<entExistenciaPreparacion> ListarExistencias()
        {
            return datExistenciaPreparacion.Instancia.Listar();
        }
    }
}