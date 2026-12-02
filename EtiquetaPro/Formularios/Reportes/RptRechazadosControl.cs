using System;
using System.Data;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;

namespace EtiquetaPro.Formularios.Reportes
{
    /// <summary>Reporte de producto rechazado (visible para todos los niveles).</summary>
    public partial class RptRechazadosControl : UserControl, IReporteControl
    {
        private readonly AnalisisService _servicio = new AnalisisService();

        public RptRechazadosControl()
        {
            InitializeComponent();
        }

        public void Cargar()
        {
            ConfigurarGrid();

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

            var fecha = Col("fecha_operativa", "Fecha", 90, "dd/MM/yyyy");
            fecha.Frozen = true;
            grid.Columns.Add(fecha);
            grid.Columns.Add(Col("turno_nombre", "Turno", 80));
            grid.Columns.Add(Col("op_codigo", "OP", 100));
            grid.Columns.Add(Col("lote_codigo", "Lote", 110));
            grid.Columns.Add(Col("numero_cajon", "Cajón", 70));
            grid.Columns.Add(Col("cantidad_kg", "Kg", 80, "N2"));
            grid.Columns.Add(Col("humedad", "Humedad", 80, "N2"));
            grid.Columns.Add(Col("estado_ciclo", "Estado", 130));
            grid.Columns.Add(Col("folio", "Folio", 130));
            grid.Columns.Add(Col("razon_rechazo", "Razón de rechazo", 260, null, true));
            grid.Columns.Add(Col("ubicacion", "Ubicación", 180, null, true));
            grid.Columns.Add(Col("tratamiento", "Tratamiento", 280, null, true));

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

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable dt = _servicio.Rechazados(dtpDesde.Value, dtpHasta.Value, idTurno, txtBuscar.Text);
                grid.DataSource = dt;

                object kg = dt.Compute("SUM(cantidad_kg)", string.Empty);
                lblResumen.Text = dt.Rows.Count + " cajones rechazados  |  Total: "
                    + (kg == DBNull.Value ? "0.00" : Convert.ToDecimal(kg).ToString("N2")) + " kg";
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
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today;
            cmbTurno.SelectedIndex = 0;
            txtBuscar.Clear();
            Buscar();
        }

        private void btn_Exportar_Click(object sender, EventArgs e)
        {
            ExcelExportador.ExportarConDialogo(FindForm(), grid, "Rechazados",
               "Producto rechazado", "ProductoRechazado");
        }
    }
}
