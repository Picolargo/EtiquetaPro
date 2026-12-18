using System;
using System.Drawing;
using Npgsql;
using NpgsqlTypes;

namespace EtiquetaPro
{
    /// <summary>
    /// Campo Semáforo de la etiqueta: solo aplica cuando la OP está marcada
    /// en el catálogo <c>public.cat_op_semaforo</c> (requiere_semaforo = true).
    /// Valores posibles: "Verde" o "Rojo". Cuando la OP no lo requiere se
    /// guarda NULL y el campo ni se muestra en captura/corrección ni en la
    /// etiqueta impresa.
    /// </summary>
    public static class CampoSemaforo
    {
        public const string Verde = "Verde";
        public const string Rojo = "Rojo";

        /// <summary>Normaliza lo que escribió/seleccionó el usuario a "Verde"/"Rojo", o null si no es ninguno de los dos.</summary>
        public static string Normalizar(string texto)
        {
            string t = (texto ?? string.Empty).Trim();
            if (string.Equals(t, Verde, StringComparison.OrdinalIgnoreCase)) return Verde;
            if (string.Equals(t, Rojo, StringComparison.OrdinalIgnoreCase)) return Rojo;
            return null;
        }

        /// <summary>Convierte el valor de una columna (puede ser DBNull o null) a "Verde"/"Rojo", o "" si no aplica.</summary>
        public static string DesdeBd(object valorBd)
        {
            if (valorBd == null || valorBd == DBNull.Value) return string.Empty;
            return Normalizar(Convert.ToString(valorBd)) ?? string.Empty;
        }

        /// <summary>Color de fondo del campo según el semáforo (para la etiqueta y para el combo).</summary>
        public static Color ColorPara(string semaforo)
        {
            string v = Normalizar(semaforo);
            if (v == Verde) return Color.ForestGreen;
            if (v == Rojo) return Color.Firebrick;
            return Color.White;
        }

        /// <summary>
        /// ¿La OP requiere el campo Semáforo? Consulta el catálogo de la BD
        /// etiquetapro. Si la OP no está en el catálogo, no lo requiere.
        /// </summary>
        public static bool OpRequiereSemaforo(string opCodigo)
        {
            string op = (opCodigo ?? string.Empty).Trim().ToUpperInvariant();
            if (op.Length == 0) return false;

            const string consulta = @"
                SELECT COALESCE(requiere_semaforo, false)
                FROM public.cat_op_semaforo
                WHERE UPPER(op_codigo) = @op
                LIMIT 1;";

            using (var conexion = new NpgsqlConnection(
                EtiquetaPro.Infraestructura.ConnectionProvider.CadenaEtiquetaPro()))
            using (var comando = new NpgsqlCommand(consulta, conexion))
            {
                comando.CommandTimeout = 15;
                comando.Parameters.Add(
                    "@op", NpgsqlDbType.Varchar).Value = op;

                conexion.Open();
                object resultado = comando.ExecuteScalar();
                return resultado != null && resultado != DBNull.Value
                    && Convert.ToBoolean(resultado);
            }
        }

        /// <summary>
        /// Valida el semáforo capturado para la OP indicada (al guardar).
        /// Si la OP lo requiere, el valor debe ser Verde o Rojo; si no lo
        /// requiere, el valor guardado siempre es null.
        /// Devuelve false y deja el motivo en <paramref name="mensaje"/> cuando falta.
        /// </summary>
        public static bool ValidarParaOp(
            string opCodigo,
            string semaforoCapturado,
            out string semaforoNormalizado,
            out bool requiereSemaforo,
            out string mensaje)
        {
            semaforoNormalizado = null;
            mensaje = string.Empty;
            requiereSemaforo = OpRequiereSemaforo(opCodigo);

            if (!requiereSemaforo)
                return true;

            semaforoNormalizado = Normalizar(semaforoCapturado);
            if (semaforoNormalizado != null)
                return true;

            mensaje =
                "La OP " + (opCodigo ?? string.Empty).Trim().ToUpperInvariant() +
                " requiere el campo Semáforo.\n\n" +
                "Selecciona \"Verde\" o \"Rojo\" antes de guardar.";
            return false;
        }
    }
}
