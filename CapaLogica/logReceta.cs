using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logReceta
    {
        private static readonly logReceta _instancia = new logReceta();

        public static logReceta Instancia
        {
            get { return _instancia; }
        }

        private logReceta()
        {
        }

        public entReceta RegistrarReceta(
            int idProductoCarta,
            decimal rendimiento,
            List<entDetalleReceta> detalles)
        {
            entProductoCarta producto = datProductoCarta.Instancia
                .ObtenerPorId(idProductoCarta);

            if (producto == null)
                throw new Exception("El producto de la carta no existe.");

            if (datReceta.Instancia.ObtenerPorProducto(idProductoCarta) != null)
                throw new Exception("El producto ya tiene una receta activa.");

            if (rendimiento <= 0)
                throw new Exception("El rendimiento debe ser mayor a cero.");

            if (detalles == null || detalles.Count == 0)
                throw new Exception("Agregue al menos un insumo a la receta.");

            if (detalles.Any(x => x == null))
                throw new Exception("La receta contiene un detalle inválido.");

            if (detalles.GroupBy(x => x.idInsumo).Any(g => g.Count() > 1))
                throw new Exception(
                    "Un insumo no puede aparecer dos veces en la misma receta.");

            List<entDetalleReceta> detallesValidados =
                new List<entDetalleReceta>();

            foreach (entDetalleReceta detalle in detalles)
            {
                entInsumo insumo = datInsumo.Instancia
                    .ObtenerPorId(detalle.idInsumo);

                if (insumo == null || !insumo.activo)
                    throw new Exception(
                        "Uno de los insumos no existe o está inactivo.");

                if (detalle.cantidadNecesaria <= 0)
                    throw new Exception(
                        "La cantidad de cada insumo debe ser mayor a cero.");

                detallesValidados.Add(new entDetalleReceta
                {
                    idInsumo = detalle.idInsumo,
                    cantidadNecesaria = detalle.cantidadNecesaria
                });
            }

            entReceta receta = new entReceta
            {
                idProductoCarta = idProductoCarta,
                rendimiento = rendimiento,
                activa = true,
                detalles = detallesValidados
            };

            return datReceta.Instancia.Registrar(receta);
        }

        public List<entReceta> ListarRecetas()
        {
            return datReceta.Instancia.Listar();
        }
        public entReceta RegistrarRecetaCompleta(
    int idProductoCarta,
    decimal rendimiento,
    List<entDetalleReceta> insumos,
    List<entPreparacionReceta> preparaciones)
        {
            entProductoCarta producto = datProductoCarta.Instancia
                .ObtenerPorId(idProductoCarta);

            if (producto == null)
                throw new Exception("El producto de la carta no existe.");

            if (datReceta.Instancia.ObtenerPorProducto(idProductoCarta) != null)
                throw new Exception("El producto ya tiene una receta activa.");

            if (rendimiento <= 0)
                throw new Exception("El rendimiento debe ser mayor a cero.");

            if (insumos == null || preparaciones == null)
                throw new Exception("Las listas de ingredientes no son válidas.");

            if (insumos.Count == 0 && preparaciones.Count == 0)
                throw new Exception(
                    "Agregue al menos un insumo o una preparación.");

            if (insumos.Any(x => x == null) ||
                preparaciones.Any(x => x == null))
                throw new Exception("La receta contiene un detalle inválido.");

            if (insumos.GroupBy(x => x.idInsumo).Any(g => g.Count() > 1))
                throw new Exception("Un insumo está repetido en la receta.");

            if (preparaciones.GroupBy(x => x.idPreparacion)
                .Any(g => g.Count() > 1))
                throw new Exception("Una preparación está repetida en la receta.");

            List<entDetalleReceta> insumosValidados =
                new List<entDetalleReceta>();

            foreach (entDetalleReceta detalle in insumos)
            {
                entInsumo insumo = datInsumo.Instancia
                    .ObtenerPorId(detalle.idInsumo);

                if (insumo == null || !insumo.activo)
                    throw new Exception(
                        "Uno de los insumos no existe o está inactivo.");

                if (detalle.cantidadNecesaria <= 0)
                    throw new Exception(
                        "La cantidad de cada insumo debe ser mayor a cero.");

                insumosValidados.Add(new entDetalleReceta
                {
                    idInsumo = detalle.idInsumo,
                    cantidadNecesaria = detalle.cantidadNecesaria
                });
            }

            List<entPreparacionReceta> preparacionesValidadas =
                new List<entPreparacionReceta>();

            foreach (entPreparacionReceta detalle in preparaciones)
            {
                entPreparacion preparacion = datPreparacion.Instancia
                    .ObtenerPorId(detalle.idPreparacion);

                if (preparacion == null || !preparacion.activa)
                    throw new Exception(
                        "Una preparación no existe o está inactiva.");

                if (detalle.cantidadNecesaria <= 0)
                    throw new Exception(
                        "La cantidad de cada preparación debe ser mayor a cero.");

                preparacionesValidadas.Add(new entPreparacionReceta
                {
                    idPreparacion = detalle.idPreparacion,
                    cantidadNecesaria = detalle.cantidadNecesaria
                });
            }

            entReceta receta = new entReceta
            {
                idProductoCarta = idProductoCarta,
                rendimiento = rendimiento,
                activa = true,
                detalles = insumosValidados
            };

            datReceta.Instancia.Registrar(receta);

            foreach (entPreparacionReceta detalle in preparacionesValidadas)
            {
                detalle.idReceta = receta.idReceta;
                datPreparacionReceta.Instancia.Registrar(detalle);
            }

            return receta;
        }
    }
}
