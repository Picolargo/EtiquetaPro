using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using QRCoder;

namespace EtiquetaPro
{
    /// <summary>Datos que se imprimen en la etiqueta.</summary>
    public class DatosEtiqueta
    {
        public string Folio { get; set; }
        public string Lote { get; set; }
        /// <summary>Producto = OP (orden de producción).</summary>
        public string Producto { get; set; }
        public decimal Cantidad { get; set; }
        public int Cajon { get; set; }
        public decimal Humedad { get; set; }
        /// <summary>AW; null = N/A.</summary>
        public decimal? Aw { get; set; }
        public DateTime FechaElaboracion { get; set; }
        public string Turno { get; set; }
        public string JefeTurno { get; set; }
        /// <summary>Inspector de calidad (antes "Coordinador"; en la BD se conserva
        /// la columna coordinador_nombre).</summary>
        public string InspectorCalidad { get; set; }
        /// <summary>Supervisor que imprimió originalmente la etiqueta. En captura es el
        /// usuario de sesión con nivel SUPERVISOR; en corrección/reimpresión es el
        /// supervisor original (etiqueta.creado_por, inmutable), nunca quien corrige.</summary>
        public string Supervisor { get; set; }
        public string Comentarios { get; set; }

        private string _semaforo = string.Empty;
        /// <summary>Semáforo de la etiqueta: "Verde"/"Rojo", o "" cuando la OP no lo requiere (no se imprime).</summary>
        public string Semaforo
        {
            get { return _semaforo; }
            set { _semaforo = CampoSemaforo.Normalizar(value) ?? string.Empty; }
        }

        /// <summary>Texto del recuadro de semáforo ("SEMÁFORO: VERDE"/"SEMÁFORO: ROJO"), o "" si no aplica.</summary>
        public string TextoSemaforo
        {
            get { return _semaforo.Length == 0 ? string.Empty : "SEMÁFORO: " + _semaforo.ToUpperInvariant(); }
        }

        public Color ColorSemaforo
        {
            get { return CampoSemaforo.ColorPara(_semaforo); }
        }

        /// <summary>Asigna el semáforo a partir del valor capturado ("Verde"/"Rojo", o vacío si no aplica).</summary>
        public void AsignarSemaforo(string semaforo)
        {
            Semaforo = semaforo;
        }

        /// <summary>Texto del recuadro de color (APROBADO, RECHAZO o los estatus amarillos).</summary>
        public string TextoCalidad { get; private set; }
        public Color ColorCalidad { get; private set; }

        public DatosEtiqueta()
        {
            Turno = "1";
            TextoCalidad = string.Empty;
            ColorCalidad = Color.White;
        }

