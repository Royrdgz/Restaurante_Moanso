using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datMesa
    {
        private static readonly datMesa _instancia = new datMesa();
        private readonly List<entMesa> listaMesas = new List<entMesa>();
        private int correlativo = 0;

        public static datMesa Instancia
        {
            get { return _instancia; }
        }

        public entMesa Registrar(entMesa mesa)
        {
            correlativo++;
            mesa.idMesa = correlativo;

            listaMesas.Add(mesa);
            return mesa;
        }

        public List<entMesa> Listar()
        {
            return listaMesas
                .OrderBy(x => x.codigoMesa)
                .ToList();
        }

        public entMesa ObtenerPorId(int idMesa)
        {
            return listaMesas.FirstOrDefault(x => x.idMesa == idMesa);
        }

        public bool Actualizar(entMesa mesa)
        {
            entMesa mesaActual = ObtenerPorId(mesa.idMesa);

            if (mesaActual == null)
                return false;

            mesaActual.codigoMesa = mesa.codigoMesa;
            mesaActual.capacidad = mesa.capacidad;
            mesaActual.estMesa = mesa.estMesa;
            mesaActual.estadoMesa = mesa.estadoMesa;

            return true;
        }
    }
}
