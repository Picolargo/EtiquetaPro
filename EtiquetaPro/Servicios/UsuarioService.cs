using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using EtiquetaPro.Infraestructura;
using Npgsql;
using NpgsqlTypes;

namespace EtiquetaPro.Servicios
{
    /// <summary>
    /// CRUD de public."Usuarios" en la base central Empleados (la misma que usa el login y todos los sistemas).
    /// Las contraseñas se guardan en texto plano, igual que valida el login actual.
    /// </summary>
    public class UsuarioService
    {
        /// <summary>ID_User del administrador que no se puede borrar ni desactivar.</summary>
        public const int IdAdminProtegido = 1;

        /// <summary>También se protege el usuario con este nombre (sin importar mayúsculas).</summary>
        public const string NombreAdminProtegido = "Admin";

        private static readonly string[] NivelesConocidos =
            { "Administrador", "Supervisor", "Almacén", "Calidad", "Jefe de Turno" };

        private readonly DatabaseHelper _db;

        /// <summary>
        /// Si la última operación no pudo sincronizar etiquetapro.usuario_ref, aquí queda el motivo
        /// (null = todo bien). El login vuelve a sincronizar en el siguiente inicio de sesión.
        /// </summary>
        public string AdvertenciaSync { get; private set; }

        public UsuarioService()
        {
            _db = new DatabaseHelper(ConnectionProvider.CadenaEmpleados());
        }

        private void SincronizarUsuarioRef(int id, string usuario, string noEmpleado, string nivel, bool activo)
        {
            try
            {
                new DatabaseHelper(ConnectionProvider.CadenaEtiquetaPro()).ExecuteScalarInt(
                    "SELECT public.fn_upsert_usuario_ref(@id, @u, @n, @nv, @a)",
                    new[]
                    {
                        new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id },
                        new NpgsqlParameter("@u", NpgsqlDbType.Varchar) { Value = (object)usuario ?? DBNull.Value },
                        new NpgsqlParameter("@n", NpgsqlDbType.Varchar) { Value = (object)noEmpleado ?? DBNull.Value },
                        new NpgsqlParameter("@nv", NpgsqlDbType.Varchar) { Value = (object)nivel ?? DBNull.Value },
                        new NpgsqlParameter("@a", NpgsqlDbType.Boolean) { Value = activo }
                    });
            }
            catch (Exception ex)
            {
                Exception e = ex;
                while (e.InnerException != null) e = e.InnerException;
                AdvertenciaSync = e.Message;
            }
        }

        public static bool EsAdminProtegido(int idUsuario, string usuario)
        {
            return idUsuario == IdAdminProtegido
                || string.Equals((usuario ?? string.Empty).Trim(), NombreAdminProtegido,
                    StringComparison.OrdinalIgnoreCase);
        }

