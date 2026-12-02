using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;

namespace EtiquetaPro.Formularios.Reportes
{
    public partial class RptProduccionControl : UserControl, IReporteControl
    {
        private readonly ReporteService _reporteService;

        public RptProduccionControl()
        {
            InitializeComponent();
            _reporteService = new ReporteService();
        }

        public void Cargar()
        {
            ConfigurarGrids();
            dtpFecha.Value = DateTime.Today;
            CargarResumen();
        }

        private void ConfigurarGrids()
        {
            // --- Configurar gridResumen ---
            gridResumen.AutoGenerateColumns = false;
            gridResumen.Columns.Clear();

            gridResumen.Columns.Add(new DataGridViewTextBoxColumn { Name = "id_jornada", DataPropertyName = "id_jornada", Visible = false });
            gridResumen.Columns.Add(new DataGridViewTextBoxColumn { Name = "turno", DataPropertyName = "turno", HeaderText = "Turno", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridResumen.Columns.Add(new DataGridViewTextBoxColumn { Name = "fecha", DataPropertyName = "fecha_operativa", HeaderText = "Fecha", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            gridResumen.Columns.Add(new DataGridViewTextBoxColumn { Name = "total", DataPropertyName = "total_etiquetas", HeaderText = "Total Etiquetas", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridResumen.Columns.Add(new DataGridViewTextBoxColumn { Name = "entregadas", DataPropertyName = "entregadas", HeaderText = "Entregadas", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridResumen.Columns.Add(new DataGridViewTextBoxColumn { Name = "kg", DataPropertyName = "total_kg", HeaderText = "Total Kg", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });

            // --- Configurar gridDetalle ---
            gridDetalle.AutoGenerateColumns = false;
            gridDetalle.Columns.Clear();

            gridDetalle.Columns.Add(Col("folio", "folio", "Folio", 120));
            gridDetalle.Columns.Add(Col("lote", "lote_codigo", "Lote", 110));
            gridDetalle.Columns.Add(Col("op", "op_codigo", "OP", 90));
            gridDetalle.Columns.Add(Col("cajon", "numero_cajon", "Cajón", 70));
            gridDetalle.Columns.Add(Col("kg", "cantidad_kg", "Kg", 80, "N2"));
            gridDetalle.Columns.Add(Col("humedad", "humedad", "Humedad", 80));
            gridDetalle.Columns.Add(Col("calidad", "calidad_grupo", "Calidad", 90));
            gridDetalle.Columns.Add(Col("jefe", "jefe_turno_nombre", "Jefe Turno", 160));
            gridDetalle.Columns.Add(Col("coord", "coordinador_nombre", "Coordinador", 160));
            gridDetalle.Columns.Add(Col("estado", "estado_ciclo", "Estado", 130));
            gridDetalle.Columns.Add(Col("razon_rechazo", "razon_rechazo", "Razón de rechazo", 250, null, true));
            gridDetalle.Columns.Add(Col("ubicacion", "ubicacion", "Ubicación", 180, null, true));
            gridDetalle.Columns.Add(Col("tratamiento", "tratamiento", "Tratamiento", 250, null, true));

            gridDetalle.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gridDetalle.ScrollBars = ScrollBars.Both;
        }

        private static DataGridViewTextBoxColumn Col(string name, string prop, string header,
            int width, string format = null, bool wrap = false)
        {
            var c = new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = prop,
                HeaderText = header,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = width,
                ReadOnly = true
            };
            if (format != null) c.DefaultCellStyle.Format = format;
            if (wrap) c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            return c;
        }

        private void CargarResumen()
        {
            try
            {
                DataTable dt = _reporteService.ObtenerResumenJornadas(dtpFecha.Value);

                // Desconectar evento para que no se dispare al asignar el DataSource
                gridResumen.SelectionChanged -= gridResumen_SelectionChanged;

                gridResumen.DataSource = dt;

                // Reconectar evento
                gridResumen.SelectionChanged += gridResumen_SelectionChanged;

                if (dt.Rows.Count > 0)
                {
                    gridResumen.ClearSelection();
                    gridResumen.Rows[0].Selected = true;
                    CargarDetalle(Convert.ToInt64(dt.Rows[0]["id_jornada"]));
                }
                else
                {
                    gridDetalle.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar resumen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gridResumen_SelectionChanged(object sender, EventArgs e)
        {
            // Validar que realmente haya filas seleccionadas y que el grid no esté limpio
            if (gridResumen.SelectedRows.Count > 0 && gridResumen.SelectedRows[0].Cells["id_jornada"].Value != null)
            {
                long idJornada = Convert.ToInt64(gridResumen.SelectedRows[0].Cells["id_jornada"].Value);
                CargarDetalle(idJornada);
            }
        }

        private void CargarDetalle(long idJornada)
        {
            try
            {
                DataTable dt = _reporteService.ObtenerDetalleJornada(idJornada);
                gridDetalle.DataSource = dt;

                // Pintar colores de calidad iterando sobre las celdas de la columna
                foreach (DataGridViewRow row in gridDetalle.Rows)
                {
                    if (row.Cells["calidad"].Value == null) continue;

                    string calidad = row.Cells["calidad"].Value.ToString();
                    DataGridViewCell celda = row.Cells["calidad"];

                    if (calidad == "VERDE")
                    {
                        celda.Style.BackColor = Color.FromArgb(198, 239, 206);
                        celda.Style.ForeColor = Color.FromArgb(0, 97, 0);
                    }
                    else if (calidad == "ROJO")
                    {
                        celda.Style.BackColor = Color.FromArgb(255, 199, 206);
                        celda.Style.ForeColor = Color.FromArgb(156, 0, 6);
                    }
                    else if (calidad == "AMARILLO")
                    {
                        celda.Style.BackColor = Color.FromArgb(255, 235, 156);
                        celda.Style.ForeColor = Color.FromArgb(156, 101, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                // Si falla el detalle, no bloqueamos toda la app, solo mostramos un mensaje silencioso
                System.Diagnostics.Debug.WriteLine("Error al cargar detalle: " + ex.Message);
            }
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            // Desconectar el evento temporalmente para evitar errores al limpiar
            gridResumen.SelectionChanged -= gridResumen_SelectionChanged;

            gridDetalle.DataSource = null;
            CargarResumen();

            // Reconectar el evento
            gridResumen.SelectionChanged += gridResumen_SelectionChanged;
        }
    }
}