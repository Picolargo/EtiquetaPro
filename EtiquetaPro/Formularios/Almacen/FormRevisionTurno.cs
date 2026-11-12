using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Linq;                // 🔥 necesario para .Select() en columnas

namespace EtiquetaPro.Formularios.Almacen
{
    public partial class FormRevisionTurno : MetroForm
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly long _idJornada;
        private readonly DateTime _fecha;
        private readonly string _turno;

        // Diccionario: id_etiqueta -> version_actual leída al cargar la fila
        private readonly Dictionary<long, int> _versiones = new Dictionary<long, int>();

        public FormRevisionTurno(long idJornada, DateTime fecha, string turno)
        {
            InitializeComponent();
            _idJornada = idJornada;
            _fecha = fecha;
            _turno = turno;
        }

        private void FormRevisionTurno_Load(object sender, EventArgs e)
        {
            if (!Sesion.HaySesion ||
                !Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.REVISION_CONSULTAR))
            {
                MessageBox.Show("No tiene permisos para revisar etiquetas de almacén.",
                    "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblEncabezado.Text = $"Jornada {_fecha:yyyy-MM-dd} — {_turno}";

            // Habilitar/deshabilitar según permisos
            btnRechazar.Enabled = Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.ETIQUETA_DEVOLVER);
            // btnConfirmarEntrega se controla además por el estado (ver ActualizarContadores)

            CargarPendientes();
        }

        private void CargarPendientes()
        {
            try
            {
                _versiones.Clear();

                string query = @"
            SELECT v.id_etiqueta, v.folio, v.version_actual, v.lote_codigo, v.op_codigo,
                   v.numero_cajon, v.cantidad_kg, v.humedad, v.calidad_codigos, v.color_hex,
                   v.jefe_turno_nombre, v.coordinador_nombre, v.capturada_en, v.comentarios,
                   (SELECT md.nombre || COALESCE(' (' || dev.detalle || ')', '') 
                    FROM public.devolucion dev 
                    JOIN public.motivo_devolucion md ON md.id_motivo = dev.id_motivo
                    WHERE dev.id_etiqueta = v.id_etiqueta 
                    ORDER BY dev.devuelta_en DESC LIMIT 1) AS ultimo_motivo
              FROM public.v_pendientes_revision v
             WHERE v.id_jornada = @id_jornada
             ORDER BY v.numero_cajon";

                var dt = _db.ExecuteSelectQuery(query, new[]
                {
            new NpgsqlParameter("@id_jornada", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = _idJornada }
        });

                gridPendientes.Rows.Clear();

                foreach (DataRow dr in dt.Rows)
                {
                    long id = Convert.ToInt64(dr["id_etiqueta"]);
                    int version = Convert.ToInt32(dr["version_actual"]);
                    _versiones[id] = version;

                    string calidadCodigos = dr["calidad_codigos"]?.ToString() ?? "";

                    int idx = gridPendientes.Rows.Add(
                       false,                                   // chkSeleccionada
                       dr["folio"].ToString(),
                       dr["lote_codigo"]?.ToString() ?? "",
                       dr["op_codigo"]?.ToString() ?? "",
                       dr["numero_cajon"]?.ToString() ?? "",
                       dr["cantidad_kg"]?.ToString() ?? "",
                       dr["humedad"]?.ToString() ?? "",
                       calidadCodigos,                          // Columna Calidad
                       dr["jefe_turno_nombre"]?.ToString() ?? "",
                       dr["coordinador_nombre"]?.ToString() ?? "",
                       Convert.ToDateTime(dr["capturada_en"]).ToString("dd/MM/yyyy HH:mm"),
                       dr["ultimo_motivo"] != DBNull.Value ? dr["ultimo_motivo"].ToString() : "" // <-- AQUÍ EL CAMBIO
                   );

                    var fila = gridPendientes.Rows[idx];
                    fila.Tag = id;

                    // --- LÓGICA DE COLORES PASTEL ---
                    // Aplicamos color pastel SOLO a la celda de Calidad para no hacer un arcoíris en la tabla.
                    var celdaCalidad = fila.Cells["calidad"];
                    string calidadMayus = calidadCodigos.ToUpper();

                    if (calidadMayus.Contains("VERDE") || calidadMayus.Contains("APROBADO"))
                    {
                        celdaCalidad.Style.BackColor = Color.FromArgb(198, 239, 206); // Verde pastel
                        celdaCalidad.Style.ForeColor = Color.FromArgb(0, 97, 0);      // Texto verde oscuro
                        celdaCalidad.Style.Font = new Font(gridPendientes.Font, FontStyle.Bold);
                    }
                    else if (calidadMayus.Contains("ROJO") || calidadMayus.Contains("RECHAZO"))
                    {
                        celdaCalidad.Style.BackColor = Color.FromArgb(255, 199, 206); // Rojo pastel
                        celdaCalidad.Style.ForeColor = Color.FromArgb(156, 0, 6);     // Texto rojo oscuro
                        celdaCalidad.Style.Font = new Font(gridPendientes.Font, FontStyle.Bold);
                    }
                    else
                    {
                        celdaCalidad.Style.BackColor = Color.FromArgb(255, 235, 156); // Amarillo pastel
                        celdaCalidad.Style.ForeColor = Color.FromArgb(156, 101, 0);   // Texto mostaza oscuro
                        celdaCalidad.Style.Font = new Font(gridPendientes.Font, FontStyle.Bold);
                    }
                }

                // Pintar cabeceras para que luzcan bien
                gridPendientes.EnableHeadersVisualStyles = false;
                gridPendientes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                gridPendientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                gridPendientes.ClearSelection();
                ActualizarContadores();
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show($"Error BD ({pgEx.SqlState}): {pgEx.MessageText}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pendientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarContadores()
        {
            int total = gridPendientes.Rows.Count;
            int seleccionadas = 0;
            foreach (DataGridViewRow f in gridPendientes.Rows)
            {
                if (Convert.ToBoolean(f.Cells["chkSeleccionada"].Value))
                    seleccionadas++;
            }

            lblContadores.Text = $"Pendientes: {total}  |  Seleccionadas: {seleccionadas}";

            // 🔥 CAMBIO: ya no se exige seleccionar TODAS. Solo al menos una.
            bool tienePermiso = Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.ENTREGA_CONFIRMAR);
            btnConfirmarEntrega.Enabled = tienePermiso && seleccionadas > 0;
        }

        private void gridPendientes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridPendientes.Columns[e.ColumnIndex].Name == "chkSeleccionada")
                ActualizarContadores();
        }

