using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datPago
    {
        private static readonly datPago _instancia = new datPago();

        private readonly List<entPago> pagos = new List<entPago>();
        private int correlativo = 0;

        public static datPago Instancia
        {
            get { return _instancia; }
        }

        private datPago()
        {
        }

        public entPago Registrar(entPago pago)
        {
            correlativo++;
            pago.idPago = correlativo;

            pagos.Add(pago);
            return pago;
        }

        public entPago ObtenerPorAsignacion(int idAsignacionMesa)
        {
            return pagos.FirstOrDefault(
                x => x.idAsignacionMesa == idAsignacionMesa);
        }

        public List<entPago> Listar()
        {
            return pagos.ToList();
        }
    }
}