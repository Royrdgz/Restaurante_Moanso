using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class datProduccion
    {
        private static readonly datProduccion _instancia =
            new datProduccion();

        private readonly List<entProduccion> producciones =
            new List<entProduccion>();

        private readonly List<entConsumoProduccion> consumos =
            new List<entConsumoProduccion>();

        private int correlativoProduccion = 0;
        private int correlativoConsumo = 0;

        public static datProduccion Instancia
        {
            get { return _instancia; }
        }

        private datProduccion()
        {
        }

        public entProduccion Registrar(
            entProduccion produccion,
            List<entConsumoProduccion> detallesConsumo)
        {
            correlativoProduccion++;
            produccion.idProduccion = correlativoProduccion;

            foreach (entConsumoProduccion consumo in detallesConsumo)
            {
                correlativoConsumo++;
                consumo.idConsumoProduccion = correlativoConsumo;
                consumo.idProduccion = produccion.idProduccion;
                consumos.Add(consumo);
            }

            producciones.Add(produccion);
            return produccion;
        }

        public List<entProduccion> Listar()
        {
            return producciones
                .OrderBy(x => x.fechaHoraRegistro)
                .ToList();
        }

        public List<entConsumoProduccion> ListarConsumos(int idProduccion)
        {
            return consumos
                .Where(x => x.idProduccion == idProduccion)
                .ToList();
        }
    }
}
