using System;
using System.Globalization;

namespace EtiquetaPro
{
    /// <summary>
    /// Campo AW de la etiqueta: un número (0 o mayor) o "N/A" (no aplica).
    /// En la base de datos N/A se guarda como NULL.
    /// </summary>
    public static class CampoAw
    {
        public const string NoAplica = "N/A";

        /// <summary>
        /// Interpreta lo escrito por el usuario. Vacío, "N/A", "NA" o "N.A." significan no aplica (valor = null).
        /// Acepta punto o coma decimal. Devuelve false si no es ni N/A ni un número válido.
        /// </summary>
        public static bool TryParse(string texto, out decimal? valor)
        {
            valor = null;
            string t = (texto ?? string.Empty).Trim().ToUpperInvariant();

            if (t.Length == 0 || t == "N/A" || t == "NA" || t == "N.A." || t == "N.A")
                return true;

            t = t.Replace(',', '.');
            decimal d;
            if (!decimal.TryParse(t, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out d))
                return false;
            if (d < 0 || d > 99999.999m)
                return false;

            valor = Math.Round(d, 3);
            return true;
        }

        /// <summary>Texto para mostrar o imprimir: "N/A" si no aplica, o el número sin ceros de más.</summary>
        public static string Formatear(decimal? valor)
        {
            return valor.HasValue
                ? valor.Value.ToString("0.###", CultureInfo.InvariantCulture)
                : NoAplica;
        }

        /// <summary>Convierte el valor de una columna (puede ser DBNull o null) a decimal?.</summary>
        public static decimal? DesdeBd(object valorBd)
        {
            if (valorBd == null || valorBd == DBNull.Value) return null;
            return Convert.ToDecimal(valorBd);
        }
    }
}
