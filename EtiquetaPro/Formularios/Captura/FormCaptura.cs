using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Captura
{
    public partial class FormCaptura : MetroForm
    {
        private DatabaseHelper _dbEtiquetaPro;
        private DatabaseHelper _dbReporteo;
        private long _idJornadaActual = 0;
        private int _versionActual = 0;
        private Panel pnlDetalleOP;
        private RichTextBox txtDetalleOP;
        private int _solicitudDetalleOP;
        private string _loteReferencia = "";
        public FormCaptura()
        {
            InitializeComponent();
            _dbEtiquetaPro = new DatabaseHelper(ConnectionProvider.CadenaEtiquetaPro());
            _dbReporteo = new DatabaseHelper(ConnectionProvider.CadenaReporteo());
            ConfigurarPanelDetalleOP();
        }
        private bool ValidarLoteAntesDeGuardar()
        {
            try
            {
                string loteNormalizado;
                string mensaje;

                if (!ValidadorLote.Validar(
                    txtLote.Text,
                    out loteNormalizado,
                    out mensaje))
                {
                    MessageBox.Show(
                        this,
                        mensaje,
                        "Lote incorrecto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtLote.Focus();
                    txtLote.SelectAll();
                    return false;
                }

                txtLote.Text = loteNormalizado;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "No se pudo consultar el catálogo de claves de producto.\n" +
                    "No se guardó la etiqueta. Verifica la conexión y que " +
                    "el catálogo exista en EtiquetaPro.\n\n" +
                    "Detalle: " + ex.Message,
                    "Validación de lote",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private void FormCaptura_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.ETIQUETA_CREAR))
            {
                MessageBox.Show("No tiene permisos para capturar etiquetas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            if (!ValidarJornadaAbierta())
            {
                this.Close();
                return;
            }

            CargarCatalogos();
            LimpiarFormulario();
        }

        private bool ValidarJornadaAbierta()
        {
            try
            {
                _dbEtiquetaPro.ExecuteScalarInt("SELECT public.fn_cerrar_jornadas_vencidas()");
                string query = "SELECT id_jornada FROM public.jornada WHERE estado = 'ABIERTA' LIMIT 1";
                var dt = _dbEtiquetaPro.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    _idJornadaActual = Convert.ToInt64(dt.Rows[0]["id_jornada"]);
                    return true;
                }
                else
                {
                    MessageBox.Show("No hay ninguna jornada abierta.\nDebes abrir un turno antes de capturar etiquetas.", "Jornada Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar jornada: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void CargarCatalogos()
        {
            try
            {
                // 1. Cargar OPs desde Reporteo
                string qOPs = "SELECT DISTINCT \"Orden_Produccion\" FROM public.\"Detalles_OP\" WHERE \"Orden_Produccion\" IS NOT NULL ORDER BY \"Orden_Produccion\"";
                var dtOPs = _dbReporteo.ExecuteSelectQuery(qOPs);
                cmbOP.DataSource = dtOPs;
                cmbOP.DisplayMember = "Orden_Produccion";
                cmbOP.ValueMember = "Orden_Produccion";

                // 2. Cargar Usuarios desde Reporteo (Filtrados por Nivel)
                string qUsuarios = "SELECT \"ID_User\", \"Usuario\", \"Nivel\" FROM public.\"Usuarios\" WHERE \"Activo\" = true ORDER BY \"Usuario\"";
                var dtUsuarios = new DatabaseHelper(ConnectionProvider.CadenaEmpleados()).ExecuteSelectQuery(qUsuarios);

                DataView dvJefes = new DataView(dtUsuarios);
                dvJefes.RowFilter = "Nivel = 'Jefe de Turno'";
                cmbJefeTurno.DataSource = dvJefes;
                cmbJefeTurno.DisplayMember = "Usuario";
                cmbJefeTurno.ValueMember = "ID_User";

                DataView dvCoord = new DataView(dtUsuarios);
                dvCoord.RowFilter = "Nivel = 'Calidad'";
                cmbCoordinador.DataSource = dvCoord;
                cmbCoordinador.DisplayMember = "Usuario";
                cmbCoordinador.ValueMember = "ID_User";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar catálogos: " + ex.Message);
            }
        }

        private void LimpiarCalidad()
        {
            chkVerde.Checked = false;
            chkDetector.Checked = false;
            chkInsp.Checked = false;
            chkFEspec.Checked = false;
            chkRechazo.Checked = false;
        }

        private void ReiniciarDatosDelLote()
        {
            cmbOP.SelectedIndex = -1;
            cmbJefeTurno.SelectedIndex = -1;
            cmbCoordinador.SelectedIndex = -1;

            numCajon.Value = 1;
            numKg.Value = 0;
            numHumedad.Value = 0;

            dtpFechaElaboracion.Value = DateTime.Today;
            txtComentarios.Text = "";

            LimpiarCalidad();
            _versionActual = 0;
        }

        private void LimpiarFormulario()
        {
            _loteReferencia = "";
            txtLote.Text = "";

            ReiniciarDatosDelLote();

            txtLote.Focus();
        }
        private void ConfigurarPanelDetalleOP()
        {
            ClientSize = new Size(900, 680);
            AutoScroll = true;
            AutoScrollMinSize = new Size(880, 660);

            lbl_receta.AutoSize = false;
            lbl_receta.Location = new Point(20, 475);
            lbl_receta.Size = new Size(852, 28);
            lbl_receta.FontSize = MetroFramework.MetroLabelSize.Tall;
            lbl_receta.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            lbl_receta.UseCustomForeColor = true;
            lbl_receta.ForeColor = Color.FromArgb(30, 75, 110);
            lbl_receta.Text = "Información de la orden de producción";

            pnlDetalleOP = new Panel
            {
                Name = "pnlDetalleOP",
                Location = new Point(20, 508),
                Size = new Size(852, 145),
                BackColor = Color.FromArgb(242, 246, 250),
                BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                Padding = new Padding(8)
            };

            txtDetalleOP = new RichTextBox
            {
                Name = "txtDetalleOP",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = System.Windows.Forms.BorderStyle.None,
                BackColor = Color.FromArgb(242, 246, 250),
                ForeColor = Color.FromArgb(45, 55, 65),
                Font = new Font("Segoe UI", 9F),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                WordWrap = true,
                DetectUrls = false,
                HideSelection = false,
                TabStop = true
            };

            pnlDetalleOP.Controls.Add(txtDetalleOP);
            Controls.Add(pnlDetalleOP);

            MostrarMensajeDetalleOP(
                "Selecciona una orden de producción para consultar sus datos.");
        }

        private void MostrarMensajeDetalleOP(string mensaje)
        {
            txtDetalleOP.Clear();
            txtDetalleOP.SelectionColor = Color.FromArgb(100, 110, 120);
            txtDetalleOP.AppendText(mensaje);
        }



        private void MostrarDatosDetalleOP(DataTable datos)
        {
            txtDetalleOP.Clear();

            using (var normal = new Font("Segoe UI", 9F))
            using (var negrita = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    DataRow fila = datos.Rows[i];

                    if (i > 0)
                        txtDetalleOP.AppendText("\n\n");

                    if (datos.Rows.Count > 1)
                    {
                        txtDetalleOP.SelectionFont = negrita;
                        txtDetalleOP.SelectionColor = Color.FromArgb(30, 75, 110);
                        txtDetalleOP.AppendText(
                            "Registro " + (i + 1) + " de " + datos.Rows.Count + "\n");
                    }

                    // Se conserva el orden de los campos de la consulta.
                    string[][] renglones =
                    {
                new[] { "Orden de Producción", "Producto", "Medida" },
                new[] { "Descripción" },
                new[] { "Especificación" },
                new[] { "Ingredientes" },
                new[] { "Humedad", "Comercio", "Manzana" },
                new[] { "Analisis", "Área de Proceso", "OP de Origen" },
                new[] { "Destino", "Clasificación" }
            };

                    foreach (string[] renglon in renglones)
                    {
                        for (int campo = 0; campo < renglon.Length; campo++)
                        {
                            string columna = renglon[campo];

                            string valor = fila.IsNull(columna)
                                ? "—"
                                : Convert.ToString(fila[columna]);

                            // Evitar saltos adicionales dentro de cada dato.
                            valor = System.Text.RegularExpressions.Regex.Replace(
                                valor ?? "", @"\s+", " ").Trim();

                            if (valor.Length == 0)
                                valor = "—";

                            if (campo > 0)
                            {
                                txtDetalleOP.SelectionFont = normal;
                                txtDetalleOP.SelectionColor = Color.Silver;
                                txtDetalleOP.AppendText("   |   ");
                            }

                            string titulo = columna == "Orden de Producción"
                                ? "OP"
                                : columna == "Analisis" ? "Análisis" : columna;

                            txtDetalleOP.SelectionFont = negrita;
                            txtDetalleOP.SelectionColor =
                                Color.FromArgb(30, 75, 110);

                            txtDetalleOP.AppendText(titulo + ": ");

                            txtDetalleOP.SelectionFont = normal;
                            txtDetalleOP.SelectionColor =
                                Color.FromArgb(45, 55, 65);

                            txtDetalleOP.AppendText(valor);
                        }

                        txtDetalleOP.AppendText("\n");
                    }
                }
            }

            txtDetalleOP.SelectionStart = 0;
            txtDetalleOP.SelectionLength = 0;
            txtDetalleOP.ScrollToCaret();
        }

        // --- LÓGICA DE IMPRESIÓN ---
        private void ImprimirEtiqueta(string folio)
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

                // Formato para texto dentro de rectángulos
                StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // Márgenes y dimensiones
                float margenX = 20;
                float margenY = 20;
                float anchoTotal = 550;
                float anchoDerecha = 120;
                float anchoIzquierda = anchoTotal - anchoDerecha;

                // --- DIBUJO DEL ENCABEZADO (FOLIO) ---
                Rectangle rectFolio = new Rectangle((int)(margenX + anchoIzquierda), (int)margenY, (int)anchoDerecha, 30);
                g.DrawRectangle(penLinea, rectFolio);
                g.DrawString("Folio: " + folio, fontTextoBold, Brushes.Red, rectFolio, sfCenter);

                float y = margenY + 30;

                // --- DIBUJO DE LA CUADRÍCULA PRINCIPAL ---

                // Fila 1: Lote
                Rectangle rectLote = new Rectangle((int)margenX, (int)y, (int)anchoIzquierda, 50);
                g.DrawRectangle(penLinea, rectLote);
                g.DrawString("No. LOTE:  " + txtLote.Text.ToUpper(), fontTitulo, brushNegro, rectLote, sfLeft);

                // Recuadro de Color (Derecha)
                Rectangle rectColor = new Rectangle((int)(margenX + anchoIzquierda), (int)y, (int)anchoDerecha, 150);
                Color colorFondo = Color.White;

                // --- LÓGICA DE TEXTOS MÚLTIPLES PARA CALIDAD ---
                string textoCalidad = "";
                if (chkVerde.Checked) { colorFondo = Color.ForestGreen; textoCalidad = "APROBADO"; }
                else if (chkRechazo.Checked) { colorFondo = Color.Firebrick; textoCalidad = "RECHAZO"; }
                else
                {
                    // Si no es verde ni rojo, es amarillo. Concatenamos los que estén seleccionados.
                    colorFondo = Color.Khaki;
                    System.Collections.Generic.List<string> estatus = new System.Collections.Generic.List<string>();
                    if (chkDetector.Checked) estatus.Add("DETECTOR");
                    if (chkInsp.Checked) estatus.Add("INSPECCIÓN");
                    if (chkFEspec.Checked) estatus.Add("F. ESPEC");
                    textoCalidad = string.Join("\n", estatus); // Los unimos con un salto de línea
                }

                g.FillRectangle(new SolidBrush(colorFondo), rectColor);
                g.DrawRectangle(penLinea, rectColor);

                Brush brushCalidad = (chkVerde.Checked || chkRechazo.Checked) ? brushBlanco : brushNegro;

                // Usamos un StringFormat diferente para permitir múltiples líneas
                StringFormat sfMultiLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(textoCalidad, fontCalidad, brushCalidad, rectColor, sfMultiLine);

                y += 50;

                // Fila 2: Producto, Cantidad
                float anchoCol1 = anchoIzquierda / 2;
                float anchoCol2 = anchoIzquierda - anchoCol1;

                Rectangle rectProd = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectCant = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);

                g.DrawRectangle(penLinea, rectProd);
                g.DrawString("PRODUCTO:  " + cmbOP.Text, fontTextoBold, brushNegro, rectProd, sfLeft);

                g.DrawRectangle(penLinea, rectCant);
                g.DrawString("CANTIDAD:  " + numKg.Value.ToString("0.00") + " Kg", fontTextoBold, brushNegro, rectCant, sfLeft);

                y += 40;

                // Fila 3: Cajón, Humedad
                Rectangle rectCajon = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectHum = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);

                g.DrawRectangle(penLinea, rectCajon);
                g.DrawString("No. CAJÓN:  " + numCajon.Value.ToString(), fontTextoBold, brushNegro, rectCajon, sfLeft);

                g.DrawRectangle(penLinea, rectHum);
                g.DrawString("HUMEDAD:  " + numHumedad.Value.ToString("0.00") + " %", fontTextoBold, brushNegro, rectHum, sfLeft);

                y += 40;

                // Fila 4: Fecha, Turno
                Rectangle rectFecha = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectTurno = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);

                g.DrawRectangle(penLinea, rectFecha);
                g.DrawString("FECHA ELAB:  " + dtpFechaElaboracion.Value.ToString("dd/MM/yyyy"), fontTextoBold, brushNegro, rectFecha, sfLeft);

                g.DrawRectangle(penLinea, rectTurno);
                g.DrawString("TURNO:  1", fontTextoBold, brushNegro, rectTurno, sfLeft);

                y += 40;

                // Fila 5: Jefe Turno, Coordinador
                Rectangle rectJefe = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectCoord = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);

                g.DrawRectangle(penLinea, rectJefe);
                g.DrawString("JEFE TURNO:  " + cmbJefeTurno.Text, fontTextoBold, brushNegro, rectJefe, sfLeft);

                g.DrawRectangle(penLinea, rectCoord);
                g.DrawString("COORDINADOR:  " + cmbCoordinador.Text, fontTextoBold, brushNegro, rectCoord, sfLeft);

                y += 40;

                // Fila 6: Comentarios (Única definición)
                Rectangle rectComentarios = new Rectangle((int)margenX, (int)y, (int)anchoIzquierda, 50);
                g.DrawRectangle(penLinea, rectComentarios);

                StringFormat sfTop = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };
                g.DrawString("COMENTARIOS:  " + txtComentarios.Text, fontTexto, brushNegro, rectComentarios, sfTop);

                // --- NUEVO: RECUADRO BLANCO PARA CERRAR LA ETIQUETA ESTÉTICAMENTE ---
                float inicioBlancoY = margenY + 30 + 150;
                float altoBlanco = y - inicioBlancoY;

                Rectangle rectBlancoDerecha = new Rectangle((int)(margenX + anchoIzquierda), (int)inicioBlancoY, (int)anchoDerecha, (int)(altoBlanco + 50));
                g.FillRectangle(brushBlanco, rectBlancoDerecha);
                g.DrawRectangle(penLinea, rectBlancoDerecha);
                // --------------------------------------------------------------------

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

        private async void cmbOP_Detalle_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // Cada selección invalida las respuestas de selecciones anteriores.
            int solicitudActual = ++_solicitudDetalleOP;

            if (cmbOP.SelectedIndex < 0 ||
                cmbOP.SelectedValue == null ||
                cmbOP.SelectedValue == DBNull.Value ||
                cmbOP.SelectedValue is DataRowView)
            {
                lbl_receta.Text = "Información de la orden de producción";

                MostrarMensajeDetalleOP(
                    "Selecciona una orden de producción para consultar sus datos.");

                return;
            }

            // Mantener el tipo original del valor enlazado al ComboBox.
            object opSeleccionada = cmbOP.SelectedValue;
            string textoOP = Convert.ToString(opSeleccionada);

            lbl_receta.Text = "Información de la OP: " + textoOP;
            MostrarMensajeDetalleOP("Consultando información...");

            const string query = @"
        SELECT
            ""Orden_Produccion"" AS ""Orden de Producción"",
            ""Producto"",
            ""Medida"",
            ""Descripcion"" AS ""Descripción"",
            ""Especificacion"" AS ""Especificación"",
            ""Ingredientes"",
            ""Humedad"",
            ""Comercio"",
            ""Manzana"",
            ""Analisis"",
            ""Area_Proceso"" AS ""Área de Proceso"",
            ""OP_Origen"" AS ""OP de Origen"",
            ""Destino"",
            ""Clasificacion"" AS ""Clasificación""
        FROM public.""Detalles_OP""
        WHERE ""Orden_Produccion"" = @op
        ORDER BY ""ID_Dt_OP"" ASC;";

            try
            {
                using (var datos = new DataTable())
                {
                    // Conexión independiente para consultar sin bloquear la interfaz.
                    using (var conexion = new NpgsqlConnection(
                        ConnectionProvider.CadenaReporteo()))
                    {
                        await conexion.OpenAsync();

                        using (var comando = new NpgsqlCommand(query, conexion))
                        {
                            comando.CommandTimeout = 20;
                            comando.Parameters.AddWithValue("@op", opSeleccionada);

                            using (var lector = await comando.ExecuteReaderAsync())
                            {
                                for (int i = 0; i < lector.FieldCount; i++)
                                {
                                    datos.Columns.Add(
                                        lector.GetName(i),
                                        lector.GetFieldType(i));
                                }

                                while (await lector.ReadAsync())
                                {
                                    var valores = new object[lector.FieldCount];
                                    lector.GetValues(valores);
                                    datos.Rows.Add(valores);
                                }
                            }
                        }
                    }

                    // Evitar mostrar datos de otra OP si cambió la selección.
                    if (IsDisposed || Disposing ||
                        solicitudActual != _solicitudDetalleOP)
                    {
                        return;
                    }

                    if (datos.Rows.Count == 0)
                    {
                        MostrarMensajeDetalleOP(
                            "No se encontraron datos para la OP seleccionada.");
                        return;
                    }

                    MostrarDatosDetalleOP(datos);
                }
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing ||
                    solicitudActual != _solicitudDetalleOP)
                {
                    return;
                }

                MostrarMensajeDetalleOP(
                    "No se pudo consultar la información. " +
                    "Selecciona nuevamente la OP para reintentar.");

                MessageBox.Show(
                    this,
                    "Error al consultar la OP en Reporteo:\n\n" + ex.Message,
                    "Consulta de orden de producción",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void txtLote_Leave(object sender, EventArgs e)
        {
            RevisarCambioDeLote();
        }
        private void RevisarCambioDeLote()
        {
            string loteActual = txtLote.Text.Trim().ToUpperInvariant();

            if (string.Equals(
                loteActual,
                _loteReferencia,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            // Si ya había un lote, se reinician los datos para el nuevo.
            // En la primera captura no se borra lo que ya se haya llenado.
            if (!string.IsNullOrEmpty(_loteReferencia))
            {
                ReiniciarDatosDelLote();
            }

            _loteReferencia = loteActual;

            // Se conserva el nuevo lote escrito por el usuario.
            txtLote.Text = loteActual;
        }
        private void PrepararSiguienteEtiqueta()
        {
            _loteReferencia = txtLote.Text.Trim().ToUpperInvariant();

            // Conservamos lote, fecha, OP, jefe y coordinador.
            numKg.Value = 0;
            numHumedad.Value = 0;
            txtComentarios.Text = "";

            // Se conserva la limpieza de calidad que ya hacía tu formulario.
            LimpiarCalidad();
            _versionActual = 0;

            if (numCajon.Value < numCajon.Maximum)
            {
                numCajon.Value += 1;
            }
            else
            {
                MessageBox.Show(
                    this,
                    "Se alcanzó el número máximo de cajón permitido. " +
                    "Revisa el número antes de guardar otra etiqueta.",
                    "Número de cajón",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            numKg.Focus();
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (!ValidarLoteAntesDeGuardar())
                return;
            RevisarCambioDeLote();
            // --- VALIDACIÓN DE CAMPOS OBLIGATORIOS ---
            if (string.IsNullOrWhiteSpace(txtLote.Text) || cmbOP.SelectedValue == null ||
                cmbJefeTurno.SelectedValue == null || cmbCoordinador.SelectedValue == null)
            {
                MessageBox.Show("El Lote, la OP, el Jefe de Turno y el Coordinador son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numKg.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDACIÓN DE CALIDAD ---
            int cantidad = 0;
            if (chkVerde.Checked) cantidad++;
            if (chkRechazo.Checked) cantidad++;
            if (chkDetector.Checked) cantidad++;
            if (chkInsp.Checked) cantidad++;
            if (chkFEspec.Checked) cantidad++;

            if (cantidad == 0)
            {
                MessageBox.Show("Debes seleccionar al menos un estatus de calidad.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkVerde.Checked && (chkRechazo.Checked || chkDetector.Checked || chkInsp.Checked || chkFEspec.Checked))
            {
                MessageBox.Show("El estatus VERDE (Aprobado) es excluyente. No puedes combinarlo con otros.", "Validación de Calidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chkRechazo.Checked && (chkVerde.Checked || chkDetector.Checked || chkInsp.Checked || chkFEspec.Checked))
            {
                MessageBox.Show("El estatus RECHAZO (Rojo) es excluyente. No puedes combinarlo con otros.", "Validación de Calidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string razonRechazo = null;
            string ubicacionRechazo = null;

            if (chkRechazo.Checked)
            {
                using (var formulario = new FormRechazo())
                {
                    if (formulario.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    razonRechazo = formulario.RazonRechazo;
                    ubicacionRechazo = formulario.Ubicacion;
                }
            }

            try
            {
                // 1. CREAR EL BORRADOR EN LA BASE DE DATOS
                // Esto nos generará el folio (ej. PL-2026-000001) y el ID de la etiqueta.
                long idEtiqueta;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                {
                    conexion.Open();

                    using (var transaccion = conexion.BeginTransaction())
                    {
                        using (var comando = new NpgsqlCommand(
                            "SELECT public.fn_crear_borrador(@id_jornada, @id_usuario)",
                            conexion,
                            transaccion))
                        {
                            comando.Parameters.Add(
                                new NpgsqlParameter(
                                    "@id_jornada",
                                    NpgsqlTypes.NpgsqlDbType.Bigint)
                                {
                                    Value = _idJornadaActual
                                });

                            comando.Parameters.Add(
                                new NpgsqlParameter(
                                    "@id_usuario",
                                    NpgsqlTypes.NpgsqlDbType.Integer)
                                {
                                    Value = Sesion.Actual.IdUsuario
                                });

                            idEtiqueta = Convert.ToInt64(comando.ExecuteScalar());
                        }

                        // Aquí continúa el código existente:
                        // lista de calidades, string query y arreglo de parámetros p.

                        // Arreglo de IDs de Calidad
                        var calidades = new System.Collections.Generic.List<short>();
                        if (chkVerde.Checked) calidades.Add(1);
                        if (chkDetector.Checked) calidades.Add(2);
                        if (chkInsp.Checked) calidades.Add(3);
                        if (chkFEspec.Checked) calidades.Add(4);
                        if (chkRechazo.Checked) calidades.Add(5);

                        short[] arrayCalidades = calidades.ToArray();

                        // 2. GUARDAR LOS DATOS EN EL BORRADOR CREADO
                        string query = @"SELECT public.fn_guardar_etiqueta(
                    @id_etiqueta, @version, @lote, @op, @cajon, @kg, @humedad, @fecha, 
                    @id_jefe, @nombre_jefe, @id_coord, @nombre_coord, @comentarios, 
                    @calidades, @motivo, @id_usuario)";

                        var p = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@id_etiqueta", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEtiqueta }, // <-- Usamos el ID recién creado
                    new NpgsqlParameter("@version", NpgsqlTypes.NpgsqlDbType.Integer) { Value = _versionActual },
                    new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtLote.Text.Trim().ToUpper() },
                    new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbOP.Text },
                    new NpgsqlParameter("@cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = (int)numCajon.Value },
                    new NpgsqlParameter("@kg", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = numKg.Value },
                    new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = numHumedad.Value },
                    new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = dtpFechaElaboracion.Value.Date },
                    new NpgsqlParameter("@id_jefe", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cmbJefeTurno.SelectedValue },
                    new NpgsqlParameter("@nombre_jefe", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbJefeTurno.Text },
                    new NpgsqlParameter("@id_coord", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cmbCoordinador.SelectedValue },
                    new NpgsqlParameter("@nombre_coord", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbCoordinador.Text },
                    new NpgsqlParameter("@comentarios", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrWhiteSpace(txtComentarios.Text) ? (object)DBNull.Value : txtComentarios.Text.Trim() },
                    new NpgsqlParameter("@calidades", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Smallint) { Value = arrayCalidades },
                    new NpgsqlParameter("@motivo", NpgsqlTypes.NpgsqlDbType.Text) { Value = DBNull.Value },
                    new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                        };

                        using (var comandoGuardar = new NpgsqlCommand(
            query,
            conexion,
            transaccion))
                        {
                            comandoGuardar.Parameters.AddRange(p);
                            comandoGuardar.ExecuteScalar();
                        }

                        if (chkRechazo.Checked)
                        {
                            const string sqlRechazo = @"
                INSERT INTO public.etiqueta_rechazo_captura
                (
                    id_etiqueta,
                    razon_rechazo,
                    ubicacion,
                    creado_por
                )
                VALUES
                (
                    @id_etiqueta,
                    @razon,
                    @ubicacion,
                    @usuario
                );";

                            using (var comandoRechazo = new NpgsqlCommand(
                                sqlRechazo,
                                conexion,
                                transaccion))
                            {
                                comandoRechazo.Parameters.Add(
                                    new NpgsqlParameter(
                                        "@id_etiqueta",
                                        NpgsqlTypes.NpgsqlDbType.Bigint)
                                    {
                                        Value = idEtiqueta
                                    });

                                comandoRechazo.Parameters.Add(
                                    new NpgsqlParameter(
                                        "@razon",
                                        NpgsqlTypes.NpgsqlDbType.Text)
                                    {
                                        Value = razonRechazo
                                    });

                                comandoRechazo.Parameters.Add(
                                    new NpgsqlParameter(
                                        "@ubicacion",
                                        NpgsqlTypes.NpgsqlDbType.Text)
                                    {
                                        Value = ubicacionRechazo
                                    });

                                comandoRechazo.Parameters.Add(
                                    new NpgsqlParameter(
                                        "@usuario",
                                        NpgsqlTypes.NpgsqlDbType.Integer)
                                    {
                                        Value = Sesion.Actual.IdUsuario
                                    });

                                comandoRechazo.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();
                    }
                }

                // La transacción ya fue confirmada: la etiqueta está guardada.
                string folioGenerado = "";

                try
                {
                    const string qFolio =
                        "SELECT folio FROM public.etiqueta WHERE id_etiqueta = @id";

                    var dtFolio = _dbEtiquetaPro.ExecuteSelectQuery(
                        qFolio,
                        new NpgsqlParameter[]
                        {
            new NpgsqlParameter("@id", idEtiqueta)
                        });

                    if (dtFolio == null || dtFolio.Rows.Count == 0)
                    {
                        throw new InvalidOperationException(
                            "No se pudo recuperar el folio de la etiqueta.");
                    }

                    folioGenerado = dtFolio.Rows[0]["folio"].ToString();

                    // Imprimir antes de limpiar: la impresión lee los controles.
                    ImprimirEtiqueta(folioGenerado);

                    MessageBox.Show(
                        this,
                        $"¡Etiqueta guardada exitosamente!\nFolio: {folioGenerado}",
                        "Éxito",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception exImpresion)
                {
                    MessageBox.Show(
                        this,
                        "La etiqueta quedó guardada, pero no se pudo completar " +
                        "la consulta del folio o la impresión.\n\n" +
                        "No vuelvas a capturarla; puedes consultarla y reimprimirla." +
                        "\n\nDetalle: " + exImpresion.Message,
                        "Etiqueta guardada",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                finally
                {
                    PrepararSiguienteEtiqueta();
                }
            }
            catch (Exception ex)
            {
                string errorReal = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Error al guardar etiqueta:\n\n" + errorReal, "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}