        public DataTable Listar(string texto, bool soloActivos)
        {
            var sql = new StringBuilder(@"
                SELECT ""ID_User"", ""Usuario"", ""No_Empleado"", ""Nivel"", ""Activo""
                FROM public.""Usuarios""
                WHERE 1 = 1");
            var p = new List<NpgsqlParameter>();

            if (soloActivos) sql.Append(@" AND ""Activo"" = true");

            if (!string.IsNullOrWhiteSpace(texto))
            {
                sql.Append(@" AND (""Usuario"" ILIKE @t OR ""No_Empleado"" ILIKE @t OR ""Nivel"" ILIKE @t)");
                string limpio = texto.Trim()
                    .Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
                p.Add(new NpgsqlParameter("@t", NpgsqlDbType.Varchar) { Value = "%" + limpio + "%" });
            }

            sql.Append(@" ORDER BY ""Usuario""");
            return _db.ExecuteSelectQuery(sql.ToString(), p.ToArray());
        }

        /// <summary>Niveles conocidos más los que ya existen en la tabla (Tablero usa otros).</summary>
        public List<string> ObtenerNiveles()
        {
            var lista = new List<string>(NivelesConocidos);
            try
            {
                DataTable dt = _db.ExecuteSelectQuery(
                    @"SELECT DISTINCT ""Nivel"" FROM public.""Usuarios"" WHERE ""Nivel"" IS NOT NULL ORDER BY ""Nivel""");
                foreach (DataRow r in dt.Rows)
                {
                    string n = Convert.ToString(r["Nivel"]).Trim();
                    if (n.Length == 0) continue;
                    bool existe = false;
                    foreach (string x in lista)
                        if (string.Equals(x, n, StringComparison.OrdinalIgnoreCase)) { existe = true; break; }
                    if (!existe) lista.Add(n);
                }
            }
            catch { /* si falla, quedan los niveles conocidos */ }
            return lista;
        }

        /// <summary>True si el usuario o el número de empleado ya los usa otra persona.</summary>
        public bool Duplicado(string usuario, string noEmpleado, int idExcluir)
        {
            int n = _db.ExecuteScalarInt(@"
                SELECT COUNT(1) FROM public.""Usuarios""
                WHERE ""ID_User"" <> @id
                  AND (LOWER(""Usuario"") = LOWER(@u)
                       OR ""No_Empleado"" = @n
                       OR LOWER(""Usuario"") = LOWER(@n)
                       OR ""No_Empleado"" = @u)",
                new[]
                {
                    new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = idExcluir },
                    new NpgsqlParameter("@u", NpgsqlDbType.Varchar) { Value = usuario },
                    new NpgsqlParameter("@n", NpgsqlDbType.Varchar) { Value = noEmpleado }
                });
            return n > 0;
        }

