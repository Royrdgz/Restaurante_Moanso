using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datCliente
    {
        private static readonly datCliente _instancia = new datCliente();
        private readonly List<entCliente> listaClientes = new List<entCliente>();

        public static datCliente Instancia
        {
            get { return _instancia; }
        }

        public List<entCliente> ListarCliente()
        {
            return listaClientes.ToList();
        }
    }
}
