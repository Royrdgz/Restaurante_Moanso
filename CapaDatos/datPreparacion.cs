using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datPreparacion
    {
        private static readonly datPreparacion _instancia =
            new datPreparacion();

        private readonly List<entPreparacion> preparaciones =
            new List<entPreparacion>();

        private int correlativo = 0;

        public static datPreparacion Instancia
        {
            get { return _instancia; }
        }

        private datPreparacion()
        {
        }

        public entPreparacion Registrar(entPreparacion preparacion)
        {
            correlativo++;
            preparacion.idPreparacion = correlativo;

            preparaciones.Add(preparacion);
            return preparacion;
        }

        public List<entPreparacion> Listar()
        {
            return preparaciones.OrderBy(x => x.nombre).ToList();
        }

        public entPreparacion ObtenerPorId(int idPreparacion)
        {
            return preparaciones.FirstOrDefault(
                x => x.idPreparacion == idPreparacion);
        }
    }
}
