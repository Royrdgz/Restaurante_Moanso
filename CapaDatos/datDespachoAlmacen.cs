using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datDespachoAlmacen
    {
        private static readonly datDespachoAlmacen _instancia =
            new datDespachoAlmacen();

        private readonly List<entDespachoAlmacen> despachos =
            new List<entDespachoAlmacen>();

        private int correlativoDespacho = 0;
        private int correlativoDetalle = 0;

        public static datDespachoAlmacen Instancia
        {
            get { return _instancia; }
        }

        private datDespachoAlmacen()
        {
        }

        public entDespachoAlmacen Registrar(entDespachoAlmacen despacho)
        {
            correlativoDespacho++;
            despacho.idDespachoAlmacen = correlativoDespacho;

            foreach (entDetalleDespachoAlmacen detalle in despacho.detalles)
            {
                correlativoDetalle++;
                detalle.idDetalleDespachoAlmacen = correlativoDetalle;
                detalle.idDespachoAlmacen = despacho.idDespachoAlmacen;
            }

            despachos.Add(despacho);
            return despacho;
        }

        public List<entDespachoAlmacen> Listar()
        {
            return despachos
                .OrderBy(x => x.fechaHoraRegistro)
                .ToList();
        }
    }
}
