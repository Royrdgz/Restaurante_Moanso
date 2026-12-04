using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logMesa
    {
        private static readonly logMesa _instancia = new logMesa();

        public static logMesa Instancia
        {
            get { return _instancia; }
        }

        public entMesa RegistrarMesa(string codigoMesa, int capacidad)
        {
            if (string.IsNullOrWhiteSpace(codigoMesa))
                throw new Exception("Debe ingresar un código para la mesa.");

            if (capacidad <= 0)
                throw new Exception("La capacidad de la mesa debe ser mayor a cero.");

            bool existe = datMesa.Instancia.Listar()
                .Any(x => x.codigoMesa.Equals(
                    codigoMesa.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new Exception("Ya existe una mesa con ese código.");

            entMesa mesa = new entMesa
            {
                codigoMesa = codigoMesa.Trim().ToUpper(),
                capacidad = capacidad,
                estMesa = true,
                estadoMesa = entEstadoMesa.Disponible
            };

            return datMesa.Instancia.Registrar(mesa);
        }

        public List<entMesa> ListarMesas()
        {
            return datMesa.Instancia.Listar();
        }

        public List<entMesa> ListarMesasDisponibles()
        {
            return datMesa.Instancia.Listar()
                .Where(x => x.estMesa &&
                            x.estadoMesa == entEstadoMesa.Disponible)
                .ToList();
        }
    }
}