        public int Crear(string usuario, string noEmpleado, string nivel, string password, bool activo)
        {
            AdvertenciaSync = null;
            try
            {
                int idNuevo = _db.ExecuteScalarInt(@"
                    INSERT INTO public.""Usuarios"" (""Usuario"", ""No_Empleado"", ""Nivel"", ""Password"", ""Activo"")
                    VALUES (@u, @n, @nv, @p, @a)
                    RETURNING ""ID_User""",
                    new[]
                    {
                        new NpgsqlParameter("@u", NpgsqlDbType.Varchar) { Value = usuario },
                        new NpgsqlParameter("@n", NpgsqlDbType.Varchar) { Value = noEmpleado },
                        new NpgsqlParameter("@nv", NpgsqlDbType.Varchar) { Value = nivel },
                        new NpgsqlParameter("@p", NpgsqlDbType.Varchar) { Value = password },
                        new NpgsqlParameter("@a", NpgsqlDbType.Boolean) { Value = activo }
                    });
                SincronizarUsuarioRef(idNuevo, usuario, noEmpleado, nivel, activo);
                return idNuevo;
            }
            catch (Exception ex) { throw Traducir(ex); }
        }

        /// <summary>
        /// Actualiza al usuario. passwordNueva vacío = no cambia la contraseña.
        /// Del administrador protegido solo se cambia la contraseña; lo demás se ignora.
        /// </summary>
        public void Actualizar(int id, string usuario, string noEmpleado, string nivel,
            bool activo, string passwordNueva)
        {
            bool cambiaPassword = !string.IsNullOrEmpty(passwordNueva);
            AdvertenciaSync = null;

            try
            {
                if (EsAdminProtegido(id, ObtenerNombre(id)))
                {
                    if (cambiaPassword) CambiarPassword(id, passwordNueva);
                    return;
                }

                var sql = new StringBuilder(@"
                    UPDATE public.""Usuarios""
                       SET ""Usuario"" = @u, ""No_Empleado"" = @n, ""Nivel"" = @nv, ""Activo"" = @a");
                var p = new List<NpgsqlParameter>
                {
                    new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id },
                    new NpgsqlParameter("@u", NpgsqlDbType.Varchar) { Value = usuario },
                    new NpgsqlParameter("@n", NpgsqlDbType.Varchar) { Value = noEmpleado },
                    new NpgsqlParameter("@nv", NpgsqlDbType.Varchar) { Value = nivel },
                    new NpgsqlParameter("@a", NpgsqlDbType.Boolean) { Value = activo }
                };
                if (cambiaPassword)
                {
                    sql.Append(@", ""Password"" = @p");
                    p.Add(new NpgsqlParameter("@p", NpgsqlDbType.Varchar) { Value = passwordNueva });
                }
                sql.Append(@" WHERE ""ID_User"" = @id");

                _db.ExecuteNonQuery(sql.ToString(), p.ToArray());
                SincronizarUsuarioRef(id, usuario, noEmpleado, nivel, activo);
            }
            catch (Exception ex) { throw Traducir(ex); }
        }

        /// <summary>Activa o desactiva a un usuario (el administrador protegido no se puede desactivar).</summary>
        public void CambiarActivo(int id, bool activo)
        {
            AdvertenciaSync = null;
            try
            {
                DataTable dt = _db.ExecuteSelectQuery(
                    @"SELECT ""Usuario"", ""No_Empleado"", ""Nivel"" FROM public.""Usuarios"" WHERE ""ID_User"" = @id",
                    new[] { new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id } });
                if (dt.Rows.Count == 0) throw new InvalidOperationException("El usuario ya no existe.");

                string usuario = Convert.ToString(dt.Rows[0]["Usuario"]);
                if (!activo && EsAdminProtegido(id, usuario))
                    throw new InvalidOperationException("El usuario administrador no se puede desactivar.");

                _db.ExecuteNonQuery(
                    @"UPDATE public.""Usuarios"" SET ""Activo"" = @a WHERE ""ID_User"" = @id",
                    new[]
                    {
                        new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id },
                        new NpgsqlParameter("@a", NpgsqlDbType.Boolean) { Value = activo }
                    });

                SincronizarUsuarioRef(id, usuario,
                    Convert.ToString(dt.Rows[0]["No_Empleado"]), Convert.ToString(dt.Rows[0]["Nivel"]), activo);
            }
            catch (Exception ex) { throw Traducir(ex); }
        }

        public void CambiarPassword(int id, string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new InvalidOperationException("La contraseña no puede estar vacía.");
            try
            {
                _db.ExecuteNonQuery(
                    @"UPDATE public.""Usuarios"" SET ""Password"" = @p WHERE ""ID_User"" = @id",
                    new[]
                    {
                        new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id },
                        new NpgsqlParameter("@p", NpgsqlDbType.Varchar) { Value = password }
                    });
            }
            catch (Exception ex) { throw Traducir(ex); }
        }

        public void Eliminar(int id)
        {
            if (EsAdminProtegido(id, ObtenerNombre(id)))
                throw new InvalidOperationException(
                    "El usuario administrador no se puede eliminar; solo se puede cambiar su contraseña.");
            try
            {
                _db.ExecuteNonQuery(
                    @"DELETE FROM public.""Usuarios"" WHERE ""ID_User"" = @id",
                    new[] { new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id } });
            }
            catch (Exception ex) { throw Traducir(ex); }
        }

        private string ObtenerNombre(int id)
        {
            DataTable dt = _db.ExecuteSelectQuery(
                @"SELECT ""Usuario"" FROM public.""Usuarios"" WHERE ""ID_User"" = @id",
                new[] { new NpgsqlParameter("@id", NpgsqlDbType.Integer) { Value = id } });
            return dt.Rows.Count == 0 ? string.Empty : Convert.ToString(dt.Rows[0][0]);
        }

        private static Exception Traducir(Exception ex)
        {
            Exception e = ex;
            while (e != null)
            {
                var pg = e as PostgresException;
                if (pg != null)
                {
                    if (pg.SqlState == "23503")
                        return new InvalidOperationException(
                            "El usuario tiene registros asociados y no se puede eliminar. " +
                            "Desactívalo en su lugar.");
                    if (pg.SqlState == "23505")
                        return new InvalidOperationException("Ya existe un usuario con ese nombre o número de empleado.");
                    if (pg.SqlState == "23502")
                        return new InvalidOperationException(
                            "Falta un dato obligatorio de la tabla Usuarios: " + pg.MessageText);
                    return new InvalidOperationException(pg.MessageText);
                }
                e = e.InnerException;
            }
            return ex;
        }
    }
}
