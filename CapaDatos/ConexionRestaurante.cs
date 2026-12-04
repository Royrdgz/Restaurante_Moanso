using System;
using System.Configuration;
using System.Data.SqlClient;

namespace CapaDatos
{
    // Cada llamada devuelve una conexión nueva; el llamador debe liberarla.
    public sealed class ConexionRestaurante
    {
        private static readonly ConexionRestaurante instancia = new ConexionRestaurante();

        public static ConexionRestaurante Instancia
        {
            get { return instancia; }
        }

        private ConexionRestaurante()
        {
        }

        public SqlConnection Conectar()
        {
            ConnectionStringSettings configuracion =
                ConfigurationManager.ConnectionStrings["RestauranteDb"];

            if (configuracion == null || string.IsNullOrWhiteSpace(configuracion.ConnectionString))
                throw new InvalidOperationException("Falta la cadena RestauranteDb en App.config.");

            return new SqlConnection(configuracion.ConnectionString);
        }
    }
}
