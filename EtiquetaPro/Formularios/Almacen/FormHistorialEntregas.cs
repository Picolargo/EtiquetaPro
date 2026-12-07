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
            dtpFiltro_2.Value = DateTime.Today;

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

            btn_Reimprimir.Enabled = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }

        private void CargarHistorial()
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual,
                PermisoCodigos.ENTREGA_CONSULTAR))
            {
                btn_Reimprimir.Enabled = false;
                return;
            }

            DateTime fechaInicio = dtpFiltro_1.Value.Date;
            DateTime fechaFin = dtpFiltro_2.Value.Date;

            // Validar antes de consultar o modificar los resultados.
            if (fechaInicio > fechaFin)
            {
                MessageBox.Show(
                    this,
                    "La fecha inicial no puede ser posterior a la fecha final.\n\n" +
                    "Verifica el rango seleccionado.",
                    "Rango de fechas incorrecto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dtpFiltro_2.Focus();
                return;
            }

            btn_Buscar.Enabled = false;
            btn_Reimprimir.Enabled = false;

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

            WHERE j.fecha_operativa BETWEEN @fecha_inicio AND @fecha_fin

            ORDER BY
                j.inicio_real DESC,
                hj.id_jornada DESC;";

                DataTable datos = _db.ExecuteSelectQuery(
                    sql,
                    new[]
                    {
                new NpgsqlParameter(
                    "@fecha_inicio",
                    NpgsqlTypes.NpgsqlDbType.Date)
                {
                    Value = fechaInicio
                },

                new NpgsqlParameter(
                    "@fecha_fin",
                    NpgsqlTypes.NpgsqlDbType.Date)
                {
                    Value = fechaFin
                }
                    });

                if (datos == null)
                {
                    throw new InvalidOperationException(
                        "La consulta del historial no devolvió un resultado.");
                }

                var datosAnteriores =
                    gridEntregas.DataSource as DataTable;

                gridEntregas.DataSource = datos;

                if (datosAnteriores != null &&
                    datosAnteriores != datos)
                {
                    datosAnteriores.Dispose();
                }

                gridEntregas.ClearSelection();

                if (gridEntregas.Rows.Count > 0)
                {
                    gridEntregas.CurrentCell =
                        gridEntregas.Rows[0].Cells["colFolio"];

                    gridEntregas.Rows[0].Selected = true;
                }
                else
                {
                    gridEntregas.CurrentCell = null;

                    MessageBox.Show(
                        this,
                        "No se encontraron hojas de jornada entre el " +
                        fechaInicio.ToString("dd/MM/yyyy") + " y el " +
                        fechaFin.ToString("dd/MM/yyyy") + ".",
                        "Sin resultados",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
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
            finally
            {
                btn_Buscar.Enabled = true;
                ActualizarBotonReimprimir();
            }
        }

        private void ActualizarBotonReimprimir()
        {
            btn_Reimprimir.Enabled =
                Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.ENTREGA_CONSULTAR) &&
                Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.ENTREGA_IMPRIMIR) &&
                gridEntregas.Rows.Count > 0;
        }

        private void btn_Reimprimir_Click(object sender, EventArgs e)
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

            btn_Reimprimir.Enabled = false;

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
        e.aw,
        e.calidad_grupo,

        COALESCE(
            (
                SELECT string_agg(
                    replace(ce.codigo, '_', ' '),
                    chr(10)
                    ORDER BY ce.orden, ce.id_calidad
                )
                FROM public.etiqueta_calidad ec
                JOIN public.calidad_estatus ce
                    ON ce.id_calidad = ec.id_calidad
                WHERE ec.id_etiqueta = e.id_etiqueta
            ),
            'SIN ESTATUS'
        ) AS calidad_detalle,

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

        private void btn_Buscar_Click(object sender, EventArgs e)
        {
            CargarHistorial();
        }
    }
}