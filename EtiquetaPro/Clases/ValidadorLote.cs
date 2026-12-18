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

        // Lote por fecha: día (2) + mes (2) + año (2). Ejemplo: 181226 = 18/12/2026.
        private static readonly Regex FormatoFecha = new Regex(
            @"\A(?<dia>[0-9]{2})(?<mes>[0-9]{2})(?<anio>[0-9]{2})\z");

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
            bool esFecha = false;

            if (!coincidencia.Success)
            {
                coincidencia = FormatoDeshidratado.Match(loteNormalizado);
                esDeshidratado = coincidencia.Success;
            }

            if (!coincidencia.Success)
            {
                coincidencia = FormatoFecha.Match(loteNormalizado);
                esFecha = coincidencia.Success;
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
                    "Por fecha (día + mes + año):\n" +
                    "Ejemplo: 181226 (18/12/2026)\n\n" +
                    "No uses espacios dentro del lote.";

                return false;
            }

            // Lote por fecha: debe ser una fecha de calendario real
            // (p. ej. 181226 = 18/12/2026; 290226 no existe porque 2026 no es bisiesto).
            if (esFecha)
            {
                int diaFecha = int.Parse(coincidencia.Groups["dia"].Value);
                int mesFecha = int.Parse(coincidencia.Groups["mes"].Value);
                int anioFecha = 2000 + int.Parse(coincidencia.Groups["anio"].Value);

                try
                {
                    // Solo se valida que la fecha exista; el lote se guarda tal cual se escribió.
                    new DateTime(anioFecha, mesFecha, diaFecha);
                }
                catch (ArgumentOutOfRangeException)
                {
                    mensaje =
                        "La fecha del lote no es válida.\n\n" +
                        "El formato por fecha es día (2) + mes (2) + año (2).\n" +
                        "Ejemplo: 181226 (18/12/2026).";
                    return false;
                }

                return true;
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