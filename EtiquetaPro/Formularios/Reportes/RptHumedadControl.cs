using System;
using System.Data;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;

namespace EtiquetaPro.Formularios.Reportes
{
    /// <summary>
    /// Reporte de humedad por cajón, OP y turno (Administrador y Calidad).
    /// Arriba el resumen por fecha/turno/OP; abajo el detalle por cajón.
    /// </summary>
    public partial class RptHumedadControl : UserControl, IReporteControl
    {
        private readonly AnalisisService _servicio = new AnalisisService();
        private bool _cargando;

        public RptHumedadControl()
        {
            InitializeComponent();
            gridDetalle.CellFormatting += gridDetalle_CellFormatting;
        }

        // En la columna AW, NULL se muestra como "N/A".
        private void gridDetalle_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
            if (!string.Equals(gridDetalle.Columns[e.ColumnIndex].Name, "aw", StringComparison.OrdinalIgnoreCase)) return;
            e.Value = CampoAw.Formatear(CampoAw.DesdeBd(e.Value));
            e.FormattingApplied = true;
        }

        public void Cargar()
        {
            ConfigurarGrids();

            _cargando = true;
            try
            {
                cmbTurno.DisplayMember = "nombre";
                cmbTurno.ValueMember = "id_turno";
                cmbTurno.DataSource = _servicio.ObtenerTurnosConTodos();
                cmbTurno.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar turnos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
            btn_Exportar.Visible = Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.REPORTE_EXPORTAR);
            _cargando = false;

            Buscar();
        }

        private static DataGridViewTextBoxColumn Col(string prop, string header, int width, string format = null)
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
            return c;
        }

        private void ConfigurarGrids()
        {
            gridResumen.AutoGenerateColumns = false;
            gridResumen.Columns.Clear();
            gridResumen.Columns.Add(Col("fecha_operativa", "Fecha", 90, "dd/MM/yyyy"));
            gridResumen.Columns.Add(Col("turno_nombre", "Turno", 90));
            gridResumen.Columns.Add(Col("op_codigo", "OP", 110));
            gridResumen.Columns.Add(Col("cajones", "Cajones", 80));
            gridResumen.Columns.Add(Col("humedad_prom", "Humedad prom.", 120, "N2"));
            gridResumen.Columns.Add(Col("humedad_min", "Humedad mín.", 120, "N2"));
            gridResumen.Columns.Add(Col("humedad_max", "Humedad máx.", 120, "N2"));
            gridResumen.ScrollBars = ScrollBars.Both;

            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();
            var cajon = Col("numero_cajon", "Cajón", 80);
            cajon.Frozen = true;
            gridDetalle.Columns.Add(cajon);
            gridDetalle.Columns.Add(Col("fecha_operativa", "Fecha", 90, "dd/MM/yyyy"));
            gridDetalle.Columns.Add(Col("turno_nombre", "Turno", 90));
            gridDetalle.Columns.Add(Col("op_codigo", "OP", 110));
            gridDetalle.Columns.Add(Col("lote_codigo", "Lote", 110));
            gridDetalle.Columns.Add(Col("humedad", "Humedad", 90, "N2"));
            gridDetalle.Columns.Add(Col("aw", "AW", 70));
            gridDetalle.Columns.Add(Col("folio", "Folio", 130));
            gridDetalle.ScrollBars = ScrollBars.Both;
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

            try
            {
                Cursor = Cursors.WaitCursor;
                gridResumen.DataSource = _servicio.HumedadResumen(dtpDesde.Value, dtpHasta.Value, idTurno, txtBuscar.Text);
                DataTable det = _servicio.HumedadDetalle(dtpDesde.Value, dtpHasta.Value, idTurno, txtBuscar.Text);
                gridDetalle.DataSource = det;

                object prom = det.Compute("AVG(humedad)", "humedad IS NOT NULL");
                lblResumen.Text = det.Rows.Count + " cajones  |  Humedad promedio: "
                    + (prom == DBNull.Value ? "—" : Convert.ToDecimal(prom).ToString("N2"));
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

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            _cargando = true;
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
            cmbTurno.SelectedIndex = 0;
            txtBuscar.Clear();
            _cargando = false;
            Buscar();
        }

        private void btn_Exportar_Click(object sender, EventArgs e)
        {
            ExcelExportador.ExportarVarias(FindForm(), "Humedad",
                new ExcelExportador.HojaExcel(gridResumen, "Resumen", "Humedad - resumen por turno y OP"),
                new ExcelExportador.HojaExcel(gridDetalle, "Detalle", "Humedad - detalle por cajón"));
        }
    }
}
