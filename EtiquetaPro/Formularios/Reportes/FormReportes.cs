using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MetroFramework.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;

namespace EtiquetaPro.Formularios.Reportes
{
    public partial class FormReportes : MetroForm
    {
        private readonly ReporteService _reporteService;

        public FormReportes()
        {
            InitializeComponent();
            _reporteService = new ReporteService();
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.REPORTE_VER))
            {
                MessageBox.Show("No tienes permisos para ver reportes.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Configurar columnas manualmente para evitar conflictos con el scroll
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

            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "folio", DataPropertyName = "folio", HeaderText = "Folio", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "lote", DataPropertyName = "lote_codigo", HeaderText = "Lote", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "op", DataPropertyName = "op_codigo", HeaderText = "OP", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "cajon", DataPropertyName = "numero_cajon", HeaderText = "Cajón", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "kg", DataPropertyName = "cantidad_kg", HeaderText = "Kg", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "humedad", DataPropertyName = "humedad", HeaderText = "Humedad", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "calidad", DataPropertyName = "calidad_grupo", HeaderText = "Calidad", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "jefe", DataPropertyName = "jefe_turno_nombre", HeaderText = "Jefe Turno", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "coord", DataPropertyName = "coordinador_nombre", HeaderText = "Coordinador", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn { Name = "estado", DataPropertyName = "estado_ciclo", HeaderText = "Estado", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });

            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "razon_rechazo",
                DataPropertyName = "razon_rechazo",
                HeaderText = "Razón de rechazo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 250,
                ReadOnly = true
            });

            gridDetalle.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "tratamiento",
                DataPropertyName = "tratamiento",
                HeaderText = "Tratamiento",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 250,
                ReadOnly = true
            });

            gridDetalle.Columns["razon_rechazo"].DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            gridDetalle.Columns["tratamiento"].DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            gridDetalle.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            gridDetalle.ScrollBars = ScrollBars.Both;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Desconectar el evento temporalmente para evitar errores al limpiar
            gridResumen.SelectionChanged -= gridResumen_SelectionChanged;

            gridDetalle.DataSource = null;
            CargarResumen();

            // Reconectar el evento
            gridResumen.SelectionChanged += gridResumen_SelectionChanged;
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
    }
}