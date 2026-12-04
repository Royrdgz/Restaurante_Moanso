using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datPedido
    {
        private static readonly datPedido _instancia = new datPedido();

        private readonly List<entPedido> pedidos =
            new List<entPedido>();

        private int correlativoPedido = 0;
        private int correlativoDetalle = 0;

        public static datPedido Instancia
        {
            get { return _instancia; }
        }

        private datPedido()
        {
        }

        public entPedido Registrar(entPedido pedido)
        {
            correlativoPedido++;
            pedido.idPedido = correlativoPedido;

            foreach (entDetallePedido detalle in pedido.detalle)
            {
                correlativoDetalle++;
                detalle.idDetallePedido = correlativoDetalle;
                detalle.idPedido = pedido.idPedido;
            }

            pedidos.Add(pedido);
            return pedido;
        }

        public List<entPedido> Listar()
        {
            return pedidos.OrderBy(x => x.fechaHoraRegistro).ToList();
        }

        public entPedido ObtenerPorId(int idPedido)
        {
            return pedidos.FirstOrDefault(x => x.idPedido == idPedido);
        }
    }
}
