using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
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
        // Supervisor que imprimió originalmente (etiqueta.creado_por, inmutable en BD).
        // Se muestra en solo lectura y se imprime tal cual: corregir nunca lo cambia,
        // para no perder la trazabilidad.
        private string _supervisorOriginal;
        private string _calidadGrupo;
        private int _idJefeTurno;
        private int _idCoordinador;
        private int _idJornadaActual; // Se necesita para la impresión (Turno)
        // true solo cuando la OP está marcada en cat_op_semaforo: únicamente
        // entonces se muestra y se pide el Semáforo.
        private bool _requiereSemaforo;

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

        private void FormCorreccionEtiqueta_Load(object sender, EventArgs e)
        {
            // Al cambiar la OP se muestra/oculta el Semáforo según el catálogo por OP.
            cmbOP.SelectedIndexChanged += cmbOP_Semaforo_SelectedIndexChanged;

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
                    e.cantidad_kg, e.humedad, e.aw, e.semaforo, e.fecha_elaboracion,
                    e.id_jefe_turno, e.jefe_turno_nombre, 
                    e.id_coordinador_calidad, e.coordinador_nombre, 
                    e.calidad_grupo, e.comentarios,
                    e.creado_por, u_sup.usuario AS supervisor_nombre,
                    md.nombre AS motivo_nombre, dev.detalle AS devolucion_detalle
                FROM public.etiqueta e
                LEFT JOIN public.lote l ON l.id_lote = e.id_lote
                LEFT JOIN public.op o ON o.id_op = l.id_op
                LEFT JOIN public.usuario_ref u_sup ON u_sup.id_usuario = e.creado_por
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
            txtAW.Text = CampoAw.Formatear(CampoAw.DesdeBd(row["aw"]));
            dtpFechaElaboracion.Value = Convert.ToDateTime(row["fecha_elaboracion"]);
            txtComentarios.Text = row["comentarios"].ToString();

            _idJefeTurno = Convert.ToInt32(row["id_jefe_turno"]);
            _jefeTurnoNombre = row["jefe_turno_nombre"].ToString();
            cmbJefeTurno.SelectedValue = _idJefeTurno;

            _idCoordinador = Convert.ToInt32(row["id_coordinador_calidad"]);
            _coordinadorNombre = row["coordinador_nombre"].ToString();
            cmbCoordinador.SelectedValue = _idCoordinador;

            // Supervisor original (solo lectura): viene de etiqueta.creado_por y
            // no se puede editar ni se reemplaza por quien está corrigiendo.
            _supervisorOriginal = row["supervisor_nombre"] == DBNull.Value
                ? string.Empty
                : row["supervisor_nombre"].ToString();
            txtSupervisor.Text = _supervisorOriginal;

            // Semáforo guardado: se muestra (y se puede corregir) solo si la OP lo requiere.
            ActualizarSemaforoSegunOP();
            if (_requiereSemaforo)
            {
                cmbSemaforo.Text = CampoSemaforo.DesdeBd(row["semaforo"]);
                ActualizarColorSemaforo();
            }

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
                // Trazabilidad: siempre el supervisor que imprimió originalmente,
                // nunca el usuario que está corrigiendo (Sesion.Actual).
                Supervisor = _supervisorOriginal,
                Comentarios = txtComentarios.Text,
                // Semáforo solo cuando la OP lo requiere (si no, "" y no se imprime).
                Semaforo = ValorSemaforoActual()
            };
            datos.AsignarCalidad(chkVerde.Checked, chkRechazo.Checked, chkDetector.Checked, chkInsp.Checked, chkFEspec.Checked);
            EtiquetaImpresion.MostrarVistaPrevia(datos);
        }


        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (!ValidarLoteAntesDeGuardar())
                return;
            // Validaciones (idénticas a FormCaptura)
            if (string.IsNullOrWhiteSpace(txtLote.Text) || string.IsNullOrWhiteSpace(cmbOP.Text) ||
                cmbJefeTurno.SelectedValue == null || cmbCoordinador.SelectedValue == null)
            {
                MessageBox.Show("El Lote, la OP, el Jefe de Turno y el Inspector de Calidad son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                    @id_etiqueta, @version, @lote, @op, @cajon, @kg, @humedad, @aw, @fecha,
                    @id_jefe, @nombre_jefe, @id_coord, @nombre_coord, @comentarios,
                    @calidades, @motivo, @id_usuario, @semaforo)";

                var p = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_etiqueta", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = _idEtiqueta },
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
                    new NpgsqlParameter("@motivo", NpgsqlTypes.NpgsqlDbType.Text) { Value = txtMotivoCorreccion.Text.Trim() },
                    new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario },
                    new NpgsqlParameter("@semaforo", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = semaforoValor != null ? (object)semaforoValor : DBNull.Value }
                };

                int nuevaVersion = _dbEtiquetaPro.ExecuteScalarInt(query, p);

                // 2. Imprimir Etiqueta Física (GDI+)
                ImprimirEtiqueta(_folio, awValor);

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
