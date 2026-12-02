using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;

namespace EtiquetaPro.Formularios.Reportes
{
    /// <summary>
    /// Reporte para Almacén: rechazos y el tratamiento que Calidad les asignó.
    /// </summary>
    public partial class RptSeguimientoTratamientoControl : UserControl, IReporteControl
    {
        private readonly TratamientoService _servicio = new TratamientoService();
        private bool _cargando;

        public RptSeguimientoTratamientoControl()
        {
            InitializeComponent();
        }

        public void Cargar()
        {
            ConfigurarGrid();

            _cargando = true;
            try
            {
                DataTable turnos = _servicio.ObtenerTurnos();
                DataRow todos = turnos.NewRow();
                todos["id_turno"] = 0;
                todos["nombre"] = "(Todos)";
                turnos.Rows.InsertAt(todos, 0);
                cmbTurno.DisplayMember = "nombre";
                cmbTurno.ValueMember = "id_turno";
                cmbTurno.DataSource = turnos;
                cmbTurno.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar turnos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Todos los rechazos");
            cmbEstado.Items.Add("Con tratamiento");
            cmbEstado.Items.Add("Sin tratamiento (pendientes)");
            cmbEstado.SelectedIndex = 0;

            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            btn_Exportar.Visible = Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.REPORTE_EXPORTAR);
            _cargando = false;

            Buscar();
        }

        private static DataGridViewTextBoxColumn Col(string prop, string header, int width,
            string format = null, bool wrap = false)
        {
            var c = new DataGridViewTextBoxColumn
            {
                Name = prop,
                DataPropertyName = prop,
                HeaderText = header,
                Width = width,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                ReadOnly = true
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
            folio.Frozen = true;
            grid.Columns.Add(folio);
            grid.Columns.Add(Col("fecha_operativa", "Fecha", 90, "dd/MM/yyyy"));
            grid.Columns.Add(Col("turno_nombre", "Turno", 80));
            grid.Columns.Add(Col("lote_codigo", "Lote", 110));
            grid.Columns.Add(Col("op_codigo", "OP", 90));
            grid.Columns.Add(Col("numero_cajon", "Cajón", 70));
            grid.Columns.Add(Col("cantidad_kg", "Kg", 80, "N2"));
            grid.Columns.Add(Col("estado_ciclo", "Estado", 130));
            grid.Columns.Add(Col("razon_rechazo", "Razón de rechazo", 260, null, true));
            grid.Columns.Add(Col("ubicacion", "Ubicación", 180, null, true));
            grid.Columns.Add(Col("tratamiento", "Tratamiento", 300, null, true));
            grid.Columns.Add(Col("tratamiento_por", "Asignado por", 130));
            grid.Columns.Add(Col("tratamiento_en", "Fecha tratamiento", 140, "dd/MM/yyyy HH:mm"));

            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ScrollBars = ScrollBars.Both;
        }

        private void Buscar()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha inicial no puede ser mayor que la final.", "Filtro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? idTurno = null;
            if (cmbTurno.SelectedValue != null)
            {
                int t = Convert.ToInt32(cmbTurno.SelectedValue);
                if (t > 0) idTurno = t;
            }

            FiltroTratamiento filtro = FiltroTratamiento.Todos;
            if (cmbEstado.SelectedIndex == 1) filtro = FiltroTratamiento.ConTratamiento;
            else if (cmbEstado.SelectedIndex == 2) filtro = FiltroTratamiento.SinTratamiento;

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable dt = _servicio.Buscar(dtpDesde.Value, dtpHasta.Value, idTurno,
                    txtBuscar.Text, true, filtro);
                grid.DataSource = dt;

                int sin = 0;
                foreach (DataRow r in dt.Rows)
                    if (r["tratamiento"] == DBNull.Value && Convert.ToString(r["estado_ciclo"]) != "ANULADA") sin++;
                lblResumen.Text = dt.Rows.Count + " rechazos  |  " + sin + " sin tratamiento";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Buscar(); }
        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_cargando && IsHandleCreated) Buscar();
        }

        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "tratamiento") return;
            if (e.Value == null || e.Value == DBNull.Value || string.IsNullOrEmpty(Convert.ToString(e.Value)))
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 205);
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            _cargando = true;
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            cmbTurno.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            txtBuscar.Clear();
            _cargando = false;
            Buscar();
        }

        private void btn_Exportar_Click(object sender, EventArgs e)
        {
            ExcelExportador.ExportarConDialogo(FindForm(), grid, "Seguimiento",
                "Seguimiento de tratamiento de rechazos", "SeguimientoTratamiento");
        }
    }
}
