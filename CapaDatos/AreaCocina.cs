using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datAreaCocina
    {
        private static readonly datAreaCocina _instancia =
            new datAreaCocina();

        private readonly List<entAreaCocina> areas =
            new List<entAreaCocina>();

        private int correlativo = 0;

        public static datAreaCocina Instancia
        {
            get { return _instancia; }
        }

        private datAreaCocina()
        {
        }

        public entAreaCocina Registrar(entAreaCocina area)
        {
            correlativo++;
            area.idAreaCocina = correlativo;

            areas.Add(area);
            return area;
        }

        public List<entAreaCocina> Listar()
        {
            return areas.OrderBy(x => x.nombre).ToList();
        }
    }
}
