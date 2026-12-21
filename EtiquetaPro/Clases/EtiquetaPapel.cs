using System;
using System.Drawing.Printing;

namespace EtiquetaPro
{
    /// <summary>
    /// Tamaño de impresión de la etiqueta: hoja Carta vertical, con la etiqueta
    /// en la parte superior y un margen lateral pequeño. Lo comparten
    /// FormCaptura, FormConsultaEtiquetas y FormCorreccionEtiqueta.
    /// </summary>
    public static class EtiquetaPapel
    {
        // Área que ocupa el dibujo original de la etiqueta (en centésimas de pulgada):
        // empieza en (20, 20), mide 550 de ancho y 432 de alto (de y=20 a y=452,
        // incluye la fila de firmas; debe coincididir con EtiquetaImpresion).
        private const float DisenoX = 20f;
        private const float DisenoY = 20f;
        private const float DisenoAncho = 550f;
        private const float DisenoAlto = 432f;

        // Márgenes de la etiqueta dentro de la hoja (centésimas de pulgada).
        // MargenLateral 45 = 0.45" ≈ 11 mm por lado: mucho menor que el
        // margen efectivo anterior (~25 mm), pero todavía imprimible en
        // una impresora común sin que recorte el borde de la etiqueta.
        private const float MargenLateral = 45f;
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
        /// etiqueta llene el ancho de la hoja con un margen lateral pequeño
        /// y quede en la parte superior.
        /// </summary>
        public static void Aplicar(PrintPageEventArgs e)
        {
            float anchoPagina = e.PageBounds.Width;
            float altoPagina = e.PageBounds.Height;

            // Escala uniforme: no deforma el texto. Cabe a lo ancho con el
            // margen lateral pequeño. El alto permitido sube un poco de media
            // hoja (62%): con el tope de la mitad, la escala la limitaba el
            // alto y la etiqueta quedaba más angosta, con ~25 mm por lado.
            float porAncho = (anchoPagina - 2f * MargenLateral) / DisenoAncho;
            float porAlto = (altoPagina * 0.62f - MargenSuperior - 10f) / DisenoAlto;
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
