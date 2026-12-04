using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logExistenciaCocina
    {
        private static readonly logExistenciaCocina _instancia =
            new logExistenciaCocina();

        public static logExistenciaCocina Instancia
        {
            get { return _instancia; }
        }

        private logExistenciaCocina()
        {
        }

        public List<entExistenciaCocina> ListarExistencias()
        {
            return datExistenciaCocina.Instancia.Listar();
        }

        public decimal ConsultarExistencia(int idInsumo)
        {
            entExistenciaCocina existencia =
                datExistenciaCocina.Instancia.ObtenerPorInsumo(idInsumo);

            return existencia == null
                ? 0
                : existencia.cantidadDisponible;
        }
    }
}
