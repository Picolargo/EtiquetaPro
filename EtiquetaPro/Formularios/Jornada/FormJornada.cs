using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Jornada
{
    public partial class FormJornada : MetroForm
    {
        private DatabaseHelper _db;
        private long _idJornadaActual = 0;

        public FormJornada()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
        }

        private void FormJornada_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.JORNADA_ABRIR))
            {
                MessageBox.Show("No tiene permisos para gestionar jornadas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            CargarTurnos();
            CargarJornadaActual();
            InicializarImpresionJornada();
        }
        private string ObtenerFolioHojaJornada(long idJornada)
        {
            if (!Sesion.HaySesion)
            {
                throw new InvalidOperationException(
                    "No hay una sesión activa.");
            }

            const string sql = @"
        SELECT public.fn_obtener_folio_hoja_jornada(
            @id_jornada,
            @id_usuario
        ) AS folio;";

            using (var resultado = _db.ExecuteSelectQuery(
                sql,
                new[]
                {
            new NpgsqlParameter(
                "@id_jornada",
                NpgsqlTypes.NpgsqlDbType.Bigint)
            {
                Value = idJornada
            },

            new NpgsqlParameter(
                "@id_usuario",
                NpgsqlTypes.NpgsqlDbType.Integer)
            {
                Value = Sesion.Actual.IdUsuario
            }
                }))
            {
                if (resultado == null ||
                    resultado.Rows.Count == 0 ||
                    resultado.Rows[0]["folio"] == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "No se pudo obtener el folio de la hoja.");
                }

                return resultado.Rows[0]["folio"].ToString();
            }
        }

        private void CargarTurnos()
        {
            try
            {
                string query = "SELECT id_turno, nombre, hora_inicio, hora_fin FROM public.turno_catalogo ORDER BY id_turno";
                var dt = _db.ExecuteSelectQuery(query);
                cmbTurno.DataSource = dt;
                cmbTurno.DisplayMember = "nombre";
                cmbTurno.ValueMember = "id_turno";

                TimeSpan horaActual = DateTime.Now.TimeOfDay;
                int turnoSugerido = -1;

                foreach (DataRow row in dt.Rows)
                {
                    TimeSpan inicio = (TimeSpan)row["hora_inicio"];
                    TimeSpan fin = (TimeSpan)row["hora_fin"];

                    if (fin < inicio)
                    {
                        if (horaActual >= inicio || horaActual <= fin) { turnoSugerido = Convert.ToInt32(row["id_turno"]); break; }
                    }
                    else
                    {
                        if (horaActual >= inicio && horaActual <= fin) { turnoSugerido = Convert.ToInt32(row["id_turno"]); break; }
                    }
                }

                if (turnoSugerido != -1) cmbTurno.SelectedValue = turnoSugerido;
                else cmbTurno.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar turnos: " + ex.Message);
            }
        }

        private void CargarJornadaActual()
        {
            try
            {
                _db.ExecuteScalarInt("SELECT public.fn_cerrar_jornadas_vencidas()");

                string query = @"SELECT id_jornada, id_turno, fecha_operativa, inicio_real, fin_real, estado 
                                 FROM public.jornada 
                                 WHERE estado = 'ABIERTA' LIMIT 1";
                var dt = _db.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    _idJornadaActual = Convert.ToInt64(row["id_jornada"]);

                    lblEstadoJornada.Text = "JORNADA ABIERTA";
                    lblEstadoJornada.ForeColor = Color.Green;

                    lblDetalleJornada.Text = $"Fecha: {Convert.ToDateTime(row["fecha_operativa"]).ToString("dd/MM/yyyy")}\n" +
                                             $"Inicio: {Convert.ToDateTime(row["inicio_real"]).ToLocalTime().ToString("hh:mm tt")}\n" +
                                             $"Fin estimado: {Convert.ToDateTime(row["fin_real"]).ToLocalTime().ToString("hh:mm tt")}";

                    btn_AbrirJornada.Enabled = false;
                    cmbTurno.Enabled = false;
                    btn_EditarHorario.Enabled = true;
                }
                else
                {
                    _idJornadaActual = 0;
                    lblEstadoJornada.Text = "SIN JORNADA ABIERTA";
                    lblEstadoJornada.ForeColor = Color.Red;
                    lblDetalleJornada.Text = "No hay ningún turno en curso. Abre una jornada para empezar a capturar.";

                    btn_AbrirJornada.Enabled = true;
                    cmbTurno.Enabled = true;
                    btn_EditarHorario.Enabled = false;
                }

                // Actualiza lblJornada de FormPrincipal en cuanto cambia el estado
                RefrescarPrincipal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar jornada: " + ex.Message);
            }
        }

        private void RefrescarPrincipal()
        {
            var principal = this.Owner as FormPrincipal;
            if (principal != null) principal.RefrescarJornada();
        }

        private void btn_ImprimirJornada_Click(object sender, EventArgs e)
        {
            ImprimirJornadaCerrada();
        }

        private void btn_Cerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Turno cuyo horario cubre la hora actual (misma regla que la
        /// sugerencia de cmbTurno en CargarTurnos, que no se modifica),
        /// o null si ninguno coincide ahora.
        /// </summary>
        private DataRow TurnoQueCorrespondeAhora()
        {
            string query = "SELECT id_turno, nombre, hora_inicio, hora_fin FROM public.turno_catalogo ORDER BY id_turno";
            var dt = _db.ExecuteSelectQuery(query);
            if (dt == null) return null;

            TimeSpan horaActual = DateTime.Now.TimeOfDay;

            foreach (DataRow row in dt.Rows)
            {
                TimeSpan inicio = (TimeSpan)row["hora_inicio"];
                TimeSpan fin = (TimeSpan)row["hora_fin"];

                bool corresponde = fin < inicio
                    ? (horaActual >= inicio || horaActual <= fin)
                    : (horaActual >= inicio && horaActual <= fin);

                if (corresponde) return row;
            }

            return null;
        }

        private void btn_AbrirJornada_Click(object sender, EventArgs e)
        {
            if (cmbTurno.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un turno primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            short idTurno = Convert.ToInt16(cmbTurno.SelectedValue);

            try
            {
                string qTurno = "SELECT nombre, hora_inicio, hora_fin, cruza_medianoche FROM public.turno_catalogo WHERE id_turno = @id";
                var dtTurno = _db.ExecuteSelectQuery(qTurno, new NpgsqlParameter[] { new NpgsqlParameter("@id", idTurno) });

                if (dtTurno != null && dtTurno.Rows.Count > 0)
                {
                    string nombreTurno = dtTurno.Rows[0]["nombre"].ToString();
                    TimeSpan horaInicioTurno = (TimeSpan)dtTurno.Rows[0]["hora_inicio"];
                    TimeSpan horaFinTurno = (TimeSpan)dtTurno.Rows[0]["hora_fin"];
                    bool cruzaMedianoche = Convert.ToBoolean(dtTurno.Rows[0]["cruza_medianoche"]);
                    TimeSpan horaActual = DateTime.Now.TimeOfDay;

                    bool turnoVencido = false;
                    if (!cruzaMedianoche)
                    {
                        if (horaActual > horaFinTurno) turnoVencido = true;
                    }
                    else
                    {
                        if (horaActual > horaFinTurno && horaActual < horaInicioTurno) turnoVencido = true;
                    }

                    if (turnoVencido)
                    {
                        MessageBox.Show($"No se puede abrir el turno \"{nombreTurno}\" porque su horario ya terminó.\n\n" +
                                        $"Horario: {horaInicioTurno.ToString(@"hh\:mm")} a {horaFinTurno.ToString(@"hh\:mm")}\n" +
                                        $"Hora actual: {horaActual.ToString(@"hh\:mm")}", "Turno Vencido", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    // Confirmación: si el turno elegido no es el que corresponde
                    // a esta hora (p. ej. se abre antes porque el turno anterior
                    // terminó temprano), se avisa qué turno corresponde y se pide
                    // confirmación. Si responde No no se hace nada y el usuario
                    // puede abrir el turno que corresponde.
                    DataRow turnoCorrespondiente = TurnoQueCorrespondeAhora();
                    int? idCorrespondiente = turnoCorrespondiente == null
                        ? (int?)null
                        : Convert.ToInt32(turnoCorrespondiente["id_turno"]);

                    if (idCorrespondiente != idTurno)
                    {
                        string mensajeConfirmacion = turnoCorrespondiente != null
                            ? $"El turno que corresponde ahora es el turno \"{turnoCorrespondiente["nombre"]}\" " +
                              $"({((TimeSpan)turnoCorrespondiente["hora_inicio"]).ToString(@"hh\:mm")} a {((TimeSpan)turnoCorrespondiente["hora_fin"]).ToString(@"hh\:mm")}).\n\n" +
                              $"Estás intentando abrir el turno \"{nombreTurno}\" antes de su horario.\n" +
                              "¿Estás seguro de abrirlo de todos modos?"
                            : $"Ningún turno coincide con el horario actual ({horaActual.ToString(@"hh\:mm")}).\n\n" +
                              $"¿Estás seguro de abrir el turno \"{nombreTurno}\" de todos modos?";

                        if (MessageBox.Show(this, mensajeConfirmacion, "Confirmar apertura de turno",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        {
                            return;
                        }
                    }
                }

                string query = "SELECT public.fn_abrir_jornada(@id_turno, @id_usuario, NULL, NULL)";
                var p = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@id_turno", NpgsqlTypes.NpgsqlDbType.Smallint) { Value = idTurno },
                    new NpgsqlParameter("@id_usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                };

                _db.ExecuteScalarInt(query, p);

                MessageBox.Show("Jornada abierta exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarJornadaActual();
                ActualizarEstadoImpresionJornada();
            }
            catch (Exception ex)
            {
                string errorReal = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Error al abrir jornada:\n\n" + errorReal, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_EditarHorario_Click(object sender, EventArgs e)
        {
            if (_idJornadaActual == 0) return;

            try
            {
                // Obtenemos los datos actuales de la jornada
                string qDatos = "SELECT fecha_operativa, inicio_real FROM public.jornada WHERE id_jornada = @id";
                var dt = _db.ExecuteSelectQuery(qDatos, new NpgsqlParameter[] { new NpgsqlParameter("@id", _idJornadaActual) });

                if (dt != null && dt.Rows.Count > 0)
                {
                    DateTime fechaOp = Convert.ToDateTime(dt.Rows[0]["fecha_operativa"]);
                    DateTime inicioReal = Convert.ToDateTime(dt.Rows[0]["inicio_real"]).ToLocalTime();

                    using (var frm = new FormEditarHorario(_idJornadaActual, fechaOp, inicioReal))
                    {
                        if (frm.ShowDialog(this) == DialogResult.OK)
                        {
                            MessageBox.Show("Horario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarJornadaActual(); // Recargamos para ver la nueva hora
                            ActualizarEstadoImpresionJornada();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir editor de horario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}