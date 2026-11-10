using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;
using MetroFramework.Forms;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Almacen
{
    public partial class FormHistorialEntregas : MetroForm
    {
        private readonly AlmacenService _service;

        public FormHistorialEntregas()
        {
            InitializeComponent();
            _service = new AlmacenService();
        }

        private void FormHistorialEntregas_Load(object sender, EventArgs e)
        {
            dtpFiltro.Value = DateTime.Today;
            CargarHistorial();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            try
            {
                DataTable dt = _service.ObtenerHistorialEntregas(dtpFiltro.Value);
                gridEntregas.AutoGenerateColumns = false;
                gridEntregas.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar historial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReimprimir_Click(object sender, EventArgs e)
        {
            if (gridEntregas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una entrega para reimprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            long idEntrega = Convert.ToInt64(gridEntregas.SelectedRows[0].Cells["colIdEntrega"].Value);
            string folio = gridEntregas.SelectedRows[0].Cells["colFolio"].Value.ToString();

            if (MessageBox.Show($"¿Deseas reimprimir la hoja de entrega {folio}?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Llamamos al método de impresión
                ImprimirHojaEntrega(idEntrega);
            }
        }

        // =====================================================================
        // IMPRESIÓN DE HOJA CARTA (SOLO LECTURA Y DIBUJO)
        // =====================================================================

        private void ImprimirHojaEntrega(long idEntrega)
        {
            // 1. Cargar datos usando el servicio
            DataTable dt;
            try
            {
                dt = _service.ObtenerDatosEntrega(idEntrega);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos para imprimir:\n" + ex.Message,
                    "Error de impresión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay etiquetas para imprimir en esta entrega.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Configurar PrintDocument
            using (PrintDocument printDoc = new PrintDocument())
            {
                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Letter", 850, 1100);
                printDoc.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);

                int filaActual = 0;
                int paginaActual = 1;
                int totalPaginas = 0;

                int filasPorPagina = CalcularFilasPorPagina(printDoc);
                totalPaginas = (int)Math.Ceiling((double)dt.Rows.Count / filasPorPagina);

                printDoc.PrintPage += (sender, e) =>
                {
                    Font tituloFont = new Font("Arial", 12, FontStyle.Bold);
                    Font subtituloFont = new Font("Arial", 9, FontStyle.Bold);
                    Font normalFont = new Font("Arial", 8, FontStyle.Regular);
                    Font headerFont = new Font("Arial", 8, FontStyle.Bold);
                    Font firmaFont = new Font("Arial", 9, FontStyle.Regular);
                    Font firmaSmallFont = new Font("Arial", 7, FontStyle.Italic);

                    Brush black = Brushes.Black;
                    Pen borderPen = new Pen(Color.Black, 1);

                    float y = e.MarginBounds.Top;
                    float left = e.MarginBounds.Left;
                    float right = e.MarginBounds.Right;
                    float width = right - left;

                    // ENCABEZADO
                    e.Graphics.DrawString("ETIQUETAPRO — HOJA DE ENTREGA A ALMACÉN", tituloFont, black, left, y);
                    y += 22;

                    string folioEntrega = dt.Rows[0]["entrega_folio"].ToString();
                    DateTime fechaConfirmacion = Convert.ToDateTime(dt.Rows[0]["confirmada_en"]);
                    DateTime fechaOperativa = Convert.ToDateTime(dt.Rows[0]["fecha_operativa"]);
                    string turnoNombre = dt.Rows[0]["turno_nombre"].ToString();
                    string usuarioAlmacen = dt.Rows[0]["usuario_almacen_nombre"].ToString();

                    e.Graphics.DrawString($"Entrega: {folioEntrega}   |   Jornada: {fechaOperativa:yyyy-MM-dd}   |   Turno: {turnoNombre}", subtituloFont, black, left, y);
                    y += 15;

                    e.Graphics.DrawString($"Confirmada: {fechaConfirmacion:dd/MM/yyyy HH:mm}   |   Almacén: {usuarioAlmacen}   |   Etiquetas: {dt.Rows.Count}", normalFont, black, left, y);
                    y += 12;

                    e.Graphics.DrawLine(borderPen, left, y, right, y);
                    y += 8;

                    // TABLA
                    var columnas = new[]
                    {
                        new { Titulo = "#",              Ancho = 0.04f, Alineacion = StringAlignment.Center },
                        new { Titulo = "Folio",          Ancho = 0.12f, Alineacion = StringAlignment.Near },
                        new { Titulo = "Lote",           Ancho = 0.13f, Alineacion = StringAlignment.Near },
                        new { Titulo = "OP",             Ancho = 0.06f, Alineacion = StringAlignment.Near },
                        new { Titulo = "Cajón",          Ancho = 0.07f, Alineacion = StringAlignment.Center },
                        new { Titulo = "Kg",             Ancho = 0.06f, Alineacion = StringAlignment.Far },
                        new { Titulo = "Humedad",        Ancho = 0.08f, Alineacion = StringAlignment.Far },
                        new { Titulo = "Calidad",        Ancho = 0.09f, Alineacion = StringAlignment.Near },
                        new { Titulo = "Jefe Turno",     Ancho = 0.17f, Alineacion = StringAlignment.Near },
                        new { Titulo = "Coord. Calidad", Ancho = 0.18f, Alineacion = StringAlignment.Near }
                    };

                    float alturaFila = 18f;
                    float headerHeight = 32f;

                    float alturaHeader = DibujarFilaTabla(e.Graphics, left, y, width, columnas,
                        columnas.Select(c => c.Titulo).ToArray(),
                        headerFont, black, borderPen, headerHeight, true);

                    y += alturaHeader;

                    float espacioReservadoFirmas = 140f;

                    while (filaActual < dt.Rows.Count)
                    {
                        DataRow row = dt.Rows[filaActual];
                        string[] valores = new[]
                        {
                            (filaActual + 1).ToString(),
                            row["etiqueta_folio"].ToString(),
                            row["lote_codigo"].ToString(),
                            row["op_codigo"].ToString(),
                            row["numero_cajon"].ToString(),
                            row["cantidad_kg"] == DBNull.Value ? "" : Convert.ToDecimal(row["cantidad_kg"]).ToString("F2"),
                            row["humedad"] == DBNull.Value ? "" : Convert.ToDecimal(row["humedad"]).ToString("F2"),
                            row["calidad_grupo"].ToString(),
                            row["jefe_turno_nombre"].ToString(),
                            row["coordinador_nombre"].ToString()
                        };

                        float alturaEstaFila = MedirAlturaFila(e.Graphics, left, width, columnas, valores, normalFont, alturaFila);

                        if (y + alturaEstaFila + espacioReservadoFirmas > e.MarginBounds.Bottom)
                        {
                            e.HasMorePages = true;
                            paginaActual++;

                            DibujarPiePagina(e.Graphics, left, right, e.MarginBounds.Bottom,
                                paginaActual, totalPaginas, firmaFont, firmaSmallFont, borderPen);

                            return;
                        }

                        float alturaUsada = DibujarFilaTabla(e.Graphics, left, y, width, columnas,
                            valores, normalFont, black, borderPen, alturaFila, false);

                        y += alturaUsada;
                        filaActual++;
                    }

                    DibujarFirmas(e.Graphics, left, y + 20, width, firmaFont, firmaSmallFont, borderPen);

                    DibujarPiePagina(e.Graphics, left, right, e.MarginBounds.Bottom,
                        paginaActual, totalPaginas, firmaFont, firmaSmallFont, borderPen);

                    e.HasMorePages = false;

                    tituloFont.Dispose();
                    subtituloFont.Dispose();
                    normalFont.Dispose();
                    headerFont.Dispose();
                    firmaFont.Dispose();
                    firmaSmallFont.Dispose();
                    borderPen.Dispose();
                };

                // 3. Mostrar diálogo de impresión
                using (PrintDialog dlg = new PrintDialog())
                {
                    dlg.Document = printDoc;
                    dlg.UseEXDialog = true;

                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        try
                        {
                            printDoc.Print();

                            // Registrar la reimpresión en la BD
                            _service.RegistrarImpresionEntrega(
                                idEntrega,
                                dlg.PrinterSettings.PrinterName,
                                "ENVIADO_A_COLA",
                                null,
                                Sesion.Actual.IdUsuario);

                            MessageBox.Show($"Hoja de entrega reimpresa correctamente.",
                                "Impresión exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al imprimir:\n" + ex.Message,
                                "Error de impresión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        // --- MÉTODOS AUXILIARES DE DIBUJO (Copiados de tu FormRevisionTurno) ---

        private float MedirAlturaFila(Graphics g, float x, float totalWidth, dynamic[] columnas, string[] valores, Font font, float minAltura)
        {
            float alturaMaximaRequerida = minAltura;
            for (int i = 0; i < columnas.Length; i++)
            {
                float colWidth = totalWidth * columnas[i].Ancho;
                using (var sfMedida = new StringFormat { Alignment = columnas[i].Alineacion, FormatFlags = StringFormatFlags.LineLimit })
                {
                    SizeF medida = g.MeasureString(valores[i], font, new SizeF(colWidth - 6, 9999), sfMedida);
                    if (medida.Height > alturaMaximaRequerida) alturaMaximaRequerida = medida.Height;
                }
            }
            return alturaMaximaRequerida + 6f;
        }

        private int CalcularFilasPorPagina(PrintDocument doc)
        {
            float utilHeight = doc.DefaultPageSettings.PaperSize.Height - doc.DefaultPageSettings.Margins.Top - doc.DefaultPageSettings.Margins.Bottom - 90 - 22 - 140;
            return Math.Max(1, (int)(utilHeight / 18f));
        }

        private float DibujarFilaTabla(Graphics g, float x, float y, float totalWidth, dynamic[] columnas, string[] valores, Font font, Brush textBrush, Pen borderPen, float minAltura, bool esHeader)
        {
            float acumulado = 0f;
            float alturaFinal = esHeader ? 32f : MedirAlturaFila(g, x, totalWidth, columnas, valores, font, minAltura);

            for (int i = 0; i < columnas.Length; i++)
            {
                float colWidth = totalWidth * columnas[i].Ancho;
                var rect = new RectangleF(x + acumulado, y, colWidth, alturaFinal);
                if (esHeader) g.FillRectangle(new SolidBrush(Color.FromArgb(230, 230, 230)), rect);
                g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);

                var sf = new StringFormat { Alignment = columnas[i].Alineacion, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.None, FormatFlags = StringFormatFlags.LineLimit };
                var textRect = new RectangleF(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
                g.DrawString(valores[i], font, textBrush, textRect, sf);
                acumulado += colWidth;
            }
            return alturaFinal;
        }

        private void DibujarFirmas(Graphics g, float x, float y, float anchoTotal, Font firmaFont, Font firmaSmallFont, Pen borderPen)
        {
            float anchoMitad = anchoTotal / 2f - 20f;
            float margenEntre = 40f;

            float yLinea1 = y + 30;
            g.DrawLine(borderPen, x, yLinea1, x + anchoMitad, yLinea1);
            g.DrawLine(borderPen, x + anchoMitad + margenEntre, yLinea1, x + anchoTotal, yLinea1);
            g.DrawString("Producción", firmaFont, Brushes.Black, x + 5, yLinea1 + 3);
            g.DrawString("(Nombre y firma)", firmaSmallFont, Brushes.Black, x + 5, yLinea1 + 18);
            g.DrawString("Calidad", firmaFont, Brushes.Black, x + anchoMitad + margenEntre + 5, yLinea1 + 3);
            g.DrawString("(Nombre y firma)", firmaSmallFont, Brushes.Black, x + anchoMitad + margenEntre + 5, yLinea1 + 18);

            float yLinea2 = yLinea1 + 60;
            g.DrawLine(borderPen, x, yLinea2, x + anchoMitad, yLinea2);
            g.DrawLine(borderPen, x + anchoMitad + margenEntre, yLinea2, x + anchoTotal, yLinea2);
            g.DrawString("Fecha de entrega a almacén:", firmaFont, Brushes.Black, x + 5, yLinea2 + 3);
            g.DrawString("__ / __ / ______", firmaSmallFont, Brushes.Black, x + 5, yLinea2 + 18);
            g.DrawString("Recibido por almacén:", firmaFont, Brushes.Black, x + anchoMitad + margenEntre + 5, yLinea2 + 3);
            g.DrawString("(Nombre y firma)", firmaSmallFont, Brushes.Black, x + anchoMitad + margenEntre + 5, yLinea2 + 18);
        }

        private void DibujarPiePagina(Graphics g, float left, float right, float bottom, int paginaActual, int totalPaginas, Font firmaFont, Font firmaSmallFont, Pen borderPen)
        {
            float yPie = bottom - 15;
            g.DrawLine(borderPen, left, yPie - 8, right, yPie - 8);
            string fechaImpresion = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            g.DrawString($"Impreso: {fechaImpresion}", firmaSmallFont, Brushes.Black, left, yPie);
            string pagTexto = $"Página {paginaActual} de {totalPaginas}";
            SizeF tam = g.MeasureString(pagTexto, firmaSmallFont);
            g.DrawString(pagTexto, firmaSmallFont, Brushes.Black, right - tam.Width, yPie);
        }
    }
}