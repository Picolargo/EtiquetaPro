using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Supervisor
{
    public partial class FormCorreccionEtiqueta : MetroForm
    {
        private readonly long _idEtiqueta;
        private readonly int _versionActual;
        private readonly SupervisorService _supervisorService;
        private DatabaseHelper _dbEtiquetaPro;
        private DatabaseHelper _dbReporteo;

        private string _folio;
        private string _jefeTurnoNombre;
        private string _coordinadorNombre;
        private string _calidadGrupo;
        private int _idJefeTurno;
        private int _idCoordinador;
        private int _idJornadaActual; // Se necesita para la impresión (Turno)

        public FormCorreccionEtiqueta(long idEtiqueta, int versionActual)
        {
            InitializeComponent();
            _idEtiqueta = idEtiqueta;
            _versionActual = versionActual;
            _supervisorService = new SupervisorService();
            _dbEtiquetaPro = new DatabaseHelper(ConnectionProvider.CadenaEtiquetaPro());
            _dbReporteo = new DatabaseHelper(ConnectionProvider.CadenaReporteo());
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

        private void FormCorreccionEtiqueta_Load(object sender, EventArgs e)
        {
            CargarCatalogos();
            CargarDatosEtiqueta();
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

        private void CargarDatosEtiqueta()
        {
            string query = @"
                SELECT 
                    e.folio, e.id_jornada, l.lote_codigo, o.op_codigo, e.numero_cajon, 
                    e.cantidad_kg, e.humedad, e.fecha_elaboracion,
                    e.id_jefe_turno, e.jefe_turno_nombre, 
                    e.id_coordinador_calidad, e.coordinador_nombre, 
                    e.calidad_grupo, e.comentarios,
                    md.nombre AS motivo_nombre, dev.detalle AS devolucion_detalle
                FROM public.etiqueta e
                LEFT JOIN public.lote l ON l.id_lote = e.id_lote
                LEFT JOIN public.op o ON o.id_op = l.id_op
                JOIN public.devolucion dev ON dev.id_etiqueta = e.id_etiqueta AND dev.resuelta_en IS NULL
                JOIN public.motivo_devolucion md ON md.id_motivo = dev.id_motivo
                WHERE e.id_etiqueta = @id_etiqueta";

            var dt = _dbEtiquetaPro.ExecuteSelectQuery(query, new NpgsqlParameter[] {
                new NpgsqlParameter("@id_etiqueta", _idEtiqueta)
            });

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron datos de la etiqueta o ya fue resuelta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            var row = dt.Rows[0];
            _folio = row["folio"].ToString();
            _idJornadaActual = Convert.ToInt32(row["id_jornada"]);

            lblFolio.Text = "Folio: " + _folio;
            lblMotivoDevuelto.Text = "Motivo devolución: " + row["motivo_nombre"].ToString();

            // Llenar campos
            txtLote.Text = row["lote_codigo"].ToString();
            cmbOP.Text = row["op_codigo"].ToString();
            numCajon.Value = Convert.ToDecimal(row["numero_cajon"]);
            numKg.Value = Convert.ToDecimal(row["cantidad_kg"]);
            numHumedad.Value = Convert.ToDecimal(row["humedad"]);
            dtpFechaElaboracion.Value = Convert.ToDateTime(row["fecha_elaboracion"]);
            txtComentarios.Text = row["comentarios"].ToString();

            _idJefeTurno = Convert.ToInt32(row["id_jefe_turno"]);
            _jefeTurnoNombre = row["jefe_turno_nombre"].ToString();
            cmbJefeTurno.SelectedValue = _idJefeTurno;

            _idCoordinador = Convert.ToInt32(row["id_coordinador_calidad"]);
            _coordinadorNombre = row["coordinador_nombre"].ToString();
            cmbCoordinador.SelectedValue = _idCoordinador;

            _calidadGrupo = row["calidad_grupo"].ToString();
            MarcarCalidadOriginal();
        }

        private void MarcarCalidadOriginal()
        {
            // Consultamos los IDs de calidad guardados en etiqueta_calidad
            string q = "SELECT id_calidad FROM public.etiqueta_calidad WHERE id_etiqueta = @id";
            var dt = _dbEtiquetaPro.ExecuteSelectQuery(q, new NpgsqlParameter[] { new NpgsqlParameter("@id", _idEtiqueta) });

            foreach (DataRow r in dt.Rows)
            {
                short idCal = Convert.ToInt16(r["id_calidad"]);
                if (idCal == 1) chkVerde.Checked = true;
                if (idCal == 2) chkDetector.Checked = true;
                if (idCal == 3) chkInsp.Checked = true;
                if (idCal == 4) chkFEspec.Checked = true;
                if (idCal == 5) chkRechazo.Checked = true;
            }
        }

        // --- LÓGICA DE IMPRESIÓN (Copiada de FormCaptura) ---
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

                StringFormat sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                StringFormat sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                float margenX = 20;
                float margenY = 20;
                float anchoTotal = 550;
                float anchoDerecha = 120;
                float anchoIzquierda = anchoTotal - anchoDerecha;

                // Folio
                Rectangle rectFolio = new Rectangle((int)(margenX + anchoIzquierda), (int)margenY, (int)anchoDerecha, 30);
                g.DrawRectangle(penLinea, rectFolio);
                g.DrawString("Folio: " + folio, fontTextoBold, Brushes.Red, rectFolio, sfCenter);

                float y = margenY + 30;

                // Lote
                Rectangle rectLote = new Rectangle((int)margenX, (int)y, (int)anchoIzquierda, 50);
                g.DrawRectangle(penLinea, rectLote);
                g.DrawString("No. LOTE:  " + txtLote.Text.ToUpper(), fontTitulo, brushNegro, rectLote, sfLeft);

                // Calidad (Recuadro Color)
                Rectangle rectColor = new Rectangle((int)(margenX + anchoIzquierda), (int)y, (int)anchoDerecha, 150);
                Color colorFondo = Color.White;
                string textoCalidad = "";

                if (chkVerde.Checked) { colorFondo = Color.ForestGreen; textoCalidad = "APROBADO"; }
                else if (chkRechazo.Checked) { colorFondo = Color.Firebrick; textoCalidad = "RECHAZO"; }
                else
                {
                    colorFondo = Color.Khaki;
                    System.Collections.Generic.List<string> estatus = new System.Collections.Generic.List<string>();
                    if (chkDetector.Checked) estatus.Add("DETECTOR");
                    if (chkInsp.Checked) estatus.Add("INSPECCIÓN");
                    if (chkFEspec.Checked) estatus.Add("F. ESPEC");
                    textoCalidad = string.Join("\n", estatus);
                }

                g.FillRectangle(new SolidBrush(colorFondo), rectColor);
                g.DrawRectangle(penLinea, rectColor);
                Brush brushCalidad = (chkVerde.Checked || chkRechazo.Checked) ? brushBlanco : brushNegro;
                StringFormat sfMultiLine = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(textoCalidad, fontCalidad, brushCalidad, rectColor, sfMultiLine);

                y += 50;

                // Producto, Cantidad
                float anchoCol1 = anchoIzquierda / 2;
                float anchoCol2 = anchoIzquierda - anchoCol1;

                Rectangle rectProd = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectCant = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectProd);
                g.DrawString("PRODUCTO:  " + cmbOP.Text, fontTextoBold, brushNegro, rectProd, sfLeft);
                g.DrawRectangle(penLinea, rectCant);
                g.DrawString("CANTIDAD:  " + numKg.Value.ToString("0.00") + " Kg", fontTextoBold, brushNegro, rectCant, sfLeft);

                y += 40;

                // Cajón, Humedad
                Rectangle rectCajon = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectHum = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectCajon);
                g.DrawString("No. CAJÓN:  " + numCajon.Value.ToString(), fontTextoBold, brushNegro, rectCajon, sfLeft);
                g.DrawRectangle(penLinea, rectHum);
                g.DrawString("HUMEDAD:  " + numHumedad.Value.ToString("0.00") + " %", fontTextoBold, brushNegro, rectHum, sfLeft);

                y += 40;

                // Fecha, Turno (Turno fijo 1 por simplicidad, o podrías consultarlo)
                Rectangle rectFecha = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectTurno = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectFecha);
                g.DrawString("FECHA ELAB:  " + dtpFechaElaboracion.Value.ToString("dd/MM/yyyy"), fontTextoBold, brushNegro, rectFecha, sfLeft);
                g.DrawRectangle(penLinea, rectTurno);
                g.DrawString("TURNO:  1", fontTextoBold, brushNegro, rectTurno, sfLeft);

                y += 40;

                // Jefe, Coordinador
                Rectangle rectJefe = new Rectangle((int)margenX, (int)y, (int)anchoCol1, 40);
                Rectangle rectCoord = new Rectangle((int)(margenX + anchoCol1), (int)y, (int)anchoCol2, 40);
                g.DrawRectangle(penLinea, rectJefe);
                g.DrawString("JEFE TURNO:  " + cmbJefeTurno.Text, fontTextoBold, brushNegro, rectJefe, sfLeft);
                g.DrawRectangle(penLinea, rectCoord);
                g.DrawString("COORDINADOR:  " + cmbCoordinador.Text, fontTextoBold, brushNegro, rectCoord, sfLeft);

                y += 40;

                // Comentarios
                Rectangle rectComentarios = new Rectangle((int)margenX, (int)y, (int)anchoIzquierda, 50);
                g.DrawRectangle(penLinea, rectComentarios);
                StringFormat sfTop = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };
                g.DrawString("COMENTARIOS:  " + txtComentarios.Text, fontTexto, brushNegro, rectComentarios, sfTop);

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

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.ShowDialog();
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (!ValidarLoteAntesDeGuardar())
                return;
            // Validaciones (idénticas a FormCaptura)
            if (string.IsNullOrWhiteSpace(txtLote.Text) || string.IsNullOrWhiteSpace(cmbOP.Text) ||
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

            if (string.IsNullOrWhiteSpace(txtMotivoCorreccion.Text))
            {
                MessageBox.Show("Debes indicar el motivo de la corrección.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de Calidad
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
                MessageBox.Show("El estatus VERDE (Aprobado) es excluyente.", "Validación de Calidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chkRechazo.Checked && (chkVerde.Checked || chkDetector.Checked || chkInsp.Checked || chkFEspec.Checked))
            {
                MessageBox.Show("El estatus RECHAZO (Rojo) es excluyente.", "Validación de Calidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Arreglo de Calidades
                var calidades = new System.Collections.Generic.List<short>();
                if (chkVerde.Checked) calidades.Add(1);
                if (chkDetector.Checked) calidades.Add(2);
                if (chkInsp.Checked) calidades.Add(3);
                if (chkFEspec.Checked) calidades.Add(4);
                if (chkRechazo.Checked) calidades.Add(5);
                short[] arrayCalidades = calidades.ToArray();

                // 1. Guardar Etiqueta (Versión 2)
                string query = @"SELECT public.fn_guardar_etiqueta(
                    @id_etiqueta, @version, @lote, @op, @cajon, @kg, @humedad, @fecha, 
                    @id_jefe, @nombre_jefe, @id_coord, @nombre_coord, @comentarios, 
                    @calidades, @motivo, @id_usuario)";

                var p = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_etiqueta", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = _idEtiqueta },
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
                    new NpgsqlParameter("@motivo", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtMotivoCorreccion.Text.Trim() },
                    new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                };

                int nuevaVersion = _dbEtiquetaPro.ExecuteScalarInt(query, p);

                // 2. Imprimir Etiqueta Física (GDI+)
                ImprimirEtiqueta(_folio);

                // 3. Registrar Impresión en BD
                string qImpresion = @"SELECT public.fn_registrar_impresion(
                    @id_etiqueta, NULL, 'Reimpresión por corrección', 'Epson CW-C4000', 
                    'ENVIADO_A_COLA', NULL, @id_usuario)";

                _dbEtiquetaPro.ExecuteScalarInt(qImpresion, new NpgsqlParameter[] {
                    new NpgsqlParameter("@id_etiqueta", _idEtiqueta),
                    new NpgsqlParameter("@id_usuario", Sesion.Actual.IdUsuario)
                });

                // 4. Liberar a Revisión
                _supervisorService.ReenviarARevision(_idEtiqueta, Sesion.Actual.IdUsuario);

                MessageBox.Show($"Etiqueta {_folio} corregida, reimpresa y liberada a Almacén.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show($"Error de base de datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}