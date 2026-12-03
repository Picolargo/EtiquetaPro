using System;
using System.Configuration;
using Npgsql;

namespace EtiquetaPro.Infraestructura
{
    /// <summary>
    /// Provee la cadena de conexión a PostgreSQL desde Properties.Settings.Default.
    /// No hardcodea credenciales. Lee Servidor/Usuario/Contrasena y arma la cadena.
    /// </summary>
    public static class ConnectionProvider
    {
        public const int PuertoPorDefecto = 5433;
        public const string BaseEtiquetaPro = "etiquetapro";
        public const string BaseReporteo = "Reporteo";
        /// <summary>Base central de usuarios compartida por todos los sistemas.</summary>
        public const string BaseEmpleados = "Empleados";

        public static bool TieneConfiguracion()
        {
            string servidor = Leer("Servidor");
            string usuario = Leer("Usuario");
            string contrasena = Leer("Contrasena");
            return !string.IsNullOrWhiteSpace(servidor)
                && !string.IsNullOrWhiteSpace(usuario)
                && !string.IsNullOrWhiteSpace(contrasena);
        }

        /// <summary>Cadena hacia la base etiquetapro.</summary>
        public static string CadenaEtiquetaPro()
        {
            return Construir(BaseEtiquetaPro);
        }

        /// <summary>Cadena hacia la base Reporteo.</summary>
        public static string CadenaReporteo()
        {
            return Construir(BaseReporteo);
        }

        /// <summary>Cadena hacia la base Empleados (tabla central de usuarios).</summary>
        public static string CadenaEmpleados()
        {
            return Construir(BaseEmpleados);
        }

        /// <summary>Cadena hacia una base arbitraria en la misma instancia.</summary>
        public static string Construir(string baseDatos)
        {
            if (string.IsNullOrWhiteSpace(baseDatos))
                throw new ArgumentException("baseDatos vacío", nameof(baseDatos));

            string servidor = Leer("Servidor");
            string usuario = Leer("Usuario");
            string contrasena = Leer("Contrasena");

            if (string.IsNullOrWhiteSpace(servidor))
                throw new InvalidOperationException("Falta Properties.Settings.Default.Servidor.");
            if (string.IsNullOrWhiteSpace(usuario))
                throw new InvalidOperationException("Falta Properties.Settings.Default.Usuario.");
            if (contrasena == null)
                contrasena = string.Empty; // permitido si el servidor usa trust

            var b = new NpgsqlConnectionStringBuilder
            {
                Host = servidor,
                Port = PuertoPorDefecto,
                Username = usuario,
                Password = contrasena,
                Database = baseDatos,
                Timeout = 15,
                CommandTimeout = 60,
                Pooling = true,
                ApplicationName = "EtiquetaPro"
            };
            return b.ConnectionString;
        }

        private static string Leer(string nombre)
        {
            try
            {
                // Properties.Settings.Default accesible desde cualquier namespace EtiquetaPro.*
                object v = Properties.Settings.Default[nombre];
                return v == null ? null : Convert.ToString(v);
            }
            catch (SettingsPropertyNotFoundException)
            {
                return null;
            }
        }
    }
}