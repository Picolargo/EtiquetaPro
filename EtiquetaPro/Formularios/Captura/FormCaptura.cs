using System;
using System.Data;
using System.Drawing;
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
        private bool _validandoCajonYaCapturado;
        private string _loteReferencia = "";
        // true solo cuando la OP seleccionada está marcada en el catálogo
        // cat_op_semaforo: únicamente entonces se muestra y se pide el Semáforo.
        private bool _requiereSemaforo;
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

        // --- SEMÁFORO (solo cuando la OP lo requiere en cat_op_semaforo) ---

        private void cmbOP_Semaforo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarSemaforoSegunOP();
        }

        private void ActualizarSemaforoSegunOP()
        {
            try
            {
                _requiereSemaforo = CampoSemaforo.OpRequiereSemaforo(cmbOP.Text);
            }
            catch
            {
                // Si no se puede consultar el catálogo, el campo queda oculto;
                // al guardar se vuelve a consultar y ahí sí se avisa del error.
                _requiereSemaforo = false;
            }

            lblSemaforo.Visible = _requiereSemaforo;
            cmbSemaforo.Visible = _requiereSemaforo;

            if (!_requiereSemaforo)
            {
                cmbSemaforo.SelectedIndex = -1;
                cmbSemaforo.Text = string.Empty;
                ActualizarColorSemaforo();
            }
        }

        private void cmbSemaforo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarColorSemaforo();
        }

        private void ActualizarColorSemaforo()
        {
            string valor = CampoSemaforo.Normalizar(cmbSemaforo.Text);
            if (valor == CampoSemaforo.Verde)
            {
                cmbSemaforo.BackColor = Color.FromArgb(198, 239, 206);
                lblSemaforo.UseCustomForeColor = true;
                lblSemaforo.ForeColor = Color.DarkGreen;
            }
            else if (valor == CampoSemaforo.Rojo)
            {
                cmbSemaforo.BackColor = Color.FromArgb(255, 199, 206);
                lblSemaforo.UseCustomForeColor = true;
                lblSemaforo.ForeColor = Color.DarkRed;
            }
            else
            {
                cmbSemaforo.BackColor = Color.White;
                lblSemaforo.UseCustomForeColor = false;
            }
        }

        private string ValorSemaforoActual()
        {
            return _requiereSemaforo
                ? (CampoSemaforo.Normalizar(cmbSemaforo.Text) ?? string.Empty)
                : string.Empty;
        }

        private bool ValidarSemaforoAntesDeGuardar(out string semaforoValor)
        {
            semaforoValor = null;

            try
            {
                string mensaje;
                bool requiere;
                if (!CampoSemaforo.ValidarParaOp(
                    cmbOP.Text, cmbSemaforo.Text,
                    out semaforoValor, out requiere, out mensaje))
                {
                    _requiereSemaforo = requiere;
                    lblSemaforo.Visible = requiere;
                    cmbSemaforo.Visible = requiere;

                    MessageBox.Show(
                        this,
                        mensaje,
                        "Semáforo requerido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    cmbSemaforo.Focus();
                    return false;
                }

                _requiereSemaforo = requiere;
                if (requiere)
                    cmbSemaforo.Text = semaforoValor;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "No se pudo consultar el catálogo de OP con semáforo.\n" +
                    "No se guardó la etiqueta. Verifica la conexión.\n\n" +
                    "Detalle: " + ex.Message,
                    "Validación de semáforo",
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

            // Validar el cajón duplicado al dejar el lote, la OP y el número de
            // cajón (además se revisa al guardar). Se suscribe aquí para no tocar
            // el diseñador.
            numCajon.Leave += numCajon_Leave;
            cmbOP.Leave += cmbOP_Leave;

            // Al cambiar la OP se muestra/oculta el Semáforo según el catálogo por OP.
            cmbOP.SelectedIndexChanged += cmbOP_Semaforo_SelectedIndexChanged;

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

            _requiereSemaforo = false;
            lblSemaforo.Visible = false;
            cmbSemaforo.Visible = false;
            cmbSemaforo.SelectedIndex = -1;
            cmbSemaforo.Text = string.Empty;
            ActualizarColorSemaforo();

            numCajon.Value = 1;
            numKg.Value = 0;
            numHumedad.Value = 0;
            txtAW.Text = CampoAw.NoAplica;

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

        // --- LOGICA DE IMPRESION ---
        // Usa el dibujo compartido EtiquetaImpresion: PRODUCTO en celda grande
        // y letra grande en negritas, mas la fila Cajon | AW.
        private void ImprimirEtiqueta(string folio, decimal? aw)
        {
            var datos = new DatosEtiqueta
            {
                Folio = folio,
                Lote = txtLote.Text,
                Producto = cmbOP.Text,
                Cantidad = numKg.Value,
                Cajon = (int)numCajon.Value,
                Humedad = numHumedad.Value,
                Aw = aw,
                FechaElaboracion = dtpFechaElaboracion.Value,
                Turno = "1",
                JefeTurno = cmbJefeTurno.Text,
                InspectorCalidad = cmbCoordinador.Text,
                // Solo el usuario que ingresó con nivel SUPERVISOR (vacío en otro perfil).
                Supervisor = EtiquetaImpresion.SupervisorDeSesion(),
                Comentarios = txtComentarios.Text,
                // Semáforo solo cuando la OP lo requiere (si no, "" y no se imprime).
                Semaforo = ValorSemaforoActual()
            };
            datos.AsignarCalidad(chkVerde.Checked, chkRechazo.Checked, chkDetector.Checked, chkInsp.Checked, chkFEspec.Checked);
            EtiquetaImpresion.MostrarVistaPrevia(datos);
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
            CajonYaCapturadoAvisar();
        }

        private void numCajon_Leave(object sender, EventArgs e)
        {
            CajonYaCapturadoAvisar();
        }

        private void cmbOP_Leave(object sender, EventArgs e)
        {
            CajonYaCapturadoAvisar();
        }

        /// <summary>
        /// Revisa si el número de cajón ya fue capturado para el lote/OP de la
        /// jornada actual (p. ej. se cerró el formulario a mitad de la secuencia
        /// y al reabrir se intentó seguir desde un cajón anterior). Si ya existe,
        /// avisa con el folio guardado, asigna el siguiente cajón consecutivo
        /// (máximo capturado + 1) sin borrar lo ya llenado y devuelve true para
        /// que el llamador aborte el guardado. Las etiquetas anuladas, borrador
        /// o reemplazadas no cuentan como capturadas.
        /// </summary>
        private bool CajonYaCapturadoAvisar()
        {
            if (_validandoCajonYaCapturado) return false;

            string lote = txtLote.Text.Trim().ToUpperInvariant();
            // La OP se toma del valor seleccionado, no del texto visible del combo.
            string op = cmbOP.SelectedValue == null
                ? string.Empty
                : cmbOP.SelectedValue.ToString().Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(lote) || string.IsNullOrWhiteSpace(op) || _idJornadaActual <= 0)
                return false;

            int cajonActual = (int)numCajon.Value;

            try
            {
                _validandoCajonYaCapturado = true;

                string query = @"
                    SELECT e.folio, e.numero_cajon
                    FROM public.etiqueta e
                    JOIN public.lote l ON l.id_lote = e.id_lote
                    JOIN public.op o ON o.id_op = l.id_op
                    WHERE e.id_jornada = @id_jornada
                      AND UPPER(l.lote_codigo) = @lote
                      AND UPPER(o.op_codigo) = @op
                      AND e.estado_ciclo NOT IN ('BORRADOR', 'ANULADA', 'REEMPLAZADA')";

                var dt = _dbEtiquetaPro.ExecuteSelectQuery(query, new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_jornada", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = _idJornadaActual },
                    new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = lote },
                    new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = op }
                });

                if (dt == null) return false;

                string folioDuplicado = null;
                int maxCajon = 0;
                bool existe = false;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["numero_cajon"] == DBNull.Value) continue;

                    int numero = Convert.ToInt32(row["numero_cajon"]);
                    if (numero > maxCajon) maxCajon = numero;

                    if (numero == cajonActual)
                    {
                        existe = true;
                        folioDuplicado = row["folio"] == DBNull.Value ? null : row["folio"].ToString();
                    }
                }

                if (!existe) return false;

                int siguiente = maxCajon + 1;
                string siguienteTxt;
                if (siguiente <= numCajon.Maximum)
                {
                    numCajon.Value = siguiente;
                    siguienteTxt = "Se asignó automáticamente el siguiente cajón consecutivo: " + siguiente + ".";
                }
                else
                {
                    siguienteTxt = "Ya se alcanzó el número máximo de cajón permitido (" + numCajon.Maximum + ").";
                }

                string folioTxt = string.IsNullOrWhiteSpace(folioDuplicado)
                    ? string.Empty
                    : " Folio existente: " + folioDuplicado + ".";

                MessageBox.Show(this,
                    "El cajón " + cajonActual + " del lote " + lote + " (OP " + op + ") ya fue capturado." + folioTxt + "\n\n" +
                    siguienteTxt + "\n\n" +
                    "No es necesario volver a llenar los datos: verifica el nuevo número de cajón y continúa con la captura.",
                    "Cajón ya capturado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return true;
            }
            catch
            {
                // Si la consulta falla no se bloquea la captura: el guardado
                // volverá a validar y, si la BD no responde, fallará ahí.
                return false;
            }
            finally
            {
                _validandoCajonYaCapturado = false;
            }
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

            // Conservamos lote, fecha, OP, jefe, coordinador y semáforo.
            numKg.Value = 0;
            numHumedad.Value = 0;
            // El AW vuelve a N/A para la siguiente etiqueta (se teclea si aplica).
            txtAW.Text = CampoAw.NoAplica;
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
                MessageBox.Show("El Lote, la OP, el Jefe de Turno y el Inspector de Calidad son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Red de seguridad al guardar: si el cajón ya fue capturado, se avisa,
            // se salta al siguiente consecutivo y se conserva todo lo llenado.
            if (CajonYaCapturadoAvisar())
                return;

            if (numKg.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- VALIDACIÓN DE AW (número, o N/A = no aplica -> NULL) ---
            decimal? awValor;
            if (!CampoAw.TryParse(txtAW.Text, out awValor))
            {
                MessageBox.Show("El campo AW debe ser un número válido o 'N/A' (no aplica).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAW.Focus();
                txtAW.SelectAll();
                return;
            }
            txtAW.Text = CampoAw.Formatear(awValor);

            // --- VALIDACIÓN DE SEMÁFORO (solo si la OP lo requiere) ---
            string semaforoValor;
            if (!ValidarSemaforoAntesDeGuardar(out semaforoValor))
                return;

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
                    @id_etiqueta, @version, @lote, @op, @cajon, @kg, @humedad, @aw, @fecha,
                    @id_jefe, @nombre_jefe, @id_coord, @nombre_coord, @comentarios,
                    @calidades, @motivo, @id_usuario, @semaforo)";

                        var p = new NpgsqlParameter[]
                        {
                    new NpgsqlParameter("@id_etiqueta", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEtiqueta }, // <-- Usamos el ID recién creado
                    new NpgsqlParameter("@version", NpgsqlTypes.NpgsqlDbType.Integer) { Value = _versionActual },
                    new NpgsqlParameter("@lote", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = txtLote.Text.Trim().ToUpper() },
                    new NpgsqlParameter("@op", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbOP.Text },
                    new NpgsqlParameter("@cajon", NpgsqlTypes.NpgsqlDbType.Integer) { Value = (int)numCajon.Value },
                    new NpgsqlParameter("@kg", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = numKg.Value },
                    new NpgsqlParameter("@humedad", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = numHumedad.Value },
                    new NpgsqlParameter("@aw", NpgsqlTypes.NpgsqlDbType.Numeric) { Value = awValor.HasValue ? (object)awValor.Value : DBNull.Value },
                    new NpgsqlParameter("@fecha", NpgsqlTypes.NpgsqlDbType.Date) { Value = dtpFechaElaboracion.Value.Date },
                    new NpgsqlParameter("@id_jefe", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cmbJefeTurno.SelectedValue },
                    new NpgsqlParameter("@nombre_jefe", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbJefeTurno.Text },
                    new NpgsqlParameter("@id_coord", NpgsqlTypes.NpgsqlDbType.Integer) { Value = cmbCoordinador.SelectedValue },
                    new NpgsqlParameter("@nombre_coord", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = cmbCoordinador.Text },
                    new NpgsqlParameter("@comentarios", NpgsqlTypes.NpgsqlDbType.Text) { Value = string.IsNullOrWhiteSpace(txtComentarios.Text) ? (object)DBNull.Value : txtComentarios.Text.Trim() },
                    new NpgsqlParameter("@calidades", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Smallint) { Value = arrayCalidades },
                    new NpgsqlParameter("@motivo", NpgsqlTypes.NpgsqlDbType.Text) { Value = DBNull.Value },
                    new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario },
                    new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforoValor != null ? (object)semaforoValor : DBNull.Value }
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
                    ImprimirEtiqueta(folioGenerado, awValor);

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
