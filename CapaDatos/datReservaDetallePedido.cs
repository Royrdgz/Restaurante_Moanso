using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datReservaDetallePedido
    {
        private static readonly datReservaDetallePedido _instancia =
            new datReservaDetallePedido();

        private readonly List<entReservaDetallePedido> reservas =
            new List<entReservaDetallePedido>();

        private int correlativo = 0;

        public static datReservaDetallePedido Instancia
        {
            get { return _instancia; }
        }

        private datReservaDetallePedido()
        {
        }

        public void Registrar(entReservaDetallePedido reserva)
        {
            correlativo++;
            reserva.idReservaDetallePedido = correlativo;
            reservas.Add(reserva);
        }

        public List<entReservaDetallePedido> ListarPorDetalle(int idDetalle)
        {
            return reservas
                .Where(x => x.idDetallePedido == idDetalle)
                .ToList();
        }
    }
}