        public bool EsRechazo
        {
            get { return string.Equals(TextoCalidad, "RECHAZO", StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>Calidad a partir de las casillas del formulario.</summary>
        public void AsignarCalidad(bool verde, bool rechazo, bool detector, bool inspeccion, bool fEspec)
        {
            if (verde) { ColorCalidad = Color.ForestGreen; TextoCalidad = "APROBADO"; }
            else if (rechazo) { ColorCalidad = Color.Firebrick; TextoCalidad = "RECHAZO"; }
            else
            {
                ColorCalidad = Color.Khaki;
                var estatus = new List<string>();
                if (detector) estatus.Add("DETECTOR");
                if (inspeccion) estatus.Add("INSPECCIÓN");
                if (fEspec) estatus.Add("F. ESPEC");
                TextoCalidad = string.Join("\n", estatus);
            }
        }

        /// <summary>Calidad a partir de los códigos guardados (por ejemplo "DETECTOR,INSPECCION").</summary>
        public void AsignarCalidadDesdeCodigos(string calidadCodigos)
        {
            string mayus = (calidadCodigos ?? string.Empty).ToUpper();

            if (mayus.Contains("APROBADO") || mayus.Contains("VERDE"))
            {
                ColorCalidad = Color.ForestGreen;
                TextoCalidad = "APROBADO";
            }
            else if (mayus.Contains("RECHAZO") || mayus.Contains("ROJO"))
            {
                ColorCalidad = Color.Firebrick;
                TextoCalidad = "RECHAZO";
            }
            else
            {
                ColorCalidad = Color.Khaki;
                var estatus = new List<string>();
                foreach (string parte in mayus.Split(','))
                {
                    string p = parte.Trim();
                    if (p.Contains("DETECTOR")) estatus.Add("DETECTOR");
                    else if (p.Contains("INSP")) estatus.Add("INSPECCIÓN");
                    else if (p.Contains("ESPEC") || p.Contains("F.")) estatus.Add("F. ESPEC");
                }
                TextoCalidad = estatus.Count > 0 ? string.Join("\n", estatus) : mayus;
            }
        }
    }

    /// <summary>
    /// Dibujo de la etiqueta. Lo comparten FormCaptura, FormConsultaEtiquetas y
    /// FormCorreccionEtiqueta, así cualquier cambio de diseño se hace en un solo lugar.
    /// </summary>
    public static class EtiquetaImpresion
    {
        // Medidas del dibujo (centésimas de pulgada). La altura total debe coincidir
        // con EtiquetaPapel.DisenoAlto.
        private const float MargenX = 20f;
        private const float MargenY = 20f;
        private const float AnchoTotal = 550f;
        // Columna derecha más ancha que antes (120): ahí van el recuadro de
        // calidad y el código QR grande de la etiqueta.
        private const float AnchoDerecha = 170f;
        private const float AltoFolio = 30f;
        private const float AltoLote = 46f;
        private const float AltoProducto = 58f;
        private const float AltoFila = 34f;
        // Jefe de turno | Inspector de calidad: la etiqueta y el nombre ocupan
        // 2 o 3 líneas con WrapText, por eso esta fila es más alta.
        private const float AltoFilaPersonas = 54f;
        // Supervisor a todo el ancho de la izquierda: hasta 2 líneas.
        private const float AltoSupervisor = 40f;
        private const float AltoComentarios = 54f;
        private const float SeparacionFirmas = 6f;
        private const float AltoFirmas = 42f;

        /// <summary>
        /// Supervisor para una etiqueta nueva: el usuario que ingresó con nivel
        /// supervisor. En el sistema solo SUPERVISOR y ADMIN tienen permiso para
        /// capturar etiquetas (ETIQUETA_CREAR), así que ambos cuentan como el
        /// supervisor responsable que imprime; en cualquier otro perfil devuelve
        /// vacío. (En corrección y reimpresión se usa el supervisor original
        /// guardado, no este método.)
        /// </summary>
        public static string SupervisorDeSesion()
        {
            if (!Sesion.HaySesion) return string.Empty;

            PerfilCodigo perfil = Sesion.Actual.Perfil;
            return (perfil == PerfilCodigo.SUPERVISOR || perfil == PerfilCodigo.ADMIN)
                ? Sesion.Actual.Usuario
                : string.Empty;
        }

        /// <summary>Muestra la vista previa (desde ahí se imprime).</summary>
        public static void MostrarVistaPrevia(DatosEtiqueta datos)
        {
            // Respaldo: si el llamador no asignó supervisor, se toma el de la
            // sesión (supervisor/admin). En corrección/reimpresión el supervisor
            // original ya viene asignado y no se sustituye.
            if (datos != null && string.IsNullOrWhiteSpace(datos.Supervisor))
                datos.Supervisor = SupervisorDeSesion();

            var pd = new PrintDocument();
            EtiquetaPapel.Configurar(pd);   // Carta vertical; etiqueta arriba con margen lateral pequeño

            pd.PrintPage += (s, ev) =>
            {
                EtiquetaPapel.Aplicar(ev);  // escala con margen lateral pequeño
                Dibujar(ev.Graphics, datos);
            };

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = pd;
                preview.ShowDialog();
            }
        }

        private static void Dibujar(Graphics g, DatosEtiqueta d)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var fontTexto = new Font("Arial", 10, FontStyle.Regular))
            using (var fontTextoBold = new Font("Arial", 10, FontStyle.Bold))
            using (var fontCalidad = new Font("Arial", 12, FontStyle.Bold))
            using (var fontEtiquetaProducto = new Font("Arial", 8, FontStyle.Bold))
            using (var fontFirma = new Font("Arial", 7, FontStyle.Bold))
            using (var penLinea = new Pen(Color.Black, 1))
            using (var penGrueso = new Pen(Color.Black, 2.5f))
            // WrapText siempre activo (sin NoWrap ni recorte con EllipsisCharacter):
            // si el texto no cabe en una línea, continúa en la siguiente dentro de
            // su celda en vez de cortarse, para que se vea el texto completo.
            using (var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            using (var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var sfTop = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near })
            using (var sfFirma = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
            {
                float anchoIzq = AnchoTotal - AnchoDerecha;
                float col1 = anchoIzq / 2f;
                float col2 = anchoIzq - col1;
                Brush negro = Brushes.Black;

                // --- Folio (arriba a la derecha) ---
                var rectFolio = new Rectangle((int)(MargenX + anchoIzq), (int)MargenY, (int)AnchoDerecha, (int)AltoFolio);
                g.DrawRectangle(penLinea, rectFolio);
                g.DrawString("Folio: " + d.Folio, fontTextoBold, Brushes.Red, rectFolio, sfCenter);

                float y = MargenY + AltoFolio;
                float yInicioCuerpo = y;

                // --- Lote ---
                var rectLote = new Rectangle((int)MargenX, (int)y, (int)anchoIzq, (int)AltoLote);
                g.DrawRectangle(penLinea, rectLote);
                // El lote se achica si hace falta para que quepa en el ancho disponible.
                DibujarTextoAjustado(g, "No. LOTE:  " + (d.Lote ?? string.Empty).ToUpper(), "Arial", 16f, 10f,
                    FontStyle.Bold, negro, rectLote, sfLeft);
                y += AltoLote;

                // --- PRODUCTO: celda grande, borde grueso y letra grande en negritas ---
                var rectProducto = new Rectangle((int)MargenX, (int)y, (int)anchoIzq, (int)AltoProducto);
                g.DrawRectangle(penGrueso, rectProducto);
                g.DrawString("PRODUCTO", fontEtiquetaProducto, negro,
                    new RectangleF(rectProducto.X + 8, rectProducto.Y + 3, rectProducto.Width - 16, 14), sfTop);

                var rectValorProducto = new RectangleF(rectProducto.X + 8, rectProducto.Y + 16,
                    rectProducto.Width - 16, rectProducto.Height - 20);
                DibujarTextoAjustado(g, (d.Producto ?? string.Empty).ToUpper(), "Arial", 26f, 12f,
                    FontStyle.Bold, negro, rectValorProducto, sfLeft);
                y += AltoProducto;

                // --- Cantidad | Humedad ---
                DibujarPar(g, penLinea, fontTextoBold, negro, sfLeft, MargenX, y, col1, col2, AltoFila,
                    "CANTIDAD:  " + d.Cantidad.ToString("0.00") + " Kg",
                    "HUMEDAD:  " + d.Humedad.ToString("0.00") + " %");
                y += AltoFila;
                float yFinColor = y;   // el recuadro de color llega hasta aquí

                // --- Cajón | AW ---
                DibujarPar(g, penLinea, fontTextoBold, negro, sfLeft, MargenX, y, col1, col2, AltoFila,
                    "No. CAJÓN:  " + d.Cajon,
                    "AW:  " + CampoAw.Formatear(d.Aw));
                y += AltoFila;

                // --- Fecha | Turno ---
                DibujarPar(g, penLinea, fontTextoBold, negro, sfLeft, MargenX, y, col1, col2, AltoFila,
                    "FECHA ELAB:  " + d.FechaElaboracion.ToString("dd/MM/yyyy"),
                    "TURNO:  " + d.Turno);
                y += AltoFila;

                // --- Jefe de turno | Inspector de calidad (WrapText, fila alta) ---
                DibujarPar(g, penLinea, fontTextoBold, negro, sfLeft, MargenX, y, col1, col2, AltoFilaPersonas,
                    "JEFE TURNO:  " + d.JefeTurno,
                    "INSPECTOR DE CALIDAD:  " + d.InspectorCalidad);
                y += AltoFilaPersonas;

                // --- Supervisor (todo el ancho de la izquierda, WrapText) ---
                var rectSupervisor = new Rectangle((int)MargenX, (int)y, (int)anchoIzq, (int)AltoSupervisor);
                g.DrawRectangle(penLinea, rectSupervisor);
                g.DrawString("SUPERVISOR:  " + (d.Supervisor ?? string.Empty), fontTextoBold, negro, rectSupervisor, sfLeft);
                y += AltoSupervisor;

                // --- Comentarios ---
                var rectComentarios = new Rectangle((int)MargenX, (int)y, (int)anchoIzq, (int)AltoComentarios);
                g.DrawRectangle(penLinea, rectComentarios);
                g.DrawString("COMENTARIOS:  " + d.Comentarios, fontTexto, negro, rectComentarios, sfTop);
                y += AltoComentarios;

                // --- Recuadro de color de calidad (derecha) ---
                var rectColor = new Rectangle((int)(MargenX + anchoIzq), (int)yInicioCuerpo,
                    (int)AnchoDerecha, (int)(yFinColor - yInicioCuerpo));
                using (var brushFondo = new SolidBrush(d.ColorCalidad))
                    g.FillRectangle(brushFondo, rectColor);
                g.DrawRectangle(penLinea, rectColor);
                Brush brushCalidad = (d.ColorCalidad == Color.ForestGreen || d.ColorCalidad == Color.Firebrick)
                    ? Brushes.White : negro;
                g.DrawString(d.TextoCalidad, fontCalidad, brushCalidad, rectColor, sfCenter);

                // --- Código QR grande (derecha, bajo el color de calidad) ---
                // Al escanearlo se ven todos los datos capturados de la etiqueta.
                bool haySemaforo = !string.IsNullOrWhiteSpace(d.TextoSemaforo);
                float altoSemaforo = haySemaforo ? 44f : 0f;
                float altoQrArea = (y - yFinColor) - altoSemaforo;
                var rectQrArea = new Rectangle((int)(MargenX + anchoIzq), (int)yFinColor,
                    (int)AnchoDerecha, (int)altoQrArea);
                g.FillRectangle(Brushes.White, rectQrArea);
                g.DrawRectangle(penLinea, rectQrArea);

                int ladoQr = Math.Min(rectQrArea.Width, rectQrArea.Height) - 8;
                if (ladoQr > 0)
                {
                    var rectQr = new Rectangle(
                        rectQrArea.X + (rectQrArea.Width - ladoQr) / 2,
                        rectQrArea.Y + (rectQrArea.Height - ladoQr) / 2,
                        ladoQr, ladoQr);
                    DibujarQr(g, rectQr, ConstruirTextoQr(d));
                }

                // --- Recuadro de semáforo (solo cuando la OP lo requiere) ---
                if (haySemaforo)
                {
                    var rectSemaforo = new Rectangle((int)(MargenX + anchoIzq),
                        (int)(yFinColor + altoQrArea), (int)AnchoDerecha, (int)altoSemaforo);
                    using (var brushSemaforo = new SolidBrush(d.ColorSemaforo))
                        g.FillRectangle(brushSemaforo, rectSemaforo);
                    g.DrawRectangle(penLinea, rectSemaforo);
                    g.DrawString(d.TextoSemaforo, fontTextoBold, Brushes.White, rectSemaforo, sfCenter);
                }

                // --- Firmas ---
                y += SeparacionFirmas;
                string[] firmas = d.EsRechazo
                    ? new[] { "ENTREGADO POR PRODUCCIÓN", "VALIDADO POR CALIDAD", "GERENTE OPERATIVO", "ASEGURAMIENTO DE CALIDAD" }
                    : new[] { "ENTREGADO POR PRODUCCIÓN", "VALIDADO POR CALIDAD" };

                float anchoFirma = AnchoTotal / firmas.Length;
                for (int i = 0; i < firmas.Length; i++)
                {
                    // Calcular los bordes evita huecos entre los recuadros.
                    int izquierda = (int)(MargenX + i * anchoFirma);
                    int derecha = (int)(MargenX + (i + 1) * anchoFirma);
                    var rectFirma = new Rectangle(izquierda, (int)y, derecha - izquierda, (int)AltoFirmas);
                    g.DrawRectangle(penLinea, rectFirma);

                    RectangleF rectTexto = d.EsRechazo
                        ? new RectangleF(rectFirma.X + 3, rectFirma.Y + 2, rectFirma.Width - 6, rectFirma.Height - 4)
                        : new RectangleF(rectFirma.X, rectFirma.Y, rectFirma.Width, rectFirma.Height);
                    g.DrawString(firmas[i], fontFirma, negro, rectTexto, sfFirma);
                }
            }
        }

        /// <summary>
        /// Texto que lleva el código QR de la etiqueta: todos los datos
        /// capturados, para verlos al escanearlo con cualquier lector.
        /// </summary>
        public static string ConstruirTextoQr(DatosEtiqueta d)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ETIQUETAPRO");
            sb.AppendLine("Folio: " + (d.Folio ?? string.Empty));
            sb.AppendLine("Lote: " + (d.Lote ?? string.Empty).ToUpperInvariant());
            sb.AppendLine("OP/Producto: " + (d.Producto ?? string.Empty));
            sb.AppendLine("Cantidad: " + d.Cantidad.ToString("0.00") + " Kg");
            sb.AppendLine("Cajon: " + d.Cajon);
            sb.AppendLine("Humedad: " + d.Humedad.ToString("0.00") + " %");
            sb.AppendLine("AW: " + CampoAw.Formatear(d.Aw));
            sb.AppendLine("Fecha elaboracion: " + d.FechaElaboracion.ToString("dd/MM/yyyy"));
            sb.AppendLine("Turno: " + d.Turno);
            if (!string.IsNullOrWhiteSpace(d.Semaforo))
                sb.AppendLine("Semaforo: " + d.Semaforo);
            sb.AppendLine("Calidad: " + (d.TextoCalidad ?? string.Empty).Replace("\n", ", "));
            sb.AppendLine("Jefe de turno: " + (d.JefeTurno ?? string.Empty));
            sb.AppendLine("Inspector de calidad: " + (d.InspectorCalidad ?? string.Empty));
            sb.AppendLine("Supervisor: " + (d.Supervisor ?? string.Empty));
            sb.Append("Comentarios: " + (d.Comentarios ?? string.Empty));
            return sb.ToString();
        }

