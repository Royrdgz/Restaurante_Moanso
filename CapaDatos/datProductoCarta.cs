using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datProductoCarta
    {
        private static readonly datProductoCarta _instancia =
            new datProductoCarta();

        private readonly List<entProductoCarta> productos =
            new List<entProductoCarta>();

        private int correlativo = 0;

        public static datProductoCarta Instancia
        {
            get { return _instancia; }
        }

        private datProductoCarta()
        {
        }

        public entProductoCarta Registrar(entProductoCarta producto)
        {
            correlativo++;
            producto.idProductoCarta = correlativo;

            productos.Add(producto);
            return producto;
        }

        public List<entProductoCarta> Listar()
        {
            return productos.OrderBy(x => x.nombre).ToList();
        }

        public entProductoCarta ObtenerPorId(int idProductoCarta)
        {
            return productos.FirstOrDefault(
                x => x.idProductoCarta == idProductoCarta);
        }
    }
}
