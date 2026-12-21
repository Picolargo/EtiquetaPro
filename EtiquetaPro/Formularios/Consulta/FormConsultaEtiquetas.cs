using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Consulta
{
    public partial class FormConsultaEtiquetas : MetroForm
    {
        private DatabaseHelper _db;

        public FormConsultaEtiquetas()
        {
            InitializeComponent();
            _db = new DatabaseHelper(); // Base etiquetapro
        }

        private void FormConsultaEtiquetas_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.ETIQUETA_CONSULTAR))
            {
                MessageBox.Show("No tiene permisos para consultar etiquetas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Cargar todas las etiquetas al abrir (últimas 100 para no saturar)
            BuscarEtiquetas();
        }

        // En la columna AW, NULL se muestra como "N/A".
        // En la columna Semáforo se muestra el texto con su color de fondo.
        private void gridEtiquetas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.RowIndex < 0) return;
            string columna = gridEtiquetas.Columns[e.ColumnIndex].Name;

            if (string.Equals(columna, "semaforo", StringComparison.OrdinalIgnoreCase))
            {
                string valor = CampoSemaforo.DesdeBd(e.Value);
                e.Value = valor;
                e.CellStyle.BackColor = valor == CampoSemaforo.Verde
                    ? Color.FromArgb(198, 239, 206)
                    : valor == CampoSemaforo.Rojo
                        ? Color.FromArgb(255, 199, 206)
                        : Color.White;
                e.FormattingApplied = true;
                return;
            }

            if (!string.Equals(columna, "aw", StringComparison.OrdinalIgnoreCase)) return;
            e.Value = CampoAw.Formatear(CampoAw.DesdeBd(e.Value));
            e.FormattingApplied = true;
        }

        private void BuscarEtiquetas()
        {
            try
            {
                // Consulta a la vista v_etiqueta_detalle
                string query = @"SELECT 
                                    id_etiqueta, folio, estado_ciclo, lote_codigo, op_codigo, 
                                    numero_cajon, cantidad_kg, humedad, aw, semaforo, calidad_codigos, 
                                    fecha_elaboracion, turno_nombre, jefe_turno_nombre, coordinador_nombre, comentarios, creado_por_nombre
                                 FROM public.v_etiqueta_detalle
                                 WHERE 1=1 ";

                var parametros = new System.Collections.Generic.List<NpgsqlParameter>();

                // Filtro por Folio
                if (!string.IsNullOrWhiteSpace(txtFiltroFolio.Text))
                {
                    query += " AND folio ILIKE @folio";
                    parametros.Add(new NpgsqlParameter("@folio", $"%{txtFiltroFolio.Text.Trim()}%"));
                }

                // Filtro por Lote
                if (!string.IsNullOrWhiteSpace(txtFiltroLote.Text))
                {
                    query += " AND lote_codigo ILIKE @lote";
                    parametros.Add(new NpgsqlParameter("@lote", $"%{txtFiltroLote.Text.Trim()}%"));
                }

                // Filtro por OP
                if (!string.IsNullOrWhiteSpace(txtFiltroOP.Text))
                {
                    query += " AND op_codigo ILIKE @op";
                    parametros.Add(new NpgsqlParameter("@op", $"%{txtFiltroOP.Text.Trim()}%"));
                }

                query += " ORDER BY id_etiqueta DESC LIMIT 200"; // Límite de seguridad

                var dt = _db.ExecuteSelectQuery(query, parametros.ToArray());
                gridEtiquetas.DataSource = dt;
                gridEtiquetas.ClearSelection();

                // Ocultar columnas técnicas
                if (gridEtiquetas.Columns.Contains("id_etiqueta")) gridEtiquetas.Columns["id_etiqueta"].Visible = false;
                if (gridEtiquetas.Columns.Contains("creado_por_nombre")) gridEtiquetas.Columns["creado_por_nombre"].Visible = false;

                // Renombrar encabezados para que se vean bonitos
                if (gridEtiquetas.Columns.Contains("folio")) gridEtiquetas.Columns["folio"].HeaderText = "Folio";
                if (gridEtiquetas.Columns.Contains("estado_ciclo")) gridEtiquetas.Columns["estado_ciclo"].HeaderText = "Estado";
                if (gridEtiquetas.Columns.Contains("lote_codigo")) gridEtiquetas.Columns["lote_codigo"].HeaderText = "Lote";
                if (gridEtiquetas.Columns.Contains("op_codigo")) gridEtiquetas.Columns["op_codigo"].HeaderText = "OP";
                if (gridEtiquetas.Columns.Contains("numero_cajon")) gridEtiquetas.Columns["numero_cajon"].HeaderText = "Cajón";
                if (gridEtiquetas.Columns.Contains("cantidad_kg")) gridEtiquetas.Columns["cantidad_kg"].HeaderText = "Kg";
                if (gridEtiquetas.Columns.Contains("humedad")) gridEtiquetas.Columns["humedad"].HeaderText = "Humedad";
                if (gridEtiquetas.Columns.Contains("aw")) { gridEtiquetas.Columns["aw"].HeaderText = "AW"; gridEtiquetas.Columns["aw"].Width = 55; }
                if (gridEtiquetas.Columns.Contains("semaforo")) { gridEtiquetas.Columns["semaforo"].HeaderText = "Semáforo"; gridEtiquetas.Columns["semaforo"].Width = 85; }
                if (gridEtiquetas.Columns.Contains("calidad_codigos")) gridEtiquetas.Columns["calidad_codigos"].HeaderText = "Calidad";
                if (gridEtiquetas.Columns.Contains("fecha_elaboracion")) gridEtiquetas.Columns["fecha_elaboracion"].HeaderText = "F. Elab.";
                if (gridEtiquetas.Columns.Contains("turno_nombre")) gridEtiquetas.Columns["turno_nombre"].HeaderText = "Turno";
                if (gridEtiquetas.Columns.Contains("jefe_turno_nombre")) gridEtiquetas.Columns["jefe_turno_nombre"].HeaderText = "Jefe Turno";
                if (gridEtiquetas.Columns.Contains("coordinador_nombre")) gridEtiquetas.Columns["coordinador_nombre"].HeaderText = "Coordinador";
                if (gridEtiquetas.Columns.Contains("comentarios")) gridEtiquetas.Columns["comentarios"].HeaderText = "Comentarios";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar etiquetas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- LOGICA DE IMPRESION (dibujo compartido con Captura y Correccion) ---
        private void ImprimirEtiquetaDesdeConsulta(string folio, string lote, string op, int cajon, decimal kg, decimal humedad, decimal? aw, DateTime fecha, string turno, string jefe, string coord, string supervisor, string calidadCodigos, string comentarios, string semaforo)
        {
            var datos = new DatosEtiqueta
            {
                Folio = folio,
                Lote = lote,
                Producto = op,
                Cantidad = kg,
                Cajon = cajon,
                Humedad = humedad,
                Aw = aw,
                FechaElaboracion = fecha,
                Turno = string.IsNullOrWhiteSpace(turno) ? "1" : turno,
                JefeTurno = jefe,
                InspectorCalidad = coord,
                // Supervisor original (creado_por_nombre), no quien reimprime.
                Supervisor = supervisor,
                Comentarios = comentarios,
                // Semáforo guardado ("" cuando la OP no lo requiere: no se imprime).
                Semaforo = semaforo
            };
            datos.AsignarCalidadDesdeCodigos(calidadCodigos);
            EtiquetaImpresion.MostrarVistaPrevia(datos);
        }


        private void btn_Reimprimir_Click(object sender, EventArgs e)
        {
            if (gridEtiquetas.CurrentRow == null)
            {
                MessageBox.Show("Por favor, selecciona una etiqueta de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = gridEtiquetas.CurrentRow;
            string folio = row.Cells["folio"].Value.ToString();
            string estado = row.Cells["estado_ciclo"].Value.ToString();
            int cajon = Convert.ToInt32(row.Cells["numero_cajon"].Value);
            decimal kg = Convert.ToDecimal(row.Cells["cantidad_kg"].Value);
            decimal humedad = Convert.ToDecimal(row.Cells["humedad"].Value); // <-- Extrae la humedad
            decimal? aw = gridEtiquetas.Columns.Contains("aw") ? CampoAw.DesdeBd(row.Cells["aw"].Value) : (decimal?)null;
            string turno = gridEtiquetas.Columns.Contains("turno_nombre") && row.Cells["turno_nombre"].Value != null && row.Cells["turno_nombre"].Value != DBNull.Value
                ? row.Cells["turno_nombre"].Value.ToString() : "1";
            string lote = row.Cells["lote_codigo"].Value.ToString();
            string op = row.Cells["op_codigo"].Value.ToString();
            string calidad = row.Cells["calidad_codigos"].Value.ToString();
            DateTime fechaElab = Convert.ToDateTime(row.Cells["fecha_elaboracion"].Value);
            string jefe = row.Cells["jefe_turno_nombre"].Value.ToString();
            string coord = row.Cells["coordinador_nombre"].Value.ToString();
            string supervisor = gridEtiquetas.Columns.Contains("creado_por_nombre") && row.Cells["creado_por_nombre"].Value != null && row.Cells["creado_por_nombre"].Value != DBNull.Value
                ? row.Cells["creado_por_nombre"].Value.ToString() : "";
            string comentarios = row.Cells["comentarios"].Value?.ToString() ?? ""; // <-- Extrae comentarios
            string semaforo = gridEtiquetas.Columns.Contains("semaforo") && row.Cells["semaforo"].Value != null && row.Cells["semaforo"].Value != DBNull.Value
                ? CampoSemaforo.DesdeBd(row.Cells["semaforo"].Value) : "";
            int idEtiqueta = Convert.ToInt32(row.Cells["id_etiqueta"].Value);

            // Validación: No imprimir anuladas o reemplazadas
            if (estado == "ANULADA" || estado == "REEMPLAZADA" || estado == "BORRADOR")
            {
                MessageBox.Show($"No se puede imprimir una etiqueta en estado {estado}.", "Impresión Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Mandar a imprimir
            ImprimirEtiquetaDesdeConsulta(folio, lote, op, cajon, kg, humedad, aw, fechaElab, turno, jefe, coord, supervisor, calidad, comentarios, semaforo);
        }

        private void btn_Limpiar_Click(object sender, EventArgs e)
        {
            txtFiltroFolio.Text = "";
            txtFiltroLote.Text = "";
            txtFiltroOP.Text = "";
            BuscarEtiquetas();
        }

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            BuscarEtiquetas();
        }
    }
}
