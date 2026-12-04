using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logProductoCarta
    {
        private static readonly logProductoCarta _instancia =
            new logProductoCarta();

        public static logProductoCarta Instancia
        {
            get { return _instancia; }
        }

        private logProductoCarta()
        {
        }

        public entProductoCarta RegistrarProducto(
            string nombre,
            string categoria,
            decimal precio,
            entAreaDestino areaDestino)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Ingrese el nombre del producto.");

            if (string.IsNullOrWhiteSpace(categoria))
                throw new Exception("Ingrese la categoría del producto.");

            if (precio <= 0)
                throw new Exception("El precio debe ser mayor a cero.");

            if (!Enum.IsDefined(typeof(entAreaDestino), areaDestino))
                throw new Exception("Seleccione un área de destino válida.");

            bool existe = datProductoCarta.Instancia.Listar()
                .Any(x => x.nombre.Equals(
                    nombre.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new Exception("Ya existe un producto con ese nombre.");

            entProductoCarta producto = new entProductoCarta
            {
                nombre = nombre.Trim(),
                categoria = categoria.Trim(),
                precio = precio,
                disponible = true,
                areaDestino = areaDestino
            };

            return datProductoCarta.Instancia.Registrar(producto);
        }

        public List<entProductoCarta> ListarProductos()
        {
            return datProductoCarta.Instancia.Listar();
        }

        public List<entProductoCarta> ListarDisponibles()
        {
            return datProductoCarta.Instancia.Listar()
                .Where(x => x.disponible)
                .ToList();
        }
    }
}
