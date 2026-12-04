using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datBebidaPreparada
    {
        private static readonly datBebidaPreparada _instancia =
            new datBebidaPreparada();

        private readonly List<entPresentacionBebida> presentaciones =
            new List<entPresentacionBebida>();

        private readonly List<entBebidaPreparada> bebidas =
            new List<entBebidaPreparada>();

        private readonly List<entPrecioPresentacionBebida> precios =
            new List<entPrecioPresentacionBebida>();

        private int correlativoPresentacion = 0;
        private int correlativoBebida = 0;
        private int correlativoPrecio = 0;

        public static datBebidaPreparada Instancia
        {
            get { return _instancia; }
        }

        private datBebidaPreparada()
        {
        }

        public entPresentacionBebida RegistrarPresentacion(
            entPresentacionBebida presentacion)
        {
            correlativoPresentacion++;
            presentacion.idPresentacionBebida = correlativoPresentacion;
            presentaciones.Add(presentacion);
            return presentacion;
        }

        public entBebidaPreparada RegistrarBebida(
            entBebidaPreparada bebida)
        {
            correlativoBebida++;
            bebida.idBebidaPreparada = correlativoBebida;
            bebidas.Add(bebida);
            return bebida;
        }

        public entPrecioPresentacionBebida RegistrarPrecio(
            entPrecioPresentacionBebida precio)
        {
            correlativoPrecio++;
            precio.idPrecioPresentacionBebida = correlativoPrecio;
            precios.Add(precio);
            return precio;
        }

        public List<entPresentacionBebida> ListarPresentaciones()
        {
            return presentaciones.ToList();
        }

        public List<entBebidaPreparada> ListarBebidas()
        {
            return bebidas.ToList();
        }

        public List<entPrecioPresentacionBebida> ListarPrecios()
        {
            return precios.ToList();
        }
    }
}