        /// <summary>
        /// Dibuja el código QR del texto en el rectángulo indicado (siempre cuadrado).
        /// Se dibuja módulo por módulo (vectorial) en vez de escalar un bitmap:
        /// así los módulos quedan nítidos a la resolución de la impresora.
        /// </summary>
        private static void DibujarQr(Graphics g, Rectangle rect, string texto)
        {
            // ECC Q por defecto; si el texto no cabe (comentarios muy largos),
            // se reintenta con ECC M, que tiene mayor capacidad, en vez de
            // interrumpir la impresión de la etiqueta.
            List<BitArray> matriz;
            try
            {
                matriz = GenerarMatrizQr(texto, QRCodeGenerator.ECCLevel.Q);
            }
            catch
            {
                matriz = GenerarMatrizQr(texto, QRCodeGenerator.ECCLevel.M);
            }

            int filas = matriz.Count;
            int columnas = filas > 0 ? matriz[0].Count : 0;
            if (filas == 0 || columnas == 0) return;

            float anchoModulo = rect.Width / (float)columnas;
            float altoModulo = rect.Height / (float)filas;

            using (var brush = new SolidBrush(Color.Black))
            {
                for (int y = 0; y < filas; y++)
                {
                    for (int x = 0; x < columnas; x++)
                    {
                        if (!matriz[y][x]) continue;

                        // +0.5 para que módulos vecinos no dejen líneas claras al redondear.
                        g.FillRectangle(brush,
                            rect.X + x * anchoModulo,
                            rect.Y + y * altoModulo,
                            anchoModulo + 0.5f,
                            altoModulo + 0.5f);
                    }
                }
            }
        }

