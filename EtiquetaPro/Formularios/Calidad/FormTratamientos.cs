using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;
using MetroFramework.Forms;

namespace EtiquetaPro.Formularios.Calidad
{
    /// <summary>
    /// Reporte de etiquetas para el usuario de Calidad: razón de rechazo, ubicación
    /// y captura del tratamiento.
    /// </summary>
    public partial class FormTratamientos : MetroForm
    {
        private readonly TratamientoService _servicio = new TratamientoService();
        private bool _cargandoFiltros;

        public FormTratamientos()
        {
            InitializeComponent();
        }

        private void FormTratamientos_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.TRATAMIENTO_GESTIONAR))
            {
                MessageBox.Show("No tienes permisos para gestionar tratamientos.", "Acceso Denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            btn_Exportar.Visible = Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.REPORTE_EXPORTAR);

            ConfigurarGrid();
            CargarTurnos();

            _cargandoFiltros = true;
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
            _cargandoFiltros = false;

            Buscar();
        }

        private void CargarTurnos()
        {
            try
            {
                DataTable dt = _servicio.ObtenerTurnos();
                DataRow todos = dt.NewRow();
                todos["id_turno"] = 0;
                todos["nombre"] = "(Todos)";
                dt.Rows.InsertAt(todos, 0);

                _cargandoFiltros = true;
                cmbTurno.DisplayMember = "nombre";
                cmbTurno.ValueMember = "id_turno";
                cmbTurno.DataSource = dt;
                cmbTurno.SelectedIndex = 0;
                _cargandoFiltros = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar turnos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataGridViewTextBoxColumn Col(string prop, string header, int width,
            string format = null, bool wrap = false)
        {
            var c = new DataGridViewTextBoxColumn
            {
                Name = prop,
                DataPropertyName = prop,
                HeaderText = header,
                Width = width,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            };
            if (format != null) c.DefaultCellStyle.Format = format;
            if (wrap) c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            return c;
        }

        private void ConfigurarGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.Columns.Clear();

            

            var folio = Col("folio", "Folio", 120);
            folio.Frozen = true; // se queda fija al desplazar horizontalmente
            grid.Columns.Add(folio);
            grid.Columns.Add(Col("fecha_operativa", "Fecha", 90, "dd/MM/yyyy"));
            grid.Columns.Add(Col("turno_nombre", "Turno", 80));
            grid.Columns.Add(Col("lote_codigo", "Lote", 110));
            grid.Columns.Add(Col("op_codigo", "OP", 90));
            grid.Columns.Add(Col("numero_cajon", "Cajón", 70));
            grid.Columns.Add(Col("cantidad_kg", "Kg", 80, "N2"));
            grid.Columns.Add(Col("humedad", "Humedad", 80));
            grid.Columns.Add(Col("calidad_grupo", "Calidad", 90));
            grid.Columns.Add(Col("estado_ciclo", "Estado", 130));
            grid.Columns.Add(Col("jefe_turno_nombre", "Jefe de turno", 160));
            grid.Columns.Add(Col("coordinador_nombre", "Coordinador", 160));
            grid.Columns.Add(Col("razon_rechazo", "Razón de rechazo", 260, null, true));
            grid.Columns.Add(Col("ubicacion", "Ubicación", 180, null, true));
            grid.Columns.Add(Col("tratamiento", "Tratamiento", 300, null, true));
            grid.Columns.Add(Col("tratamiento_por", "Tratamiento por", 130));
            grid.Columns.Add(Col("tratamiento_en", "Fecha tratamiento", 140, "dd/MM/yyyy HH:mm"));
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "id_etiqueta", DataPropertyName = "id_etiqueta", Visible = false });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "es_rechazo", DataPropertyName = "es_rechazo", Visible = false });

            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ScrollBars = ScrollBars.Both;
        }

        private FiltroTratamiento FiltroActual()
        {
            return chkSinTratamiento.Checked ? FiltroTratamiento.SinTratamiento : FiltroTratamiento.Todos;
        }

        private void Buscar()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la final.", "Filtro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long? idSel = IdSeleccionado();
            int? idTurno = null;
            if (cmbTurno.SelectedValue != null)
            {
                int t = Convert.ToInt32(cmbTurno.SelectedValue);
                if (t > 0) idTurno = t;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable dt = _servicio.Buscar(dtpDesde.Value, dtpHasta.Value, idTurno,
                    txtBuscar.Text, chkSoloRechazos.Checked, FiltroActual());

                grid.DataSource = dt;

                int pendientes = 0;
                foreach (DataRow r in dt.Rows)
                {
                    if (Convert.ToBoolean(r["es_rechazo"]) && r["tratamiento"] == DBNull.Value
                        && Convert.ToString(r["estado_ciclo"]) != "ANULADA")
                        pendientes++;
                }
                lblResumen.Text = dt.Rows.Count + " etiquetas  |  " + pendientes + " rechazos sin tratamiento";

                if (idSel.HasValue)
                {
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (Convert.ToInt64(row.Cells["id_etiqueta"].Value) == idSel.Value)
                        {
                            row.Selected = true;
                            grid.CurrentCell = row.Cells["folio"];
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar etiquetas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private long? IdSeleccionado()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Cells["id_etiqueta"].Value == null) return null;
            return Convert.ToInt64(grid.CurrentRow.Cells["id_etiqueta"].Value);
        }

        private void EditarTratamiento()
        {
            DataGridViewRow row = grid.CurrentRow;
            if (row == null) return;

            bool esRechazo = row.Cells["es_rechazo"].Value != null
                && Convert.ToBoolean(row.Cells["es_rechazo"].Value);
            if (!esRechazo)
            {
                MessageBox.Show("Solo las etiquetas rechazadas llevan tratamiento.", "Tratamiento",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            long id = Convert.ToInt64(row.Cells["id_etiqueta"].Value);
            string folio = Convert.ToString(row.Cells["folio"].Value);

            using (var dlg = new FormTratamientoDialog(
                folio,
                Convert.ToString(row.Cells["razon_rechazo"].Value),
                Convert.ToString(row.Cells["ubicacion"].Value),
                Convert.ToString(row.Cells["tratamiento"].Value)))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _servicio.GuardarTratamiento(id, dlg.Tratamiento, Sesion.Actual.IdUsuario);
                    Buscar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo guardar el tratamiento: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ---------------- Eventos ----------------

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Buscar(); }
        }

        private void chkFiltro_CheckedChanged(object sender, EventArgs e)
        {
            if (!_cargandoFiltros && IsHandleCreated) Buscar();
        }

        private void grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditarTratamiento();
        }

        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = grid.Rows[e.RowIndex];
            string col = grid.Columns[e.ColumnIndex].Name;

            if (col == "calidad_grupo")
            {
                string c = Convert.ToString(e.Value);
                if (c == "VERDE") { e.CellStyle.BackColor = Color.FromArgb(198, 239, 206); e.CellStyle.ForeColor = Color.FromArgb(0, 97, 0); }
                else if (c == "ROJO") { e.CellStyle.BackColor = Color.FromArgb(255, 199, 206); e.CellStyle.ForeColor = Color.FromArgb(156, 0, 6); }
                else if (c == "AMARILLO") { e.CellStyle.BackColor = Color.FromArgb(255, 235, 156); e.CellStyle.ForeColor = Color.FromArgb(156, 101, 0); }
            }
            else if (col == "tratamiento")
            {
                bool esRechazo = row.Cells["es_rechazo"].Value != null
                    && Convert.ToBoolean(row.Cells["es_rechazo"].Value);
                if (!esRechazo)
                    e.CellStyle.BackColor = Color.FromArgb(240, 240, 240);
                else if (e.Value == null || e.Value == DBNull.Value || string.IsNullOrEmpty(Convert.ToString(e.Value)))
                    e.CellStyle.BackColor = Color.FromArgb(255, 243, 205); // pendiente
            }
        }

        private void btn_Exportar_Click(object sender, EventArgs e)
        {
            ExcelExportador.ExportarConDialogo(this, grid, "Tratamientos",
                "Etiquetas - rechazos y tratamientos", "Tratamientos");
        }

        private void btn_Tratamiento_Click(object sender, EventArgs e)
        {
            EditarTratamiento();
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            _cargandoFiltros = true;
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
            cmbTurno.SelectedIndex = 0;
            txtBuscar.Clear();
            chkSinTratamiento.Checked = false;
            chkSoloRechazos.Checked = false;
            _cargandoFiltros = false;
            Buscar();
        }
    }
}
