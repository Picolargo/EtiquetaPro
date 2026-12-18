using System;
using System.Text.RegularExpressions;
using Npgsql;
using NpgsqlTypes;

namespace EtiquetaPro.Infraestructura
{
    public static class ValidadorLote
    {
        private static readonly Regex FormatoGeneral = new Regex(
            @"\ALOT(?<anio>[0-9]{2})(?<dia>[0-9]{3})" +
            @"(?<consecutivo>[0-9]{2})(?<clave>[0-9]{3})\z");

        private static readonly Regex FormatoDeshidratado = new Regex(
            @"\A(?<proveedor>[A-Z]{4})(?<anio>[0-9]{2})" +
            @"(?<dia>[0-9]{3})/(?<consecutivo>[0-9]{2,3})" +
            @"(?<clave>[A-Z]{3,4})\z");

        public static bool Validar(
            string texto,
            out string loteNormalizado,
            out string mensaje)
        {
            loteNormalizado = (texto ?? "").Trim().ToUpperInvariant();
            mensaje = "";

            if (loteNormalizado.Length == 0)
            {
                mensaje = "Debes escribir el lote.";
                return false;
            }

            Match coincidencia = FormatoGeneral.Match(loteNormalizado);
            bool esDeshidratado = false;

            if (!coincidencia.Success)
            {
                coincidencia = FormatoDeshidratado.Match(loteNormalizado);
                esDeshidratado = coincidencia.Success;
            }

            if (!coincidencia.Success)
            {
                mensaje =
                    "El lote no tiene un formato válido.\n\n" +
                    "Producto terminado general:\n" +
                    "LOT + año (2) + día juliano (3) + " +
                    "consecutivo (2) + clave (3 números).\n" +
                    "Ejemplo: LOT2632817130\n\n" +
                    "Producto deshidratado:\n" +
                    "Proveedor (4 letras) + año (2) + " +
                    "día juliano (3) + / + consecutivo (2 o 3) + " +
                    "clave (3 o 4 letras).\n" +
                    "Ejemplo: OSER26335/21CUES o OSER26335/211CUES\n\n" +
                    "No uses espacios dentro del lote.";

                return false;
            }

            int anio = 2000 + int.Parse(
                coincidencia.Groups["anio"].Value);

            int diaJuliano = int.Parse(
                coincidencia.Groups["dia"].Value);

            int maximoDias = DateTime.IsLeapYear(anio) ? 366 : 365;

            if (diaJuliano < 1 || diaJuliano > maximoDias)
            {
                mensaje =
                    "El día juliano del lote no es válido.\n\n" +
                    "Para el año " + anio +
                    " debe estar entre 001 y " + maximoDias + ".";

                return false;
            }

            // El formato general utiliza una clave numérica.
            // El catálogo solicitado aplica al segundo formato.
            if (!esDeshidratado)
                return true;

            string clave = coincidencia.Groups["clave"].Value;

            const string consulta = @"
                SELECT EXISTS
                (
                    SELECT 1
                    FROM public.cat_claves_producto_lote
                    WHERE clave = @clave
                      AND activo = true
                );";

            using (var conexion = new NpgsqlConnection(
                ConnectionProvider.CadenaEtiquetaPro()))
            using (var comando = new NpgsqlCommand(consulta, conexion))
            {
                comando.CommandTimeout = 15;

                comando.Parameters.Add(
                    "@clave",
                    NpgsqlDbType.Varchar).Value = clave;

                conexion.Open();

                bool existe = Convert.ToBoolean(comando.ExecuteScalar());

                if (!existe)
                {
                    mensaje =
                        "La clave de producto \"" + clave +
                        "\" no existe o está inactiva en el catálogo.\n\n" +
                        "Verifica la parte final del lote.";

                    return false;
                }
            }

            return true;
        }
    }
}