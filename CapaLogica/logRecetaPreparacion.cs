using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logRecetaPreparacion
    {
        private static readonly logRecetaPreparacion _instancia =
            new logRecetaPreparacion();

        public static logRecetaPreparacion Instancia
        {
            get { return _instancia; }
        }

        private logRecetaPreparacion()
        {
        }

        public entRecetaPreparacion RegistrarReceta(
            int idPreparacion,
            decimal rendimiento,
            List<entDetalleRecetaPreparacion> detalles)
        {
            entPreparacion preparacion = datPreparacion.Instancia
                .ObtenerPorId(idPreparacion);

            if (preparacion == null || !preparacion.activa)
                throw new Exception(
                    "La preparación no existe o está inactiva.");

            if (datRecetaPreparacion.Instancia
                .ObtenerPorPreparacion(idPreparacion) != null)
                throw new Exception(
                    "La preparación ya tiene una receta activa.");

            if (rendimiento <= 0)
                throw new Exception("El rendimiento debe ser mayor a cero.");

            if (detalles == null || detalles.Count == 0)
                throw new Exception("Agregue al menos un insumo.");

            if (detalles.Any(x => x == null))
                throw new Exception("La receta contiene un detalle inválido.");

            if (detalles.GroupBy(x => x.idInsumo).Any(g => g.Count() > 1))
                throw new Exception(
                    "Un insumo no puede aparecer dos veces en la receta.");

            List<entDetalleRecetaPreparacion> detallesValidados =
                new List<entDetalleRecetaPreparacion>();

            foreach (entDetalleRecetaPreparacion detalle in detalles)
            {
                entInsumo insumo = datInsumo.Instancia
                    .ObtenerPorId(detalle.idInsumo);

                if (insumo == null || !insumo.activo)
                    throw new Exception(
                        "Uno de los insumos no existe o está inactivo.");

                if (detalle.cantidadNecesaria <= 0)
                    throw new Exception(
                        "La cantidad de cada insumo debe ser mayor a cero.");

                detallesValidados.Add(new entDetalleRecetaPreparacion
                {
                    idInsumo = detalle.idInsumo,
                    cantidadNecesaria = detalle.cantidadNecesaria
                });
            }

            entRecetaPreparacion receta = new entRecetaPreparacion
            {
                idPreparacion = idPreparacion,
                rendimiento = rendimiento,
                activa = true,
                detalles = detallesValidados
            };

            return datRecetaPreparacion.Instancia.Registrar(receta);
        }

        public List<entRecetaPreparacion> ListarRecetas()
        {
            return datRecetaPreparacion.Instancia.Listar();
        }
    }
}
