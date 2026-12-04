using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logPreparacion
    {
        private static readonly logPreparacion _instancia =
            new logPreparacion();

        public static logPreparacion Instancia
        {
            get { return _instancia; }
        }

        private logPreparacion()
        {
        }

        public entPreparacion RegistrarPreparacion(
            string nombre,
            string unidadMedida)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Ingrese el nombre de la preparación.");

            if (string.IsNullOrWhiteSpace(unidadMedida))
                throw new Exception("Ingrese la unidad de medida.");

            bool existe = datPreparacion.Instancia.Listar()
                .Any(x => x.nombre.Equals(
                    nombre.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new Exception(
                    "Ya existe una preparación con ese nombre.");

            entPreparacion preparacion = new entPreparacion
            {
                nombre = nombre.Trim(),
                unidadMedida = unidadMedida.Trim(),
                activa = true
            };

            return datPreparacion.Instancia.Registrar(preparacion);
        }

        public List<entPreparacion> ListarPreparaciones()
        {
            return datPreparacion.Instancia.Listar();
        }
    }
}