        private static List<BitArray> GenerarMatrizQr(string texto, QRCodeGenerator.ECCLevel nivel)
        {
            using (var generador = new QRCodeGenerator())
            using (var datos = generador.CreateQrCode(texto, nivel))
            {
                return new List<BitArray>(datos.ModuleMatrix);
            }
        }

        /// <summary>Dos celdas lado a lado con su texto.</summary>
        private static void DibujarPar(Graphics g, Pen pen, Font font, Brush brush, StringFormat sf,
            float x, float y, float ancho1, float ancho2, float alto, string texto1, string texto2)
        {
            var r1 = new Rectangle((int)x, (int)y, (int)ancho1, (int)alto);
            var r2 = new Rectangle((int)(x + ancho1), (int)y, (int)ancho2, (int)alto);
            g.DrawRectangle(pen, r1);
            g.DrawString(texto1, font, brush, r1, sf);
            g.DrawRectangle(pen, r2);
            g.DrawString(texto2, font, brush, r2, sf);
        }

        /// <summary>Dibuja el texto con la letra más grande que quepa en el ancho (sin bajar del mínimo).</summary>
        private static void DibujarTextoAjustado(Graphics g, string texto, string familia, float tamanoMax,
            float tamanoMin, FontStyle estilo, Brush brush, RectangleF rect, StringFormat sf)
        {
            float tamano = tamanoMax;
            while (tamano > tamanoMin)
            {
                using (var f = new Font(familia, tamano, estilo))
                {
                    if (g.MeasureString(texto, f).Width <= rect.Width) break;
                }
                tamano -= 1f;
            }

            using (var fuente = new Font(familia, tamano, estilo))
                g.DrawString(texto, fuente, brush, rect, sf);
        }
    }
}
