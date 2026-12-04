using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidad;

namespace CapaDatos
{
    // Adaptador preparado para los procedimientos existentes. No reemplaza
    // todavía las listas del prototipo ni conecta los formularios por sí solo.
    public sealed class SqlColaMesas
    {
        private static SqlCommand Comando(SqlConnection conexion, string procedimiento)
        {
            return new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
        }

        private static entMesa LeerMesa(SqlDataReader lector)
        {
            return new entMesa
            {
                idMesa = Convert.ToInt32(lector["idMesa"]),
                codigoMesa = Convert.ToString(lector["codigoMesa"]),
                capacidad = Convert.ToInt32(lector["capacidad"]),
                estMesa = Convert.ToBoolean(lector["estMesa"]),
                estadoMesa = (entEstadoMesa)Convert.ToInt32(lector["estadoMesa"])
            };
        }

        private static entTicketEspera LeerTicket(SqlDataReader lector)
        {
            return new entTicketEspera
            {
                idTicketEspera = Convert.ToInt32(lector["idTicketEspera"]),
                idCliente = lector["idCliente"] == DBNull.Value ? (int?)null : Convert.ToInt32(lector["idCliente"]),
                numeroTicket = Convert.ToString(lector["numeroTicket"]),
                nombreCliente = Convert.ToString(lector["nombreCliente"]),
                cantidadPersonas = Convert.ToInt32(lector["cantidadPersonas"]),
                fechaHoraRegistro = Convert.ToDateTime(lector["fechaHoraRegistro"]),
                fechaHoraLlamado = lector["fechaHoraLlamado"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(lector["fechaHoraLlamado"]),
                fechaHoraSalida = lector["fechaHoraSalida"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(lector["fechaHoraSalida"]),
                estadoTicket = (entEstadoTicket)Convert.ToInt32(lector["estadoTicket"])
            };
        }

        public List<entMesa> ListarMesas()
        {
            var resultado = new List<entMesa>();
            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spMesaListar"))
            {
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                    while (lector.Read()) resultado.Add(LeerMesa(lector));
            }
            return resultado;
        }

        public entMesa RegistrarMesa(entMesa mesa)
        {
            if (mesa == null) throw new ArgumentNullException("mesa");
            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spMesaRegistrar"))
            {
                comando.Parameters.Add("@codigoMesa", SqlDbType.NVarChar, 20).Value = mesa.codigoMesa;
                comando.Parameters.Add("@capacidad", SqlDbType.Int).Value = mesa.capacidad;
                comando.Parameters.Add("@estMesa", SqlDbType.Bit).Value = mesa.estMesa;
                comando.Parameters.Add("@estadoMesa", SqlDbType.Int).Value = (int)mesa.estadoMesa;
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    if (!lector.Read()) throw new InvalidOperationException("El registro de mesa no devolvió datos.");
                    return LeerMesa(lector);
                }
            }
        }

        public entTicketEspera RegistrarTicket(string nombreCliente, int personas, int? idCliente)
        {
            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spTicketRegistrar"))
            {
                comando.Parameters.Add("@nombreCliente", SqlDbType.NVarChar, 100).Value = (object)nombreCliente ?? DBNull.Value;
                comando.Parameters.Add("@cantidadPersonas", SqlDbType.Int).Value = personas;
                comando.Parameters.Add("@idCliente", SqlDbType.Int).Value = (object)idCliente ?? DBNull.Value;
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    if (!lector.Read()) throw new InvalidOperationException("El registro del ticket no devolvió datos.");
                    return LeerTicket(lector);
                }
            }
        }

        public List<entTicketEspera> ListarTickets()
        {
            var resultado = new List<entTicketEspera>();
            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spTicketListar"))
            {
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                    while (lector.Read()) resultado.Add(LeerTicket(lector));
            }
            return resultado;
        }

        public void CambiarEstadoTicket(int idTicket, entEstadoTicket estado)
        {
            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spTicketCambiarEstado"))
            {
                comando.Parameters.Add("@idTicketEspera", SqlDbType.Int).Value = idTicket;
                comando.Parameters.Add("@nuevoEstado", SqlDbType.Int).Value = (int)estado;
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public int AsignarMesas(int idTicket, IEnumerable<int> idsMesas)
        {
            if (idsMesas == null) throw new ArgumentNullException("idsMesas");
            var tabla = new DataTable();
            tabla.Columns.Add("MesaID", typeof(int));
            var unicas = new HashSet<int>();
            foreach (int id in idsMesas)
                if (unicas.Add(id)) tabla.Rows.Add(id);

            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spAsignarMesas"))
            {
                comando.Parameters.Add("@idTicketEspera", SqlDbType.Int).Value = idTicket;
                var parametro = comando.Parameters.Add("@mesas", SqlDbType.Structured);
                parametro.TypeName = "dbo.TipoListaMesas";
                parametro.Value = tabla;
                conexion.Open();
                object id = comando.ExecuteScalar();
                if (id == null || id == DBNull.Value)
                    throw new InvalidOperationException("La asignación no devolvió un identificador.");
                return Convert.ToInt32(id);
            }
        }

        public List<entAsignacionMesa> ListarAsignacionesActivas()
        {
            var resultado = new List<entAsignacionMesa>();
            var porId = new Dictionary<int, entAsignacionMesa>();
            using (var conexion = ConexionRestaurante.Instancia.Conectar())
            using (var comando = Comando(conexion, "dbo.spAsignacionListar"))
            {
                comando.Parameters.Add("@idAsignacionMesa", SqlDbType.Int).Value = DBNull.Value;
                comando.Parameters.Add("@soloActivas", SqlDbType.Bit).Value = true;
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        var asignacion = new entAsignacionMesa
                        {
                            idAsignacionMesa = Convert.ToInt32(lector["idAsignacionMesa"]),
                            idTicketEspera = Convert.ToInt32(lector["idTicketEspera"]),
                            fechaHoraAsignacion = Convert.ToDateTime(lector["fechaHoraAsignacion"]),
                            activa = Convert.ToBoolean(lector["activa"])
                        };
                        resultado.Add(asignacion);
                        porId.Add(asignacion.idAsignacionMesa, asignacion);
                    }
                    if (!lector.NextResult())
                        throw new InvalidOperationException("Falta el resultado de mesas de la asignación.");
                    while (lector.Read())
                    {
                        int id = Convert.ToInt32(lector["idAsignacionMesa"]);
                        entAsignacionMesa asignacion;
                        if (!porId.TryGetValue(id, out asignacion) || lector["idMesa"] == DBNull.Value)
                            throw new InvalidOperationException("Se encontró un detalle de asignación inválido.");
                        asignacion.idsMesas.Add(Convert.ToInt32(lector["idMesa"]));
                    }
                }
            }
            return resultado;
        }
    }
}
