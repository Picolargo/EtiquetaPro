using System;
using System.Drawing.Printing;

namespace EtiquetaPro
{
    /// <summary>
    /// Tamaño de impresión de la etiqueta: hoja Carta vertical, con la etiqueta
    /// ocupando la mitad superior de la hoja. Lo comparten FormCaptura,
    /// FormConsultaEtiquetas y FormCorreccionEtiqueta.
    /// </summary>
    public static class EtiquetaPapel
    {
        // Área que ocupa el dibujo original de la etiqueta (en centésimas de pulgada):
        // empieza en (20, 20), mide 550 de ancho y 368 de alto (de y=20 a y=388,
        // incluye la fila de firmas; debe coincididir con EtiquetaImpresion).
        private const float DisenoX = 20f;
        private const float DisenoY = 20f;
        private const float DisenoAncho = 550f;
        private const float DisenoAlto = 368f;

        // Márgenes de la etiqueta dentro de la hoja (centésimas de pulgada)
        private const float MargenLateral = 60f;
        private const float MargenSuperior = 30f;

        /// <summary>Hoja Carta (8.5 x 11 in) en vertical, sin márgenes propios.</summary>
        public static void Configurar(PrintDocument documento)
        {
            documento.DefaultPageSettings.PaperSize = new PaperSize("Carta", 850, 1100);
            documento.DefaultPageSettings.Landscape = false;
            documento.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
        }

        /// <summary>
        /// Llamar al inicio de PrintPage: escala y centra el dibujo para que la
        /// etiqueta llene el ancho de la hoja y quede en la mitad superior.
        /// </summary>
        public static void Aplicar(PrintPageEventArgs e)
        {
            float anchoPagina = e.PageBounds.Width;
            float altoPagina = e.PageBounds.Height;

            // Escala uniforme: no deforma el texto. Cabe a lo ancho y en la mitad de la hoja.
            float porAncho = (anchoPagina - 2f * MargenLateral) / DisenoAncho;
            float porAlto = (altoPagina / 2f - MargenSuperior - 10f) / DisenoAlto;
            float escala = Math.Min(porAncho, porAlto);

            float destinoX = (anchoPagina - DisenoAncho * escala) / 2f;   // centrada
            float destinoY = MargenSuperior;                              // pegada arriba

            // El origen del Graphics está en el área imprimible: se resta el margen físico
            float duroX = e.PageSettings.HardMarginX;
            float duroY = e.PageSettings.HardMarginY;

            e.Graphics.TranslateTransform(
                destinoX - DisenoX * escala - duroX,
                destinoY - DisenoY * escala - duroY);
            e.Graphics.ScaleTransform(escala, escala);
        }
    }
}
