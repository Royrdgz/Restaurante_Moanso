using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logInsumo
    {
        private static readonly logInsumo _instancia = new logInsumo();

        public static logInsumo Instancia
        {
            get { return _instancia; }
        }

        private logInsumo()
        {
        }

        public entInsumo RegistrarInsumo(
            string nombre,
            string unidadMedida,
            decimal cantidadInicial)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Ingrese el nombre del insumo.");

            if (string.IsNullOrWhiteSpace(unidadMedida))
                throw new Exception("Ingrese la unidad de medida.");

            if (cantidadInicial < 0)
                throw new Exception(
                    "La cantidad inicial no puede ser negativa.");

            bool existe = datInsumo.Instancia.Listar()
                .Any(x => x.nombre.Equals(
                    nombre.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new Exception("Ya existe un insumo con ese nombre.");

            entInsumo insumo = new entInsumo
            {
                nombre = nombre.Trim(),
                unidadMedida = unidadMedida.Trim(),
                activo = true
            };

            return datInsumo.Instancia.Registrar(
                insumo,
                cantidadInicial);
        }

        public List<entInsumo> ListarInsumos()
        {
            return datInsumo.Instancia.Listar();
        }

        public decimal ConsultarExistencia(int idInsumo)
        {
            entExistenciaAlmacen existencia =
                datInsumo.Instancia.ObtenerExistencia(idInsumo);

            if (existencia == null)
                throw new Exception("No se encontró el insumo.");

            return existencia.cantidadDisponible;
        }
        public void IngresarStock(int idInsumo, decimal cantidad)
        {
            if (cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a cero.");

            entInsumo insumo = datInsumo.Instancia.ObtenerPorId(idInsumo);

            if (insumo == null || !insumo.activo)
                throw new Exception("El insumo no existe o está inactivo.");

            entExistenciaAlmacen existencia = datInsumo.Instancia
                .ObtenerExistencia(idInsumo);

            if (existencia == null)
                throw new Exception("No se encontró la existencia del insumo.");

            existencia.cantidadDisponible += cantidad;
        }
    }
}
