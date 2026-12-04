using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datInsumo
    {
        private static readonly datInsumo _instancia = new datInsumo();

        private readonly List<entInsumo> insumos =
            new List<entInsumo>();

        private readonly List<entExistenciaAlmacen> existencias =
            new List<entExistenciaAlmacen>();

        private int correlativo = 0;

        public static datInsumo Instancia
        {
            get { return _instancia; }
        }

        private datInsumo()
        {
        }

        public entInsumo Registrar(
            entInsumo insumo,
            decimal cantidadInicial)
        {
            correlativo++;
            insumo.idInsumo = correlativo;

            insumos.Add(insumo);

            existencias.Add(new entExistenciaAlmacen
            {
                idInsumo = insumo.idInsumo,
                cantidadDisponible = cantidadInicial
            });

            return insumo;
        }

        public List<entInsumo> Listar()
        {
            return insumos.OrderBy(x => x.nombre).ToList();
        }

        public entInsumo ObtenerPorId(int idInsumo)
        {
            return insumos.FirstOrDefault(x => x.idInsumo == idInsumo);
        }

        public entExistenciaAlmacen ObtenerExistencia(int idInsumo)
        {
            return existencias.FirstOrDefault(
                x => x.idInsumo == idInsumo);
        }
    }
}
