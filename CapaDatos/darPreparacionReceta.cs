using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datPreparacionReceta
    {
        private static readonly datPreparacionReceta _instancia =
            new datPreparacionReceta();

        private readonly List<entPreparacionReceta> preparaciones =
            new List<entPreparacionReceta>();

        private int correlativo = 0;

        public static datPreparacionReceta Instancia
        {
            get { return _instancia; }
        }

        private datPreparacionReceta()
        {
        }

        public entPreparacionReceta Registrar(
            entPreparacionReceta preparacionReceta)
        {
            correlativo++;
            preparacionReceta.idPreparacionReceta = correlativo;

            preparaciones.Add(preparacionReceta);
            return preparacionReceta;
        }

        public List<entPreparacionReceta> ListarPorReceta(int idReceta)
        {
            return preparaciones
                .Where(x => x.idReceta == idReceta)
                .ToList();
        }
    }
}
