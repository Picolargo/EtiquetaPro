using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing.Printing;// <-- PARA PrintDocument, PaperSize
using System.Windows.Forms;
using System.Drawing;          // <-- PARA Rectangle, Font, Color, Brushes

namespace EtiquetaPro.Formularios.Consulta
{
    public partial class FormConsultaEtiquetas : MetroForm
    {
        private DatabaseHelper _db;

        public FormConsultaEtiquetas()
        {
            InitializeComponent();
            _db = new DatabaseHelper(); // Base etiquetapro
        }

        private void FormConsultaEtiquetas_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.ETIQUETA_CONSULTAR))
            {
                MessageBox.Show("No tiene permisos para consultar etiquetas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Cargar todas las etiquetas al abrir (últimas 100 para no saturar)
            BuscarEtiquetas();
        }

        private void BuscarEtiquetas()
        {
            try
            {
                // Consulta a la vista v_etiqueta_detalle
                string query = @"SELECT 
                                    id_etiqueta, folio, estado_ciclo, lote_codigo, op_codigo, 
                                    numero_cajon, cantidad_kg, humedad, calidad_codigos, 
                                    fecha_elaboracion, turno_nombre, jefe_turno_nombre, coordinador_nombre, comentarios
                                 FROM public.v_etiqueta_detalle
                                 WHERE 1=1 ";

                var parametros = new System.Collections.Generic.List<NpgsqlParameter>();

                // Filtro por Folio
                if (!string.IsNullOrWhiteSpace(txtFiltroFolio.Text))
                {
                    query += " AND folio ILIKE @folio";
                    parametros.Add(new NpgsqlParameter("@folio", $"%{txtFiltroFolio.Text.Trim()}%"));
                }

                // Filtro por Lote
                if (!string.IsNullOrWhiteSpace(txtFiltroLote.Text))
                {
                    query += " AND lote_codigo ILIKE @lote";
                    parametros.Add(new NpgsqlParameter("@lote", $"%{txtFiltroLote.Text.Trim()}%"));
                }

                // Filtro por OP
                if (!string.IsNullOrWhiteSpace(txtFiltroOP.Text))
                {
                    query += " AND op_codigo ILIKE @op";
                    parametros.Add(new NpgsqlParameter("@op", $"%{txtFiltroOP.Text.Trim()}%"));
                }

                query += " ORDER BY id_etiqueta DESC LIMIT 200"; // Límite de seguridad

                var dt = _db.ExecuteSelectQuery(query, parametros.ToArray());
                gridEtiquetas.DataSource = dt;

                // Ocultar columnas técnicas
                if (gridEtiquetas.Columns.Contains("id_etiqueta")) gridEtiquetas.Columns["id_etiqueta"].Visible = false;

                // Renombrar encabezados para que se vean bonitos
                if (gridEtiquetas.Columns.Contains("folio")) gridEtiquetas.Columns["folio"].HeaderText = "Folio";
                if (gridEtiquetas.Columns.Contains("estado_ciclo")) gridEtiquetas.Columns["estado_ciclo"].HeaderText = "Estado";
                if (gridEtiquetas.Columns.Contains("lote_codigo")) gridEtiquetas.Columns["lote_codigo"].HeaderText = "Lote";
                if (gridEtiquetas.Columns.Contains("op_codigo")) gridEtiquetas.Columns["op_codigo"].HeaderText = "OP";
                if (gridEtiquetas.Columns.Contains("numero_cajon")) gridEtiquetas.Columns["numero_cajon"].HeaderText = "Cajón";
                if (gridEtiquetas.Columns.Contains("cantidad_kg")) gridEtiquetas.Columns["cantidad_kg"].HeaderText = "Kg";
                if (gridEtiquetas.Columns.Contains("humedad")) gridEtiquetas.Columns["humedad"].HeaderText = "Humedad";
                if (gridEtiquetas.Columns.Contains("calidad_codigos")) gridEtiquetas.Columns["calidad_codigos"].HeaderText = "Calidad";
                if (gridEtiquetas.Columns.Contains("fecha_elaboracion")) gridEtiquetas.Columns["fecha_elaboracion"].HeaderText = "F. Elab.";
                if (gridEtiquetas.Columns.Contains("turno_nombre")) gridEtiquetas.Columns["turno_nombre"].HeaderText = "Turno";
                if (gridEtiquetas.Columns.Contains("jefe_turno_nombre")) gridEtiquetas.Columns["jefe_turno_nombre"].HeaderText = "Jefe Turno";
                if (gridEtiquetas.Columns.Contains("coordinador_nombre")) gridEtiquetas.Columns["coordinador_nombre"].HeaderText = "Coordinador";
                if (gridEtiquetas.Columns.Contains("comentarios")) gridEtiquetas.Columns["comentarios"].HeaderText = "Comentarios";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar etiquetas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- LÓGICA DE IMPRESIÓN (Adaptada de FormCaptura) ---
        private void ImprimirEtiquetaDesdeConsulta(string folio, string lote, string op, int cajon, decimal kg, decimal humedad, DateTime fecha, string jefe, string coord, string calidadCodigos, string comentarios)
        {
            PrintDocument pd = new PrintDocument();
            pd.DefaultPageSettings.PaperSize = new PaperSize("Etiqueta", 600, 450);
            pd.DefaultPageSettings.Landscape = false;

            pd.PrintPage += (s, ev) =>
            {
                Graphics g = ev.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                // Fuentes
                Font fontTitulo = new Font("Arial", 16, FontStyle.Bold);
                Font fontTexto = new Font("Arial", 10, FontStyle.Regular);
                Font fontTextoBold = new Font("Arial", 10, FontStyle.Bold);
                Font fontCalidad = new Font("Arial", 12, FontStyle.Bold);
                Brush brushNegro = Brushes.Black;
                Brush brushBlanco = Brushes.White;
                Pen penLinea = new Pen(Color.Black, 1);

                // Formato para texto
                StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // Márgenes
                float margenX = 20;
                float margenY = 20;
                float anchoTotal = 550;
                float anchoDerecha = 120;
                float anchoIzquierda = anchoTotal - anchoDerecha;

                // --- ENCABEZADO (FOLIO) ---
                Rectangle rectFolio = new Rectangle((int)(margenX + anchoIzquierda), (int)margenY, (int)anchoDerecha, 30);
                g.DrawRectangle(penLinea, rectFolio);
                g.DrawString("Folio: " + folio, fontTextoBold, Brushes.Red, rectFolio, sfCenter);

                float y = margenY + 30;

                // --- CUADRÍCULA ---
                Rectangle rectLote = new Rectangle((int)margenX, (int)y, (int)anchoIzquierda, 50);
                g.DrawRectangle(penLinea, rectLote);
                g.DrawString("No. LOTE:  " + lote.ToUpper(), fontTitulo, brushNegro, rectLote, sfLeft);

                Rectangle rectColor = new Rectangle((int)(margenX + anchoIzquierda), (int)y, (int)anchoDerecha, 150);
                Color colorFondo = Color.White;
                string textoCalidad = "";

                // --- LÓGICA DE CALIDAD CORREGIDA ---
                string calidadMayus = (calidadCodigos ?? "").ToUpper();

                if (calidadMayus.Contains("APROBADO") || calidadMayus.Contains("VERDE"))
                {
                    colorFondo = Color.ForestGreen;
                    textoCalidad = "APROBADO";
                }
                else if (calidadMayus.Contains("RECHAZO") || calidadMayus.Contains("ROJO"))
                {
                    colorFondo = Color.Firebrick;
                    textoCalidad = "RECHAZO";
                }
                else
                {
                    colorFondo = Color.Khaki;
                    System.Collections.Generic.List<string> estatus = new System.Collections.Generic.List<string>();

                    // Separamos el texto por comas (por si vienen varios: "DETECTOR,INSPECCION,F.ESPEC")
                    string[] partes = calidadMayus.Split(',');

                    foreach (string parte in partes)
                    {
                        string p = parte.Trim(); // Quitamos espacios en blanco

                        // Buscamos las variantes sin importar cómo estén escritas
                        if (p.Contains("DETECTOR"))
                            estatus.Add("DETECTOR");
                        else if (p.Contains("INSP"))
                            estatus.Add("INSPECCIÓN");
                        else if (p.Contains("ESPEC") || p.Contains("F."))
                            estatus.Add("F. ESPEC");
                    }

                    // Si por alguna razón la separación falla, mostramos el texto original
                    textoCalidad = estatus.Count > 0 ? string.Join("\n", estatus) : calidadMayus;
                }

                g.FillRectangle(new SolidBrush(colorFondo), rectColor);
                g.DrawRectangle(penLinea, rectColor);

                Brush brushCalidad = (colorFondo == Color.ForestGreen || colorFondo == Color.Firebrick) ? brushBlanco : brushNegro;
                StringFormat sfMultiLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(textoCalidad, fontCalidad, brushCalidad, rectColor, sfMultiLine);

                y += 50;
                float anchoCol1 = anchoIzquierda / 2;
                float anchoCol2 = anchoIzquierda - anchoCol1;

                // Fila 2: Producto, Cantidad
                Rectangle rectProd = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectCant = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectProd);
                g.DrawString("PRODUCTO:  " + op, fontTextoBold, brushNegro, rectProd, sfLeft);
                g.DrawRectangle(penLinea, rectCant);
                g.DrawString("CANTIDAD:  " + kg.ToString("0.00") + " Kg", fontTextoBold, brushNegro, rectCant, sfLeft);

                y += 40;

                // Fila 3: Cajón, Humedad
                Rectangle rectCajon = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectHum = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectCajon);
                g.DrawString("No. CAJÓN:  " + cajon.ToString(), fontTextoBold, brushNegro, rectCajon, sfLeft);
                g.DrawRectangle(penLinea, rectHum);
                // AQUI YA IMPRIME LA HUMEDAD REAL
                g.DrawString("HUMEDAD:  " + humedad.ToString("0.00") + " %", fontTextoBold, brushNegro, rectHum, sfLeft);

                y += 40;

                // Fila 4: Fecha, Turno
                Rectangle rectFecha = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectTurno = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectFecha);
                g.DrawString("FECHA ELAB:  " + fecha.ToString("dd/MM/yyyy"), fontTextoBold, brushNegro, rectFecha, sfLeft);
                g.DrawRectangle(penLinea, rectTurno);
                g.DrawString("TURNO:  1", fontTextoBold, brushNegro, rectTurno, sfLeft);

                y += 40;

                // Fila 5: Jefe Turno, Coordinador
                Rectangle rectJefe = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectCoord = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectJefe);
                g.DrawString("JEFE TURNO:  " + jefe, fontTextoBold, brushNegro, rectJefe, sfLeft);
                g.DrawRectangle(penLinea, rectCoord);
                g.DrawString("COORDINADOR:  " + coord, fontTextoBold, brushNegro, rectCoord, sfLeft);

                y += 40;

                // Fila 6: Comentarios (Ahora sí muestra los comentarios reales)
                Rectangle rectComentarios = new Rectangle((int)margenX, (int)y, (int)anchoIzquierda, 50);
                g.DrawRectangle(penLinea, rectComentarios);
                StringFormat sfTop = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };
                g.DrawString("COMENTARIOS:  " + comentarios, fontTexto, brushNegro, rectComentarios, sfTop);

                // Recuadro Blanco Derecha
                float inicioBlancoY = margenY + 30 + 150;
                float altoBlanco = y - inicioBlancoY;
                Rectangle rectBlancoDerecha = new Rectangle((int)(margenX + anchoIzquierda), (int)inicioBlancoY, (int)anchoDerecha, (int)(altoBlanco + 50));
                g.FillRectangle(brushBlanco, rectBlancoDerecha);
                g.DrawRectangle(penLinea, rectBlancoDerecha);

                // --- DIBUJO DE LA SECCIÓN INFERIOR (FIRMAS) ---
                y += 60;

                // Usamos el mismo estatus que aparece impreso en la etiqueta.
                bool esRechazo = string.Equals(
                    textoCalidad,
                    "RECHAZO",
                    StringComparison.OrdinalIgnoreCase);

                string[] firmas = esRechazo
                    ? new[]
                    {
        "ENTREGADO POR PRODUCCIÓN",
        "VALIDADO POR CALIDAD",
        "GERENTE OPERATIVO",
        "ASEGURAMIENTO DE CALIDAD"
                    }
                    : new[]
                    {
        "ENTREGADO POR PRODUCCIÓN",
        "VALIDADO POR CALIDAD"
                    };

                float anchoFirma = anchoTotal / firmas.Length;

                using (var fuenteFirma = new Font("Arial", 7, FontStyle.Bold))
                using (var formatoFirma = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Near
                })
                {
                    for (int i = 0; i < firmas.Length; i++)
                    {
                        // Calcular los bordes evita huecos entre los recuadros.
                        int izquierda = (int)(margenX + i * anchoFirma);
                        int derecha = (int)(margenX + (i + 1) * anchoFirma);

                        Rectangle rectFirma = new Rectangle(
                            izquierda,
                            (int)y,
                            derecha - izquierda,
                            50);

                        g.DrawRectangle(penLinea, rectFirma);

                        // En rechazo damos margen al título y permitimos
                        // que se distribuya en varias líneas.
                        RectangleF rectTextoFirma = esRechazo
                            ? new RectangleF(
                                rectFirma.X + 3,
                                rectFirma.Y + 2,
                                rectFirma.Width - 6,
                                rectFirma.Height - 4)
                            : new RectangleF(
                                rectFirma.X,
                                rectFirma.Y,
                                rectFirma.Width,
                                rectFirma.Height);

                        g.DrawString(
                            firmas[i],
                            fuenteFirma,
                            brushNegro,
                            rectTextoFirma,
                            formatoFirma);
                    }
                }
            };

            // Mostrar vista previa antes de imprimir
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }

        private void btn_Reimprimir_Click(object sender, EventArgs e)
        {
            if (gridEtiquetas.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona una etiqueta de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = gridEtiquetas.CurrentRow;
            string folio = row.Cells["folio"].Value.ToString();
            string estado = row.Cells["estado_ciclo"].Value.ToString();
            int cajon = Convert.ToInt32(row.Cells["numero_cajon"].Value);
            decimal kg = Convert.ToDecimal(row.Cells["cantidad_kg"].Value);
            decimal humedad = Convert.ToDecimal(row.Cells["humedad"].Value); // <-- Extrae la humedad
            string lote = row.Cells["lote_codigo"].Value.ToString();
            string op = row.Cells["op_codigo"].Value.ToString();
            string calidad = row.Cells["calidad_codigos"].Value.ToString();
            DateTime fechaElab = Convert.ToDateTime(row.Cells["fecha_elaboracion"].Value);
            string jefe = row.Cells["jefe_turno_nombre"].Value.ToString();
            string coord = row.Cells["coordinador_nombre"].Value.ToString();
            string comentarios = row.Cells["comentarios"].Value?.ToString() ?? ""; // <-- Extrae comentarios
            int idEtiqueta = Convert.ToInt32(row.Cells["id_etiqueta"].Value);

            // Validación: No imprimir anuladas o reemplazadas
            if (estado == "ANULADA" || estado == "REEMPLAZADA" || estado == "BORRADOR")
            {
                MessageBox.Show($"No se puede imprimir una etiqueta en estado {estado}.", "Impresión Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Mandar a imprimir
            ImprimirEtiquetaDesdeConsulta(folio, lote, op, cajon, kg, humedad, fechaElab, jefe, coord, calidad, comentarios);
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            txtFiltroFolio.Text = "";
            txtFiltroLote.Text = "";
            txtFiltroOP.Text = "";
            BuscarEtiquetas();
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            BuscarEtiquetas();
        }
    }
}