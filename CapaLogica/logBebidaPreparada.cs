using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaLogica
{
    public class logBebidaPreparada
    {
        private static readonly logBebidaPreparada _instancia =
            new logBebidaPreparada();

        public static logBebidaPreparada Instancia
        {
            get { return _instancia; }
        }

        private logBebidaPreparada()
        {
        }

        public entPresentacionBebida RegistrarPresentacion(
            string nombre,
            decimal volumenMl)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Ingrese el nombre de la presentación.");

            if (volumenMl <= 0)
                throw new Exception("El volumen debe ser mayor a cero.");

            bool existe = datBebidaPreparada.Instancia
                .ListarPresentaciones()
                .Any(x => x.nombre.Equals(
                    nombre.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
                throw new Exception("Esa presentación ya existe.");

            return datBebidaPreparada.Instancia.RegistrarPresentacion(
                new entPresentacionBebida
                {
                    nombre = nombre.Trim(),
                    volumenMl = volumenMl,
                    activa = true
                });
        }

        public entBebidaPreparada VincularBebida(
            int idProductoCarta,
            int idPreparacion)
        {
            entProductoCarta producto = datProductoCarta.Instancia
                .ObtenerPorId(idProductoCarta);

            if (producto == null ||
                producto.areaDestino != entAreaDestino.Bebidas)
            {
                throw new Exception(
                    "Seleccione un producto de la carta destinado a bebidas.");
            }

            entPreparacion preparacion = datPreparacion.Instancia
                .ObtenerPorId(idPreparacion);

            if (preparacion == null || !preparacion.activa)
                throw new Exception(
                    "La preparación no existe o está inactiva.");

            if (!preparacion.unidadMedida.Equals(
                "ml", StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "La preparación de la bebida debe estar registrada en ml.");
            }

            bool existe = datBebidaPreparada.Instancia.ListarBebidas()
                .Any(x => x.idProductoCarta == idProductoCarta);

            if (existe)
                throw new Exception(
                    "El producto ya está vinculado a una preparación.");

            return datBebidaPreparada.Instancia.RegistrarBebida(
                new entBebidaPreparada
                {
                    idProductoCarta = idProductoCarta,
                    idPreparacion = idPreparacion
                });
        }

        public entPrecioPresentacionBebida RegistrarPrecio(
            int idBebidaPreparada,
            int idPresentacionBebida,
            decimal precio)
        {
            if (precio <= 0)
                throw new Exception("El precio debe ser mayor a cero.");

            bool bebidaExiste = datBebidaPreparada.Instancia.ListarBebidas()
                .Any(x => x.idBebidaPreparada == idBebidaPreparada);

            if (!bebidaExiste)
                throw new Exception("La bebida preparada no existe.");

            bool presentacionExiste = datBebidaPreparada.Instancia
                .ListarPresentaciones()
                .Any(x => x.idPresentacionBebida == idPresentacionBebida
                          && x.activa);

            if (!presentacionExiste)
                throw new Exception(
                    "La presentación no existe o está inactiva.");

            bool precioExiste = datBebidaPreparada.Instancia.ListarPrecios()
                .Any(x => x.idBebidaPreparada == idBebidaPreparada
                          && x.idPresentacionBebida == idPresentacionBebida
                          && x.activa);

            if (precioExiste)
                throw new Exception(
                    "La bebida ya tiene un precio para esa presentación.");

            return datBebidaPreparada.Instancia.RegistrarPrecio(
                new entPrecioPresentacionBebida
                {
                    idBebidaPreparada = idBebidaPreparada,
                    idPresentacionBebida = idPresentacionBebida,
                    precio = precio,
                    activa = true
                });
        }

        public List<entPresentacionBebida> ListarPresentaciones()
        {
            return datBebidaPreparada.Instancia.ListarPresentaciones();
        }

        public List<entBebidaPreparada> ListarBebidas()
        {
            return datBebidaPreparada.Instancia.ListarBebidas();
        }

        public List<entPrecioPresentacionBebida> ListarPrecios()
        {
            return datBebidaPreparada.Instancia.ListarPrecios();
        }
    }
}