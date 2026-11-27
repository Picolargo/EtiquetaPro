using System;
using System.Data;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Formularios.Jornada;

namespace EtiquetaPro.Formularios.Almacen
{
    public partial class FormHistorialEntregas : MetroForm
    {
        private readonly DatabaseHelper _db =
            new DatabaseHelper(
                ConnectionProvider.CadenaEtiquetaPro());

        public FormHistorialEntregas()
        {
            InitializeComponent();
        }

        private void FormHistorialEntregas_Load(
            object sender,
            EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual,
                PermisoCodigos.ENTREGA_CONSULTAR))
            {
                MessageBox.Show(
                    this,
                    "No tienes permiso para consultar el historial.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            ConfigurarColumnas();

            dtpFiltro_1.Value = DateTime.Today;

            CargarHistorial();
        }

        private void ConfigurarColumnas()
        {
            gridEntregas.AutoGenerateColumns = false;
            gridEntregas.ReadOnly = true;
            gridEntregas.MultiSelect = false;
            gridEntregas.AllowUserToAddRows = false;
            gridEntregas.AllowUserToDeleteRows = false;

            gridEntregas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            gridEntregas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // La columna oculta ahora identifica la jornada.
            colIdEntrega.DataPropertyName = "id_jornada";
            colIdEntrega.Visible = false;

            // Mostrar el folio HJ guardado en hoja_jornada.
            colFolio.DataPropertyName = "hoja_folio";
            colFolio.HeaderText = "Folio Entrega";

            colFecha.DataPropertyName = "fecha_operativa";
            colFecha.HeaderText = "Fecha Operativa";
            colFecha.DefaultCellStyle.Format = "dd/MM/yyyy";

            colTurno.DataPropertyName = "turno_nombre";
            colTurno.HeaderText = "Turno";

            colTotal.DataPropertyName = "total_etiquetas";
            colTotal.HeaderText = "Etiquetas";

            // Quitar del grid las columnas que ya no se necesitan.
            if (gridEntregas.Columns.Contains("colAlmacen"))
            {
                gridEntregas.Columns.Remove("colAlmacen");
            }

            if (gridEntregas.Columns.Contains("colConfirmada"))
            {
                gridEntregas.Columns.Remove("colConfirmada");
            }

            btnReimprimir.Enabled = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            btnReimprimir.Enabled = false;

            if (!Permisos.TienePermiso(
                Sesion.Actual,
                PermisoCodigos.ENTREGA_CONSULTAR))
            {
                return;
            }

            try
            {
                const string sql = @"
                    SELECT
                        hj.id_jornada,
                        hj.folio AS hoja_folio,
                        j.fecha_operativa,
                        tc.nombre AS turno_nombre,

                        (
                            SELECT count(*)
                            FROM public.etiqueta e
                            WHERE e.id_jornada = j.id_jornada
                              AND e.estado_ciclo NOT IN
                                  (
                                      'BORRADOR',
                                      'ANULADA',
                                      'REEMPLAZADA'
                                  )
                        ) AS total_etiquetas

                    FROM public.hoja_jornada hj

                    JOIN public.jornada j
                        ON j.id_jornada = hj.id_jornada

                    JOIN public.turno_catalogo tc
                        ON tc.id_turno = j.id_turno

                    WHERE j.fecha_operativa = @fecha

                    ORDER BY
                        j.inicio_real DESC,
                        hj.id_jornada DESC;";

                DataTable datos = _db.ExecuteSelectQuery(
                    sql,
                    new[]
                    {
                        new NpgsqlParameter(
                            "@fecha",
                            NpgsqlTypes.NpgsqlDbType.Date)
                        {
                            Value = dtpFiltro_1.Value.Date
                        }
                    });

                var datosAnteriores =
                    gridEntregas.DataSource as DataTable;

                gridEntregas.DataSource = datos;

                if (datosAnteriores != null &&
                    datosAnteriores != datos)
                {
                    datosAnteriores.Dispose();
                }

                if (gridEntregas.Rows.Count > 0)
                {
                    gridEntregas.ClearSelection();

                    gridEntregas.Rows[0].Selected = true;

                    gridEntregas.CurrentCell =
                        gridEntregas.Rows[0].Cells["colFolio"];
                }

                ActualizarBotonReimprimir();
            }
            catch (Exception ex)
            {
                var datosAnteriores =
                    gridEntregas.DataSource as DataTable;

                gridEntregas.DataSource = null;

                if (datosAnteriores != null)
                {
                    datosAnteriores.Dispose();
                }

                MessageBox.Show(
                    this,
                    "Error al cargar historial:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ActualizarBotonReimprimir()
        {
            btnReimprimir.Enabled =
                Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.ENTREGA_CONSULTAR) &&
                Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.ENTREGA_IMPRIMIR) &&
                gridEntregas.Rows.Count > 0;
        }

        private void btnReimprimir_Click(
            object sender,
            EventArgs e)
        {
            if (!Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.ENTREGA_CONSULTAR) ||
                !Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.ENTREGA_IMPRIMIR))
            {
                MessageBox.Show(
                    this,
                    "No tienes permiso para reimprimir estas hojas.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (gridEntregas.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Selecciona una hoja para reimprimir.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            var seleccion =
                gridEntregas.SelectedRows[0].DataBoundItem
                as DataRowView;

            if (seleccion == null)
            {
                return;
            }

            long idJornada =
                Convert.ToInt64(seleccion["id_jornada"]);

            string folio =
                Convert.ToString(seleccion["hoja_folio"]);

            if (MessageBox.Show(
                this,
                "¿Deseas reimprimir la hoja " + folio + "?",
                "Reimprimir hoja",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnReimprimir.Enabled = false;

            try
            {
                const string sql = @"
                    SELECT
                        hj.folio AS hoja_folio,
                        j.fecha_operativa,
                        tc.nombre AS turno_nombre,
                        e.folio,
                        l.lote_codigo,
                        o.op_codigo,
                        e.numero_cajon,
                        e.cantidad_kg,
                        e.humedad,
                        e.calidad_grupo,
                        e.jefe_turno_nombre,
                        e.coordinador_nombre,
                        e.comentarios

                    FROM public.hoja_jornada hj

                    JOIN public.jornada j
                        ON j.id_jornada = hj.id_jornada

                    JOIN public.turno_catalogo tc
                        ON tc.id_turno = j.id_turno

                    JOIN public.etiqueta e
                        ON e.id_jornada = j.id_jornada

                    LEFT JOIN public.lote l
                        ON l.id_lote = e.id_lote

                    LEFT JOIN public.op o
                        ON o.id_op = l.id_op

                    WHERE hj.id_jornada = @id_jornada
                      AND hj.folio = @folio
                      AND j.estado = 'CERRADA'
                      AND now() >= j.fin_real
                      AND e.estado_ciclo NOT IN
                          (
                              'BORRADOR',
                              'ANULADA',
                              'REEMPLAZADA'
                          )

                    ORDER BY e.numero_cajon, e.folio;";

                using (var datos = _db.ExecuteSelectQuery(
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
                            "@folio",
                            NpgsqlTypes.NpgsqlDbType.Text)
                        {
                            Value = folio
                        }
                    }))
                {
                    if (datos == null || datos.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            this,
                            "No hay etiquetas disponibles para esta hoja "
                            + "o la jornada ya no está cerrada.",
                            "Sin datos",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        return;
                    }

                    // Utiliza el método de impresión actual.
                    // No se muestra FormJornada ni se inicia su Timer.
                    using (var formularioImpresion = new FormJornada())
                    {
                        formularioImpresion.GenerarHojaJornada(
                            datos,
                            idJornada,
                            Sesion.Actual.Usuario,
                            DateTime.Now,
                            this,
                            Convert.ToString(
                                datos.Rows[0]["hoja_folio"]));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "No se pudo reimprimir la hoja:\n\n" + ex.Message,
                    "Error de impresión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                ActualizarBotonReimprimir();
            }
        }
    }
}