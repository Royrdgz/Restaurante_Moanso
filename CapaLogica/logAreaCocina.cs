using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logAreaCocina
    {
        private static readonly logAreaCocina _instancia =
            new logAreaCocina();

        public static logAreaCocina Instancia
        {
            get { return _instancia; }
        }

        private logAreaCocina()
        {
        }

        public entAreaCocina RegistrarArea(
            string nombre,
            string descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Ingrese el nombre del área.");

            bool existe = datAreaCocina.Instancia.Listar()
                .Any(x => x.nombre.Equals(
                    nombre.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new Exception("Ya existe un área con ese nombre.");

            entAreaCocina area = new entAreaCocina
            {
                nombre = nombre.Trim(),
                descripcion = descripcion == null
                    ? ""
                    : descripcion.Trim(),
                activa = true
            };

            return datAreaCocina.Instancia.Registrar(area);
        }

        public List<entAreaCocina> ListarAreas()
        {
            return datAreaCocina.Instancia.Listar();
        }
    }
}