        private void gridPendientes_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gridPendientes.IsCurrentCellDirty)
                gridPendientes.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void btnRechazar_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.ETIQUETA_DEVOLVER))
            {
                MessageBox.Show("No tiene permiso para devolver etiquetas.", "Acceso Denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Recolectar todas las filas seleccionadas con el checkbox
            var filasSeleccionadas = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in gridPendientes.Rows)
            {
                if (row.IsNewRow) continue;
                if (Convert.ToBoolean(row.Cells["chkSeleccionada"].Value))
                {
                    filasSeleccionadas.Add(row);
                }
            }

            // 2. Validar que haya al menos una
            if (filasSeleccionadas.Count == 0)
            {
                MessageBox.Show("Selecciona al menos una etiqueta (usando la columna 'OK') para rechazar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Pedir el motivo de devolución (solo una vez para todas)
            // Usamos el folio de la primera para mostrar en el diálogo, o un mensaje general
            string mensajeDialogo = filasSeleccionadas.Count == 1
                ? filasSeleccionadas[0].Cells["folio"].Value.ToString()
                : $"{filasSeleccionadas.Count} etiquetas";

            using (var dlg = new FormDevolucionDialog(mensajeDialogo))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                int exitosas = 0;
                List<string> errores = new List<string>();

                // 4. Procesar cada etiqueta en un bucle
                foreach (var fila in filasSeleccionadas)
                {
                    long idEtiqueta = (long)fila.Tag;
                    string folio = fila.Cells["folio"].Value.ToString();
                    int version = _versiones[idEtiqueta];

                    try
                    {
                        _db.ExecuteNonQuery(
                            "SELECT public.fn_devolver_etiqueta(@id, @ver, @motivo, @detalle, @usuario)",
                            new[]
                            {
                                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEtiqueta },
                                new NpgsqlParameter("@ver", NpgsqlTypes.NpgsqlDbType.Integer) { Value = version },
                                new NpgsqlParameter("@motivo", NpgsqlTypes.NpgsqlDbType.Smallint) { Value = dlg.IdMotivo },
                                new NpgsqlParameter("@detalle", NpgsqlTypes.NpgsqlDbType.Text) { Value = (object)dlg.Detalle ?? DBNull.Value },
                                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                            });

                        exitosas++;
                    }
                    catch (PostgresException pgEx)
                    {
                        errores.Add($"Etiqueta {folio}: {pgEx.MessageText} (Código: {pgEx.SqlState})");
                    }
                    catch (Exception ex)
                    {
                        errores.Add($"Etiqueta {folio}: {ex.Message}");
                    }
                }

                // 5. Mostrar resultado final
                if (errores.Count == 0)
                {
                    MessageBox.Show($"Se devolvieron correctamente {exitosas} etiqueta(s) al Supervisor.",
                        "Devolución exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string msgError = $"Se devolvieron {exitosas} etiqueta(s), pero ocurrieron los siguientes errores:\n\n"
                                      + string.Join("\n", errores);
                    MessageBox.Show(msgError, "Resultado de la devolución", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // 6. Refrescar el grid
                CargarPendientes();
            }
        }

        private void btnConfirmarEntrega_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.ENTREGA_CONFIRMAR))
            {
                MessageBox.Show("No tiene permiso para confirmar entregas.", "Acceso Denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔥 ELIMINADO: bloqueo por "pendientes_revision > 0".
                //    Ahora se permite confirmar solo las seleccionadas.

                // Construir arreglos con las seleccionadas
                var ids = new List<long>();
                var versiones = new List<int>();
                foreach (DataGridViewRow f in gridPendientes.Rows)
                {
                    if (f.IsNewRow) continue;
                    if (Convert.ToBoolean(f.Cells["chkSeleccionada"].Value))
                    {
                        long id = (long)f.Tag;
                        ids.Add(id);
                        versiones.Add(_versiones[id]);
                    }
                }

                // 🔥 Única validación: que haya al menos una seleccionada
                if (ids.Count == 0)
                {
                    MessageBox.Show("No hay etiquetas seleccionadas. Selecciona al menos una para confirmar.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show(
                    $"¿Confirmar entrega de {ids.Count} etiqueta(s)?\n" +
                    "Las etiquetas NO seleccionadas permanecerán en su estado actual.\n" +
                    "Esta acción no se puede deshacer.",
                    "Confirmar entrega", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                // Llamada a fn_confirmar_entrega (solo con las seleccionadas)
                var result = _db.ExecuteSelectQuery(
                    "SELECT public.fn_confirmar_entrega(@id_jornada, @ids, @vers, @usuario) AS id_entrega",
                    new[]
                    {
                new NpgsqlParameter("@id_jornada", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = _idJornada },
                new NpgsqlParameter("@ids", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Bigint) { Value = ids.ToArray() },
                new NpgsqlParameter("@vers", NpgsqlTypes.NpgsqlDbType.Array | NpgsqlTypes.NpgsqlDbType.Integer) { Value = versiones.ToArray() },
                new NpgsqlParameter("@usuario", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                    });

                long idEntrega = Convert.ToInt64(result.Rows[0]["id_entrega"]);

                MessageBox.Show($"Entrega confirmada. ID: {idEntrega}", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Registrar impresión de hoja carta
                //try
                //{
                //    _db.ExecuteNonQuery(
                //        "SELECT public.fn_registrar_impresion_entrega(@id, @imp, @res, @err, @usr)",
                //        new[]
                //        {
                //    new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEntrega },
                //    new NpgsqlParameter("@imp", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "ALMACEN-PC" },
                //    new NpgsqlParameter("@res", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "ENVIADO_A_COLA" },
                //    new NpgsqlParameter("@err", NpgsqlTypes.NpgsqlDbType.Text) { Value = DBNull.Value },
                //    new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                //        });
                //}
                //catch (Exception exImp)
                //{
                //    System.Diagnostics.Debug.WriteLine("No se pudo registrar impresión: " + exImp.Message);
                //}

                //if (Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.ENTREGA_IMPRIMIR))
                //{
                //    ImprimirHojaEntrega(idEntrega);
                //}
                //else
                //{
                //    MessageBox.Show($"Entrega {idEntrega} confirmada. No tiene permiso para imprimir la hoja carta.",
                //        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (PostgresException pgEx)
            {
                string msg;
                switch (pgEx.SqlState)
                {
                    case "EP001":
                        msg = "La jornada no está CERRADA o no existe.";
                        break;
                    case "EP003":
                        msg = "Conflicto de versión. Refresca la lista y reintenta.";
                        break;
                    case "EP004":
                        // 🔥 Ya no debería salir por bloqueo de C#. Si sale, es porque TODAVÍA
                        //    hay etiquetas PENDIENTE_REVISION y tú no las seleccionaste.
                        //    → Ver CAMBIO 3 en la función SQL.
                        msg = "La función SQL exige que NO queden etiquetas PENDIENTE_REVISION " +
                              "en la jornada. Ver CAMBIO 3.";
                        break;
                    case "EP005":
                        msg = "Alguna etiqueta no existe o ya no está en estado PENDIENTE_REVISION.";
                        break;
                    case "EP006":
                        msg = "Selección vacía o arreglos inválidos.";
                        break;
                    default:
                        msg = pgEx.MessageText;
                        break;
                }
                MessageBox.Show($"No se pudo confirmar ({pgEx.SqlState}):\n{msg}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                CargarPendientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado al confirmar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // IMPRESIÓN DE HOJA CARTA DE ENTREGA
        // =====================================================================

        /// <summary>
        /// Obtiene los datos completos de una entrega (encabezado + detalles).
        /// </summary>
        private DataTable ObtenerDatosImpresion(long idEntrega)
        {
            string query = @"
        SELECT 
            en.folio                        AS entrega_folio,
            en.confirmada_en,
            j.fecha_operativa,
            tc.nombre                       AS turno_nombre,
            ua.usuario                      AS usuario_almacen_nombre,
            e.folio                         AS etiqueta_folio,
            l.lote_codigo,
            o.op_codigo,
            e.numero_cajon,
            e.cantidad_kg,
            e.humedad,
            e.calidad_grupo,
            ev.calidad_codigos,
            e.jefe_turno_nombre,
            e.coordinador_nombre
        FROM public.entrega en
        JOIN public.jornada j          ON j.id_jornada = en.id_jornada
        JOIN public.turno_catalogo tc  ON tc.id_turno = j.id_turno
        JOIN public.usuario_ref ua     ON ua.id_usuario = en.id_usuario_almacen
        JOIN public.entrega_detalle ed ON ed.id_entrega = en.id_entrega
        JOIN public.etiqueta e         ON e.id_etiqueta = ed.id_etiqueta
        JOIN public.etiqueta_version ev ON ev.id_version = ed.id_version
        LEFT JOIN public.lote l        ON l.id_lote = e.id_lote
        LEFT JOIN public.op o          ON o.id_op = l.id_op
        WHERE en.id_entrega = @id_entrega
        ORDER BY e.numero_cajon";

            return _db.ExecuteSelectQuery(query, new[]
            {
        new NpgsqlParameter("@id_entrega", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEntrega }
    });
        }

        /// <summary>
        /// Imprime la hoja carta con la tabla de etiquetas entregadas y las firmas.
        /// </summary>
        private void ImprimirHojaEntrega(long idEntrega)
        {
            // 1. Cargar datos
            DataTable dt;
            try
            {
                dt = ObtenerDatosImpresion(idEntrega);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los datos para imprimir:\n" + ex.Message,
                    "Error de impresión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay etiquetas para imprimir en esta entrega.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Configurar PrintDocument
            using (PrintDocument printDoc = new PrintDocument())
            {
                // Hoja carta (Letter) vertical = 8.5" x 11" = 850 x 1100 centésimas de pulgada
                printDoc.DefaultPageSettings.PaperSize = new PaperSize("Letter", 850, 1100);
                printDoc.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60); // 0.6 pulgadas

                // Variables de estado entre páginas
                int filaActual = 0;
                int paginaActual = 1;
                int totalPaginas = 0;

                // Calcular total de páginas aproximado (solo para mostrar "Página X de Y")
                // Nota: se recalcula al final con la última página impresa
                int filasPorPagina = CalcularFilasPorPagina(printDoc);
                totalPaginas = (int)Math.Ceiling((double)dt.Rows.Count / filasPorPagina);

                printDoc.PrintPage += (sender, e) =>
                {
                    // --- Configurar tipografía y medidas base ---
                    Font tituloFont = new Font("Arial", 12, FontStyle.Bold);
                    Font subtituloFont = new Font("Arial", 9, FontStyle.Bold);
                    Font normalFont = new Font("Arial", 8, FontStyle.Regular); // Arial 8 para los datos de la tabla
                    Font headerFont = new Font("Arial", 8, FontStyle.Bold);
                    Font firmaFont = new Font("Arial", 9, FontStyle.Regular);
                    Font firmaSmallFont = new Font("Arial", 7, FontStyle.Italic);

                    Brush black = Brushes.Black;
                    Pen borderPen = new Pen(Color.Black, 1);

                    float y = e.MarginBounds.Top;
                    float left = e.MarginBounds.Left;
                    float right = e.MarginBounds.Right;
                    float width = right - left;

                    // ===============================================
                    // 1. ENCABEZADO
                    // ===============================================
                    e.Graphics.DrawString("ETIQUETAPRO — HOJA DE ENTREGA A ALMACÉN",
                        tituloFont, black, left, y);
                    y += 22;

                    // Datos de la entrega (primera fila)
                    string folioEntrega = dt.Rows[0]["entrega_folio"].ToString();
                    DateTime fechaConfirmacion = Convert.ToDateTime(dt.Rows[0]["confirmada_en"]);
                    DateTime fechaOperativa = Convert.ToDateTime(dt.Rows[0]["fecha_operativa"]);
                    string turnoNombre = dt.Rows[0]["turno_nombre"].ToString();
                    string usuarioAlmacen = dt.Rows[0]["usuario_almacen_nombre"].ToString();

                    e.Graphics.DrawString(
                        $"Entrega: {folioEntrega}   |   Jornada: {fechaOperativa:yyyy-MM-dd}   |   Turno: {turnoNombre}",
                        subtituloFont, black, left, y);
                    y += 15;

                    e.Graphics.DrawString(
                        $"Confirmada: {fechaConfirmacion:dd/MM/yyyy HH:mm}   |   Almacén: {usuarioAlmacen}   |   Etiquetas: {dt.Rows.Count}",
                        normalFont, black, left, y);
                    y += 12;

                    // Línea separadora
                    e.Graphics.DrawLine(borderPen, left, y, right, y);
                    y += 8;

                    // ===============================================
                    // 2. TABLA — Definición de columnas
                    // ===============================================
                    // Los anchos suman 1.00 (100%). Se ampliaron Lote y textos largos.
                    var columnas = new[]
{
    new { Titulo = "#",              Ancho = 0.04f, Alineacion = StringAlignment.Center },
    new { Titulo = "Folio",          Ancho = 0.12f, Alineacion = StringAlignment.Near },
    new { Titulo = "Lote",           Ancho = 0.13f, Alineacion = StringAlignment.Near },
    new { Titulo = "OP",             Ancho = 0.06f, Alineacion = StringAlignment.Near },
    new { Titulo = "Cajón",          Ancho = 0.07f, Alineacion = StringAlignment.Center }, // 🔥 Subimos a 7%
    new { Titulo = "Kg",             Ancho = 0.06f, Alineacion = StringAlignment.Far },
    new { Titulo = "Humedad",        Ancho = 0.08f, Alineacion = StringAlignment.Far },    // 🔥 Subimos a 8%
    new { Titulo = "Calidad",        Ancho = 0.09f, Alineacion = StringAlignment.Near },
    new { Titulo = "Jefe Turno",     Ancho = 0.17f, Alineacion = StringAlignment.Near },
    new { Titulo = "Coord. Calidad", Ancho = 0.18f, Alineacion = StringAlignment.Near }
};
                    // Total = 0.04 + 0.12 + 0.13 + 0.06 + 0.07 + 0.06 + 0.08 + 0.09 + 0.17 + 0.18 = 1.00

                    float alturaFila = 18f;   // Alto mínimo para filas de datos
                    float headerHeight = 32f; // Ya no se usa realmente porque lo forzamos a 32 en DibujarFilaTabla, pero es buena práctica tenerlo

                    // ===============================================
                    // 2. TABLA — Encabezado
                    // ===============================================

                    // Dibujar el encabezado (retorna la altura real que usó, que ahora es fija)
                    float alturaHeader = DibujarFilaTabla(e.Graphics, left, y, width, columnas,
                        columnas.Select(c => c.Titulo).ToArray(),
                        headerFont, black, borderPen, headerHeight, true);

                    // 🔥 CLAVE: Avanzamos la Y exactamente el alto que ocupó el encabezado.
                    y += alturaHeader;

                    // ===============================================
                    // 3. FILAS — Mientras quepan en la página
                    // ===============================================
                    float espacioReservadoFirmas = 140f;

                    while (filaActual < dt.Rows.Count)
                    {
                        DataRow row = dt.Rows[filaActual];
                        string[] valores = new[]
                        {
        (filaActual + 1).ToString(),
        row["etiqueta_folio"].ToString(),
        row["lote_codigo"].ToString(),
        row["op_codigo"].ToString(),
        row["numero_cajon"].ToString(),
        row["cantidad_kg"] == DBNull.Value ? "" : Convert.ToDecimal(row["cantidad_kg"]).ToString("F2"),
        row["humedad"] == DBNull.Value ? "" : Convert.ToDecimal(row["humedad"]).ToString("F2"),
        row["calidad_grupo"].ToString(),
        row["jefe_turno_nombre"].ToString(),
        row["coordinador_nombre"].ToString()
    };

                        // Calcular el alto de ESTA fila antes de dibujarla para saber si cabe
                        float alturaEstaFila = MedirAlturaFila(e.Graphics, left, width, columnas, valores, normalFont, alturaFila);

                        // Si no cabe la fila + las firmas, salto de página
                        if (y + alturaEstaFila + espacioReservadoFirmas > e.MarginBounds.Bottom)
                        {
                            e.HasMorePages = true;
                            paginaActual++;

                            // Dibujar el pie de página de la hoja actual
                            DibujarPiePagina(e.Graphics, left, right, e.MarginBounds.Bottom,
                                paginaActual, totalPaginas, firmaFont, firmaSmallFont, borderPen);

                            return; // Salir para que se imprima la siguiente página
                        }

                        // Dibujar la fila de datos (retorna el alto real usado)
                        float alturaUsada = DibujarFilaTabla(e.Graphics, left, y, width, columnas,
                            valores, normalFont, black, borderPen, alturaFila, false);

                        y += alturaUsada;
                        filaActual++;
                    }

                    // ===============================================
                    // 4. FIRMAS AL FINAL DE LA ÚLTIMA PÁGINA
                    // ===============================================
                    DibujarFirmas(e.Graphics, left, y + 20, width, firmaFont, firmaSmallFont, borderPen);

                    // ===============================================
                    // 5. PIE DE PÁGINA DE LA ÚLTIMA PÁGINA
                    // ===============================================
                    DibujarPiePagina(e.Graphics, left, right, e.MarginBounds.Bottom,
                        paginaActual, totalPaginas, firmaFont, firmaSmallFont, borderPen);

                    e.HasMorePages = false;

                    // Liberar recursos de fuentes
                    tituloFont.Dispose();
                    subtituloFont.Dispose();
                    normalFont.Dispose();
                    headerFont.Dispose();
                    firmaFont.Dispose();
                    firmaSmallFont.Dispose();
                    borderPen.Dispose();
                };

                // 3. Mostrar diálogo de impresión
                using (PrintDialog dlg = new PrintDialog())
                {
                    dlg.Document = printDoc;
                    dlg.UseEXDialog = true;

                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        try
                        {
                            printDoc.Print();

                            // Registrar resultado de impresión exitosa (opcional)
                            try
                            {
                                _db.ExecuteNonQuery(
                                    "SELECT public.fn_registrar_impresion_entrega(@id, @imp, @res, @err, @usr)",
                                    new[]
                                    {
                                new NpgsqlParameter("@id", NpgsqlTypes.NpgsqlDbType.Bigint) { Value = idEntrega },
                                new NpgsqlParameter("@imp", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = dlg.PrinterSettings.PrinterName },
                                new NpgsqlParameter("@res", NpgsqlTypes.NpgsqlDbType.Varchar) { Value = "ENVIADO_A_COLA" },
                                new NpgsqlParameter("@err", NpgsqlTypes.NpgsqlDbType.Text) { Value = DBNull.Value },
                                new NpgsqlParameter("@usr", NpgsqlTypes.NpgsqlDbType.Integer) { Value = Sesion.Actual.IdUsuario }
                                    });
                            }
                            catch (Exception exImp)
                            {
                                System.Diagnostics.Debug.WriteLine("No se pudo registrar impresión final: " + exImp.Message);
                            }

                            MessageBox.Show($"Hoja de entrega {idEntrega} enviada a la impresora.",
                                "Impresión exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error al imprimir:\n" + ex.Message,
                                "Error de impresión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Mide la altura que requerirá una fila (sin dibujarla aún).
        /// </summary>
        private float MedirAlturaFila(Graphics g, float x, float totalWidth, dynamic[] columnas, string[] valores, Font font, float minAltura)
        {
            float alturaMaximaRequerida = minAltura;

            for (int i = 0; i < columnas.Length; i++)
            {
                float colWidth = totalWidth * columnas[i].Ancho;
                using (var sfMedida = new StringFormat
                {
                    Alignment = columnas[i].Alineacion,
                    FormatFlags = StringFormatFlags.LineLimit
                })
                {
                    // Medimos con el mismo margen que usamos para dibujar (colWidth - 6)
                    SizeF medida = g.MeasureString(valores[i], font, new SizeF(colWidth - 6, 9999), sfMedida);
                    if (medida.Height > alturaMaximaRequerida)
                    {
                        alturaMaximaRequerida = medida.Height;
                    }
                }
            }

            return alturaMaximaRequerida + 6f; // El mismo padding que en DibujarFilaTabla
        }
        /// <summary>
        /// Calcula cuántas filas caben en una página (para estimar total de páginas).
        /// </summary>
        private int CalcularFilasPorPagina(PrintDocument doc)
        {
            // Asumimos: encabezado (~90px) + header tabla (~22px) + firmas (~140px)
            float utilHeight = doc.DefaultPageSettings.PaperSize.Height
                             - doc.DefaultPageSettings.Margins.Top
                             - doc.DefaultPageSettings.Margins.Bottom
                             - 90   // encabezado
                             - 22   // header tabla
                             - 140; // firmas
            return Math.Max(1, (int)(utilHeight / 18f));
        }

        /// <summary>
        /// Dibuja una fila calculando su altura dinámica para que el texto quepa (Wrap Text).
        /// Retorna la altura real que ocupó la fila.
        /// </summary>
        private float DibujarFilaTabla(Graphics g, float x, float y, float totalWidth,
    dynamic[] columnas, string[] valores, Font font, Brush textBrush, Pen borderPen,
    float minAltura, bool esHeader)
        {
            float acumulado = 0f;
            float alturaFinal;

            if (esHeader)
            {
                // 🔥 FIJAMOS la altura del encabezado a 32 para que quepan 2 líneas (Cajón, Humedad)
                // sin que se empalme con la primera fila de datos.
                alturaFinal = 32f;
            }
            else
            {
                // Para las filas de datos, calculamos la altura dinámica
                float alturaMaximaRequerida = minAltura;
                for (int i = 0; i < columnas.Length; i++)
                {
                    float colWidth = totalWidth * columnas[i].Ancho;
                    var textRect = new RectangleF(0, 0, colWidth - 6, 9999);

                    using (var sfMedida = new StringFormat
                    {
                        Alignment = columnas[i].Alineacion,
                        FormatFlags = StringFormatFlags.LineLimit
                    })
                    {
                        SizeF medida = g.MeasureString(valores[i], font, new SizeF(textRect.Width, 9999), sfMedida);
                        if (medida.Height > alturaMaximaRequerida)
                        {
                            alturaMaximaRequerida = medida.Height;
                        }
                    }
                }
                alturaFinal = alturaMaximaRequerida + 6f;
            }

            // 2. Dibujar los rectángulos y el texto
            for (int i = 0; i < columnas.Length; i++)
            {
                float colWidth = totalWidth * columnas[i].Ancho;
                var rect = new RectangleF(x + acumulado, y, colWidth, alturaFinal);

                if (esHeader)
                {
                    g.FillRectangle(new SolidBrush(Color.FromArgb(230, 230, 230)), rect);
                }
                g.DrawRectangle(borderPen, rect.X, rect.Y, rect.Width, rect.Height);

                var sf = new StringFormat
                {
                    Alignment = columnas[i].Alineacion,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.None,
                    FormatFlags = StringFormatFlags.LineLimit
                };

                var textRect = new RectangleF(
                    rect.X + 2,
                    rect.Y + 2,
                    rect.Width - 4,
                    rect.Height - 4);

                g.DrawString(valores[i], font, textBrush, textRect, sf);
                acumulado += colWidth;
            }

            return alturaFinal;
        }

        /// <summary>
        /// Dibuja la sección de firmas al final de la hoja.
        /// </summary>
        private void DibujarFirmas(Graphics g, float x, float y, float anchoTotal,
            Font firmaFont, Font firmaSmallFont, Pen borderPen)
        {
            float anchoMitad = anchoTotal / 2f - 20f;
            float margenEntre = 40f;

            // Fila 1: Producción | Calidad
            float yLinea1 = y + 30;
            g.DrawLine(borderPen, x, yLinea1, x + anchoMitad, yLinea1);
            g.DrawLine(borderPen, x + anchoMitad + margenEntre, yLinea1,
                x + anchoTotal, yLinea1);

            g.DrawString("Producción", firmaFont, Brushes.Black,
                x + 5, yLinea1 + 3);
            g.DrawString("(Nombre y firma)", firmaSmallFont, Brushes.Black,
                x + 5, yLinea1 + 18);

            g.DrawString("Calidad", firmaFont, Brushes.Black,
                x + anchoMitad + margenEntre + 5, yLinea1 + 3);
            g.DrawString("(Nombre y firma)", firmaSmallFont, Brushes.Black,
                x + anchoMitad + margenEntre + 5, yLinea1 + 18);

            // Fila 2: Fecha de entrega | Recibido por almacén
            float yLinea2 = yLinea1 + 60;
            g.DrawLine(borderPen, x, yLinea2, x + anchoMitad, yLinea2);
            g.DrawLine(borderPen, x + anchoMitad + margenEntre, yLinea2,
                x + anchoTotal, yLinea2);

            g.DrawString("Fecha de entrega a almacén:", firmaFont, Brushes.Black,
                x + 5, yLinea2 + 3);
            g.DrawString("__ / __ / ______", firmaSmallFont, Brushes.Black,
                x + 5, yLinea2 + 18);

            g.DrawString("Recibido por almacén:", firmaFont, Brushes.Black,
                x + anchoMitad + margenEntre + 5, yLinea2 + 3);
            g.DrawString("(Nombre y firma)", firmaSmallFont, Brushes.Black,
                x + anchoMitad + margenEntre + 5, yLinea2 + 18);
        }

        /// <summary>
        /// Dibuja el pie de página con número de página y fecha de impresión.
        /// </summary>
        private void DibujarPiePagina(Graphics g, float left, float right, float bottom,
            int paginaActual, int totalPaginas, Font firmaFont, Font firmaSmallFont,
            Pen borderPen)
        {
            float yPie = bottom - 15;

            // Línea separadora
            g.DrawLine(borderPen, left, yPie - 8, right, yPie - 8);

            // Texto izquierdo: fecha de impresión
            string fechaImpresion = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            g.DrawString($"Impreso: {fechaImpresion}", firmaSmallFont,
                Brushes.Black, left, yPie);

            // Texto derecho: número de página
            string pagTexto = $"Página {paginaActual} de {totalPaginas}";
            SizeF tam = g.MeasureString(pagTexto, firmaSmallFont);
            g.DrawString(pagTexto, firmaSmallFont,
                Brushes.Black, right - tam.Width, yPie);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarPendientes();
        }
        private void btnSeleccionarTodos_Click(object sender, EventArgs e)
        {
            if (gridPendientes == null || gridPendientes.Rows.Count == 0)
            {
                MessageBox.Show("No hay filas para seleccionar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 🔥 1. Detectar si TODAS las filas ya están marcadas
            bool todasSeleccionadas = true;
            foreach (DataGridViewRow row in gridPendientes.Rows)
            {
                if (row.IsNewRow) continue;

                // Ajusta el nombre de la columna a tu caso real (ver nota abajo)
                object cellValue = row.Cells["chkSeleccionada"].Value;
                if (cellValue == null || Convert.ToBoolean(cellValue) == false)
                {
                    todasSeleccionadas = false;
                    break;
                }
            }

            // 🔥 2. Si todas están marcadas → desmarcar todas
            // 🔥 Si no → marcar todas
            bool nuevoValor = !todasSeleccionadas;

            gridPendientes.SuspendLayout();
            try
            {
                foreach (DataGridViewRow row in gridPendientes.Rows)
                {
                    if (row.IsNewRow) continue;
                    row.Cells["chkSeleccionada"].Value = nuevoValor;
                }
            }
            finally
            {
                gridPendientes.ResumeLayout();
                gridPendientes.Refresh();
            }

            // 🔥 3. Opcional: cambiar el texto del botón dinámicamente
            btnSeleccionarTodos.Text = nuevoValor ? "Deseleccionar todos" : "Seleccionar todos";
        }
    }
}