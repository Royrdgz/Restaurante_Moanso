using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datExistenciaCocina
    {
        private static readonly datExistenciaCocina _instancia =
            new datExistenciaCocina();

        private readonly List<entExistenciaCocina> existencias =
            new List<entExistenciaCocina>();

        public static datExistenciaCocina Instancia
        {
            get { return _instancia; }
        }

        private datExistenciaCocina()
        {
        }

        public entExistenciaCocina ObtenerPorInsumo(int idInsumo)
        {
            return existencias.FirstOrDefault(
                x => x.idInsumo == idInsumo);
        }

        public List<entExistenciaCocina> Listar()
        {
            return existencias.ToList();
        }

        public void AgregarCantidad(int idInsumo, decimal cantidad)
        {
            entExistenciaCocina existencia = ObtenerPorInsumo(idInsumo);

            if (existencia == null)
            {
                existencia = new entExistenciaCocina
                {
                    idInsumo = idInsumo,
                    cantidadDisponible = 0
                };

                existencias.Add(existencia);
            }

            existencia.cantidadDisponible += cantidad;
        }
    }
}
