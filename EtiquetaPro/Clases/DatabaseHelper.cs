using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro
{
    class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Constructor que usa la cadena de conexión por defecto a etiquetapro.
        /// </summary>
        public DatabaseHelper()
        {
            this.connectionString = ConnectionProvider.CadenaEtiquetaPro();
        }

        public string ConnectionString => connectionString;

        // ==========================================
        // MÉTODOS DE VALIDACIÓN Y CONEXIÓN
        // ==========================================

        public bool TestConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private bool IsNetworkError(Exception ex)
        {
            string errorMessage = ex.Message.ToLower();
            return errorMessage.Contains("network") ||
                   errorMessage.Contains("connection") ||
                   errorMessage.Contains("timeout") ||
                   errorMessage.Contains("host") ||
                   errorMessage.Contains("unable to connect") ||
                   errorMessage.Contains("no such host") ||
                   errorMessage.Contains("connection refused");
        }

        // ==========================================
        // MÉTODOS DEL LOGIN (Se mantienen para no romper login.cs)
        // ==========================================

        public int ValidateUserWithStatus(string identificador, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            string queryCheckUser = @"SELECT ""Activo"" FROM public.""Usuarios"" 
                                      WHERE (""Usuario"" ILIKE @identificador OR ""No_Empleado"" = @identificador)";

            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@identificador", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = identificador }
            };

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    using (var command = new NpgsqlCommand(queryCheckUser, connection))
                    {
                        command.Parameters.AddRange(parameters);
                        object result = command.ExecuteScalar();

                        if (result == null) return -1; // Usuario no existe
                        bool activo = Convert.ToBoolean(result);
                        if (!activo) return -2; // Usuario desactivado
                    }

                    string queryValidate = @"SELECT COUNT(1) FROM public.""Usuarios"" 
                                             WHERE (""Usuario"" ILIKE @identificador OR ""No_Empleado"" = @identificador) 
                                             AND ""Password"" = @password AND ""Activo"" = true";

                    using (var command = new NpgsqlCommand(queryValidate, connection))
                    {
                        command.Parameters.AddRange(new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@identificador", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = identificador },
                            new NpgsqlParameter("@password", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = password }
                        });

                        object result = command.ExecuteScalar();
                        int count = result != null ? Convert.ToInt32(result) : 0;

                        return count > 0 ? 1 : 0; // 1 = ok, 0 = pass mala
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = IsNetworkError(ex) ? "CONNECTION_ERROR" : ex.Message;
                return -3; // Error
            }
        }

        public DataRow GetUserInfo(string identificador, out string errorMessage)
        {
            errorMessage = string.Empty;
            string query = @"SELECT ""ID_User"", ""Usuario"", ""No_Empleado"", ""Nivel"" FROM public.""Usuarios"" 
                             WHERE ""Usuario"" ILIKE @identificador OR ""No_Empleado"" = @identificador";

            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@identificador", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = identificador }
            };

            try
            {
                using (var connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddRange(parameters);
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable.Rows.Count > 0 ? dataTable.Rows[0] : null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = IsNetworkError(ex) ? "CONNECTION_ERROR" : ex.Message;
                return null;
            }
        }

        // ==========================================
        // MÉTODOS GENÉRICOS (Limpios, sin MessageBox)
        // ==========================================

        public DataTable ExecuteSelectQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null) command.Parameters.AddRange(parameters);
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Lanza la excepción para que la capa superior (UI) decida qué mostrar
                    throw new Exception("Error al ejecutar consulta en la base de datos.", ex);
                }
            }
        }

        public int ExecuteScalarInt(string query, NpgsqlParameter[] parameters = null)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null) command.Parameters.AddRange(parameters);
                        object result = command.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al ejecutar operación escalar en la base de datos.", ex);
                }
            }
        }

        public int ExecuteNonQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null) command.Parameters.AddRange(parameters);
                        return command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al ejecutar operación de escritura en la base de datos.", ex);
                }
            }
        }

        // Método de utilidad para Telerik/MetroGrid
        public void LoadDataIntoDataGridView(string query, DataGridView dataGridView, NpgsqlParameter[] parameters = null)
        {
            var dt = ExecuteSelectQuery(query, parameters);
            if (dt != null) dataGridView.DataSource = dt;
        }

        public void LoadDataIntoComboBox(string query, ComboBox comboBox, string displayMember, string valueMember, NpgsqlParameter[] parameters = null)
        {
            var dataTable = ExecuteSelectQuery(query, parameters);
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                comboBox.DataSource = dataTable;
                comboBox.DisplayMember = displayMember;
                comboBox.ValueMember = valueMember;
                comboBox.SelectedIndex = -1;
            }
            else
            {
                comboBox.DataSource = null;
                comboBox.Items.Clear();
            }
        }

        // ==========================================
        // MÉTODOS DE TRAZABILIDAD Y EVIDENCIAS (Usando now() en lugar de DateTime.Now)
        // ==========================================

        public int RegistrarTrazabilidadEdicion(int idFicha, int idUsuario, string usuario, string nivel)
        {
            string query = @"INSERT INTO public.""Trazabilidad_Ediciones_Ficha"" 
                            (""ID_Ficha"", ""ID_Usuario"", ""Usuario_Edito"", ""Nivel_Usuario"", ""Fecha_Edicion"")
                            VALUES (@id_ficha, @id_usuario, @usuario, @nivel, now())
                            RETURNING ""ID_Trazabilidad"";";

            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@id_ficha", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idFicha },
                new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuario },
                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = usuario ?? (object)DBNull.Value },
                new NpgsqlParameter("@nivel", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nivel ?? (object)DBNull.Value }
            };

            return ExecuteScalarInt(query, parameters);
        }

        public int RegistrarImagenEvidencia(int idFicha, string nombreArchivo, string rutaCompleta, int numeroImagen, int idUsuario, long tamaño)
        {
            string query = @"INSERT INTO public.""Imagenes_Evidencia"" 
                            (""ID_Ficha"", ""Nombre_Archivo"", ""Ruta_Completa"", ""Numero_Imagen"", 
                             ""Fecha_Subida"", ""ID_Usuario"", ""Tamaño"")
                            VALUES (@id_ficha, @nombre_archivo, @ruta_completa, @numero_imagen, 
                                    now(), @id_usuario, @tamaño)
                            RETURNING ""ID_Imagen"";";

            var parameters = new NpgsqlParameter[]
            {
                new NpgsqlParameter("@id_ficha", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idFicha },
                new NpgsqlParameter("@nombre_archivo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = nombreArchivo },
                new NpgsqlParameter("@ruta_completa", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = rutaCompleta },
                new NpgsqlParameter("@numero_imagen", NpgsqlTypes.NpgsqlDbType.Integer) { Value = numeroImagen },
                new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = idUsuario },
                new NpgsqlParameter("@tamaño", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = tamaño }
            };

            return ExecuteScalarInt(query, parameters);
        }

        // NOTA: Puedes conservar los demás métodos de consulta de imágenes (ObtenerImagenesPorFicha, etc.) 
        // tal como estaban, ya que no usan MessageBox ni DateTime.Now, o pedírmelos y te los adapto.
    }
}