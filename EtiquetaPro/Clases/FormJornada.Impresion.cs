using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Jornada
{
    public partial class FormJornada
    {
        private long _idJornadaImpresion;
        private System.Windows.Forms.Timer _timerImpresionJornada;

        private void InicializarImpresionJornada()
        {
            btn_ImprimirJornada.Enabled = false;

            // Evitar crear temporizadores duplicados.
            if (_timerImpresionJornada != null)
            {
                ActualizarEstadoImpresionJornada();
                _timerImpresionJornada.Start();
                return;
            }

            if (components == null)
            {
                components = new System.ComponentModel.Container();
            }

            _timerImpresionJornada =
                new System.Windows.Forms.Timer(components);

            // Revisar cada 5 segundos.
            _timerImpresionJornada.Interval = 5000;

            _timerImpresionJornada.Tick += (sender, e) =>
            {
                if (IsDisposed || Disposing || !Visible)
                    return;

                _timerImpresionJornada.Stop();

                try
                {
                    bool estabaHabilitado = btn_ImprimirJornada.Enabled;

                    // Cierra jornadas vencidas, consulta su estado
                    // y habilita el botón cuando corresponde.
                    bool puedeImprimir = ActualizarEstadoImpresionJornada();

                    // Actualizar también el texto del formulario
                    // cuando se detecta que terminó la jornada.
                    if (puedeImprimir && !estabaHabilitado)
                    {
                        CargarJornadaActual();
                    }
                }
                finally
                {
                    if (!IsDisposed && !Disposing)
                    {
                        _timerImpresionJornada.Start();
                    }
                }
            };

            ActualizarEstadoImpresionJornada();
            _timerImpresionJornada.Start();
        }

        private bool ActualizarEstadoImpresionJornada()
        {
            btn_ImprimirJornada.Enabled = false;
            _idJornadaImpresion = 0;

            if (!Sesion.HaySesion ||
                !Permisos.TienePermiso(
                    Sesion.Actual,
                    PermisoCodigos.JORNADA_ABRIR))
            {
                return false;
            }

            try
            {
                _db.ExecuteScalarInt(
                    "SELECT public.fn_cerrar_jornadas_vencidas()");

                const string sql = @"
                    SELECT
                        id_jornada,
                        fecha_operativa,
                        estado,
                        (
                            estado = 'CERRADA'
                            AND now() >= fin_real
                        ) AS puede_imprimir
                    FROM public.jornada
                    ORDER BY
                        CASE
                            WHEN estado = 'ABIERTA' THEN 0
                            ELSE 1
                        END,
                        inicio_real DESC,
                        id_jornada DESC
                    LIMIT 1;";

                using (var datos = _db.ExecuteSelectQuery(sql))
                {
                    if (datos == null || datos.Rows.Count == 0)
                    {
                        return false;
                    }

                    DataRow fila = datos.Rows[0];

                    if (fila["puede_imprimir"] == DBNull.Value ||
                        !Convert.ToBoolean(fila["puede_imprimir"]))
                    {
                        return false;
                    }

                    _idJornadaImpresion =
                        Convert.ToInt64(fila["id_jornada"]);

                    btn_ImprimirJornada.Enabled = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "No se pudo verificar la jornada: " + ex.Message);

                return false;
            }
        }

        private void ImprimirJornadaCerrada()
        {
            if (!ActualizarEstadoImpresionJornada())
            {
                MessageBox.Show(
                    this,
                    "La jornada debe estar cerrada y su horario "
                    + "debe haber terminado para imprimir.\n\n"
                    + "Si ya terminó, verifica la conexión "
                    + "a la base de datos.",
                    "Impresión de jornada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            long idJornada = _idJornadaImpresion;

            try
            {
                const string sql = @"
                    SELECT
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
                    FROM public.jornada j
                    JOIN public.turno_catalogo tc
                        ON tc.id_turno = j.id_turno
                    JOIN public.etiqueta e
                        ON e.id_jornada = j.id_jornada
                    LEFT JOIN public.lote l
                        ON l.id_lote = e.id_lote
                    LEFT JOIN public.op o
                        ON o.id_op = l.id_op
                    WHERE j.id_jornada = @id
                      AND j.estado = 'CERRADA'
                      AND now() >= j.fin_real
                      AND e.estado_ciclo NOT IN
                          ('BORRADOR', 'ANULADA', 'REEMPLAZADA')
                    ORDER BY e.numero_cajon, e.folio;";

                var parametros = new[]
                {
                    new NpgsqlParameter(
                        "@id",
                        NpgsqlTypes.NpgsqlDbType.Bigint)
                    {
                        Value = idJornada
                    }
                };

                using (var datos = _db.ExecuteSelectQuery(
                    sql, parametros))
                {
                    if (datos == null || datos.Rows.Count == 0)
                    {
                        MessageBox.Show(
                            this,
                            "La jornada no tiene etiquetas disponibles "
                            + "para imprimir o su estado cambió.",
                            "Sin datos",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        return;
                    }

                    string supervisor = Sesion.Actual.Usuario;
                    DateTime fechaImpresion = DateTime.Now;

                    GenerarHojaJornada(
                        datos,
                        idJornada,
                        supervisor,
                        fechaImpresion);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "No se pudo imprimir la jornada:\n\n" + ex.Message,
                    "Error de impresión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string TextoHoja(
            DataRow fila,
            string columna)
        {
            return fila.IsNull(columna)
                ? ""
                : Convert.ToString(fila[columna]);
        }

        private static string NumeroHoja(
            DataRow fila,
            string columna)
        {
            return fila.IsNull(columna)
                ? ""
                : Convert.ToDecimal(fila[columna]).ToString("N2");
        }

        internal void GenerarHojaJornada(
    DataTable datos,
    long idJornada,
    string supervisor,
    DateTime fechaImpresion,
    IWin32Window propietario = null,
    string folioExistente = null)
        {
            if (!Permisos.TienePermiso(
    Sesion.Actual,
    PermisoCodigos.ENTREGA_IMPRIMIR))
            {
                throw new UnauthorizedAccessException(
                    "No tienes permiso para imprimir hojas de jornada.");
            }

            IWin32Window ventanaPropietaria = propietario ?? this;

            string[] titulos =
            {
                "#",
                "Folio",
                "Lote",
                "OP",
                "Cajón",
                "Kg",
                "Humedad",
                "AW",
                "Calidad",
                "Jefe Turno",
                "Coord. Calidad",
                "Comentarios"
            };

            // Los anchos suman el 100% del espacio disponible.
            float[] proporciones =
            {
    0.03f, // #
    0.095f, // Folio
    0.095f, // Lote
    0.05f, // OP
    0.045f, // Cajón
    0.055f, // Kg
    0.06f, // Humedad
    0.05f, // AW
    0.15f, // Calidad: más espacio para los estados
    0.11f, // Jefe Turno
    0.11f, // Coord. Calidad
    0.15f  // Comentarios: más compacta
};

            DateTime fechaJornada = Convert.ToDateTime(
                datos.Rows[0]["fecha_operativa"]);

            string turno = TextoHoja(
                datos.Rows[0], "turno_nombre");

            string folioEntrega = "Pendiente";
            string confirmacionEntrega = "Pendiente";
            string usuarioAlmacen = "Pendiente";

            const string sqlEncabezado = @"
    SELECT
        en.folio AS entrega_folio,
        en.confirmada_en,
        ua.usuario AS usuario_almacen_nombre
    FROM public.entrega en
    LEFT JOIN public.usuario_ref ua
        ON ua.id_usuario = en.id_usuario_almacen
    WHERE en.id_jornada = @id_jornada
    ORDER BY en.confirmada_en, en.id_entrega;";

            using (var encabezado = _db.ExecuteSelectQuery(
                sqlEncabezado,
                new[]
                {
        new NpgsqlParameter(
            "@id_jornada",
            NpgsqlTypes.NpgsqlDbType.Bigint)
        {
            Value = idJornada
        }
                }))
            {
                if (encabezado != null && encabezado.Rows.Count > 0)
                {
                    var folios = new System.Collections.Generic.List<string>();
                    var fechas = new System.Collections.Generic.List<string>();
                    var usuarios = new System.Collections.Generic.List<string>();

                    foreach (DataRow fila in encabezado.Rows)
                    {
                        folios.Add(TextoHoja(fila, "entrega_folio"));

                        string fecha = fila.IsNull("confirmada_en")
                            ? "Pendiente"
                            : Convert.ToDateTime(fila["confirmada_en"])
                                .ToString("dd/MM/yyyy HH:mm");

                        if (!fechas.Contains(fecha))
                            fechas.Add(fecha);

                        string usuario = TextoHoja(
                            fila, "usuario_almacen_nombre");

                        if (string.IsNullOrWhiteSpace(usuario))
                            usuario = "Pendiente";

                        if (!usuarios.Contains(usuario))
                            usuarios.Add(usuario);
                    }

                    confirmacionEntrega = string.Join(", ", fechas);
                    usuarioAlmacen = string.Join(", ", usuarios);
                }
            }

            using (var documento = new PrintDocument())
            using (var titulo = new Font(
                "Arial", 12F, FontStyle.Bold))
            using (var normal = new Font("Arial", 8F))
            using (var negrita = new Font(
                "Arial", 8F, FontStyle.Bold))
            using (var firma = new Font("Arial", 9F))
            using (var borde = new Pen(
                Color.FromArgb(100, 100, 100)))
            {
                documento.DocumentName = "Jornada_" + idJornada;

                documento.DefaultPageSettings.PaperSize =
                    new PaperSize("Carta", 850, 1100);

                documento.DefaultPageSettings.Landscape = false;

                documento.DefaultPageSettings.Margins =
                    new Margins(60, 60, 60, 60);

                int filaActual = 0;
                int pagina = 1;

                documento.BeginPrint += (s, e) =>
                {
                    filaActual = 0;
                    pagina = 1;
                };

                documento.PrintPage += (s, e) =>
                {
                    Graphics g = e.Graphics;

                    float x = e.MarginBounds.Left;
                    float y = e.MarginBounds.Top;
                    float ancho = e.MarginBounds.Width;

                    // ===============================================
                    // 1. ENCABEZADO
                    // ===============================================
                    g.DrawString(
                        "ETIQUETAPRO — HOJA DE ENTREGA A ALMACÉN",
                        titulo,
                        Brushes.Black,
                        x,
                        y);

                    y += 22;

                    string lineaEntrega =
                        $"Entrega: {folioEntrega}   |   " +
                        $"Jornada: {fechaJornada:yyyy-MM-dd}   |   " +
                        $"Turno: {turno}";

                    string lineaConfirmacion = $"Etiquetas: {datos.Rows.Count}";

                    using (var subtitulo = new Font("Arial", 9F, FontStyle.Bold))
                    using (var formatoEncabezado = new StringFormat())
                    {
                        formatoEncabezado.Trimming = StringTrimming.None;

                        // Mantener el espacio original cuando cabe en una línea.
                        // Aumentar la altura si existen varias entregas.
                        float altoEntrega = Math.Max(
                            15F,
                            (float)Math.Ceiling(
                                g.MeasureString(
                                    lineaEntrega,
                                    subtitulo,
                                    new SizeF(ancho, 10000),
                                    formatoEncabezado).Height));

                        g.DrawString(
                            lineaEntrega,
                            subtitulo,
                            Brushes.Black,
                            new RectangleF(x, y, ancho, altoEntrega),
                            formatoEncabezado);

                        y += altoEntrega;

                        float altoConfirmacion = Math.Max(
                            12F,
                            (float)Math.Ceiling(
                                g.MeasureString(
                                    lineaConfirmacion,
                                    normal,
                                    new SizeF(ancho, 10000),
                                    formatoEncabezado).Height));

                        g.DrawString(
                            lineaConfirmacion,
                            normal,
                            Brushes.Black,
                            new RectangleF(x, y, ancho, altoConfirmacion),
                            formatoEncabezado);

                        y += altoConfirmacion;
                    }

                    // Línea separadora.
                    g.DrawLine(
                        borde,
                        x,
                        y,
                        x + ancho,
                        y);

                    y += 8;

                    // Encabezados de tabla.
                    DibujarFilaHoja(
                        g, x, y, ancho, 32,
                        proporciones, titulos,
                        negrita, borde, true);

                    y += 32;

                    // Espacio reservado para firmas y pie.
                    float limiteTabla =
                        e.MarginBounds.Bottom - 125;

                    float capacidadPagina = limiteTabla - y;

                    while (filaActual < datos.Rows.Count)
                    {
                        DataRow fila = datos.Rows[filaActual];

                        string[] valores =
                        {
                            (filaActual + 1).ToString(),
                            TextoHoja(fila, "folio"),
                            TextoHoja(fila, "lote_codigo"),
                            TextoHoja(fila, "op_codigo"),
                            TextoHoja(fila, "numero_cajon"),
                            NumeroHoja(fila, "cantidad_kg"),
                            NumeroHoja(fila, "humedad"),
                            CampoAw.Formatear(CampoAw.DesdeBd(fila["aw"])),
                            TextoHoja(fila, "calidad_detalle"),
                            TextoHoja(fila, "jefe_turno_nombre"),
                            TextoHoja(fila, "coordinador_nombre"),
                            TextoHoja(fila, "comentarios")
                        };

                        float alto = MedirFilaHoja(
                            g, ancho, proporciones,
                            valores, normal);

                        // Impide repetir páginas sin avanzar
                        // si una fila es demasiado grande.
                        if (alto > capacidadPagina)
                        {
                            throw new InvalidOperationException(
                                "El contenido del folio " +
                                TextoHoja(fila, "folio") +
                                " excede el espacio de una página. " +
                                "Se necesita dividir esa fila "
                                + "en varias páginas.");
                        }

                        if (y + alto > limiteTabla)
                        {
                            break;
                        }

                        DibujarFilaHoja(
    g, x, y, ancho, alto,
    proporciones, valores,
    normal, borde, false,
    TextoHoja(fila, "calidad_grupo"));

                        y += alto;
                        filaActual++;
                    }

                    bool ultimaPagina =
                        filaActual >= datos.Rows.Count;

                    if (ultimaPagina)
                    {
                        float inicioFirmas = y + 20;
                        float columna = ancho / 3F;

                        // Producción: usuario que imprime.
                        g.DrawString(
                            "Producción",
                            negrita,
                            Brushes.Black,
                            x,
                            inicioFirmas);

                        g.DrawString(
                            supervisor,
                            firma,
                            Brushes.Black,
                            new RectangleF(
                                x,
                                inicioFirmas + 18,
                                columna - 25,
                                36));

                        g.DrawLine(
                            borde,
                            x,
                            inicioFirmas + 65,
                            x + columna - 25,
                            inicioFirmas + 65);

                        g.DrawString(
                            "Firma",
                            normal,
                            Brushes.Black,
                            x,
                            inicioFirmas + 68);

                        // Fecha actual.
                        g.DrawString(
                            "Fecha de entrega a almacén:",
                            negrita,
                            Brushes.Black,
                            x + columna,
                            inicioFirmas);

                        g.DrawString(
                            fechaImpresion.ToString("dd/MM/yyyy"),
                            firma,
                            Brushes.Black,
                            x + columna,
                            inicioFirmas + 22);

                        // Recibido por almacén.
                        float xAlmacen = x + columna * 2;

                        g.DrawString(
                            "Recibido por almacén:",
                            negrita,
                            Brushes.Black,
                            xAlmacen,
                            inicioFirmas);

                        g.DrawLine(
                            borde,
                            xAlmacen,
                            inicioFirmas + 65,
                            x + ancho,
                            inicioFirmas + 65);

                        g.DrawString(
                            "(Nombre y firma)",
                            normal,
                            Brushes.Black,
                            xAlmacen,
                            inicioFirmas + 68);
                    }

                    // Pie de página.
                    float pie = e.MarginBounds.Bottom - 15;

                    g.DrawLine(
                        borde,
                        x,
                        pie - 5,
                        x + ancho,
                        pie - 5);

                    g.DrawString(
                        "Impreso: " +
                        fechaImpresion.ToString("dd/MM/yyyy HH:mm"),
                        normal,
                        Brushes.Black,
                        x,
                        pie);

                    string textoPagina = "Página " + pagina;

                    float anchoPagina = g.MeasureString(
                        textoPagina, normal).Width;

                    g.DrawString(
                        textoPagina,
                        normal,
                        Brushes.Black,
                        x + ancho - anchoPagina,
                        pie);

                    e.HasMorePages = !ultimaPagina;
                    pagina++;
                };

                using (var dialogo = new PrintDialog())
                {
                    dialogo.Document = documento;
                    dialogo.UseEXDialog = true;
                    dialogo.AllowSomePages = false;
                    dialogo.AllowSelection = false;

                    if (dialogo.ShowDialog(ventanaPropietaria) != DialogResult.OK)
                    {
                        return;
                    }

                    folioEntrega = string.IsNullOrWhiteSpace(folioExistente)
                        ? ObtenerFolioHojaJornada(idJornada)
                        : folioExistente;

                    documento.DocumentName = folioEntrega;

                    documento.Print();

                    MessageBox.Show(
                        ventanaPropietaria,
                        "La hoja de la jornada se envió a la impresora.",
                        "Impresión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private static float MedirFilaHoja(
    Graphics g,
    float ancho,
    float[] proporciones,
    string[] valores,
    Font fuente)
        {
            float alto = 24F;

            using (var formato = new StringFormat())
            {
                formato.Trimming = StringTrimming.None;
                formato.FormatFlags = 0;

                for (int i = 0; i < valores.Length; i++)
                {
                    float anchoTexto = ancho * proporciones[i] - 8F;

                    SizeF medida = g.MeasureString(
                        valores[i] ?? "",
                        fuente,
                        new SizeF(anchoTexto, 10000F),
                        formato);

                    alto = Math.Max(
                        alto,
                        (float)Math.Ceiling(medida.Height) + 10F);
                }
            }

            return alto;
        }

        private static void DibujarFilaHoja(
    Graphics g,
    float x,
    float y,
    float ancho,
    float alto,
    float[] proporciones,
    string[] valores,
    Font fuente,
    Pen borde,
    bool encabezado,
string grupoCalidad = null)
        {
            using (var fondoEncabezado = new SolidBrush(
                Color.FromArgb(230, 230, 230)))
            using (var formato = new StringFormat())
            {
                // Conservar el ajuste de texto en varios renglones.
                formato.FormatFlags = 0;
                formato.Trimming = StringTrimming.None;
                formato.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < valores.Length; i++)
                {
                    float anchoColumna = ancho * proporciones[i];

                    var celda = new RectangleF(
                        x, y, anchoColumna, alto);

                    Color colorTexto = Color.Black;
                    Color colorFondo = Color.Empty;

                    if (encabezado)
                    {
                        g.FillRectangle(fondoEncabezado, celda);
                    }
                    else if (i == 8) // Columna Calidad (se recorrió por AW).
                    {
                        // El texto muestra los estados; el grupo determina el color.
                        string calidad = (grupoCalidad ?? "")
                            .Trim()
                            .ToUpperInvariant();

                        switch (calidad)
                        {
                            case "VERDE":
                            case "APROBADO":
                                colorFondo = Color.FromArgb(220, 240, 226);
                                colorTexto = Color.FromArgb(25, 90, 50);
                                break;

                            case "AMARILLO":
                                colorFondo = Color.FromArgb(255, 242, 194);
                                colorTexto = Color.FromArgb(105, 75, 0);
                                break;

                            case "ROJO":
                            case "RECHAZO":
                                colorFondo = Color.FromArgb(250, 222, 222);
                                colorTexto = Color.FromArgb(145, 35, 35);
                                break;
                        }

                        if (!colorFondo.IsEmpty)
                        {
                            using (var fondoCalidad = new SolidBrush(colorFondo))
                            {
                                g.FillRectangle(fondoCalidad, celda);
                            }
                        }
                    }

                    // Dibujar el borde después del fondo.
                    g.DrawRectangle(
                        borde,
                        celda.X,
                        celda.Y,
                        celda.Width,
                        celda.Height);

                    if (i == 0 || i == 4 || (!encabezado && i == 8))
                    {
                        formato.Alignment = StringAlignment.Center;
                    }
                    else if (i == 5 || i == 6 || i == 7) // Kg, Humedad, AW
                    {
                        formato.Alignment = StringAlignment.Far;
                    }
                    else
                    {
                        formato.Alignment = StringAlignment.Near;
                    }

                    var areaTexto = new RectangleF(
                        x + 4F,
                        y + 4F,
                        anchoColumna - 8F,
                        alto - 8F);

                    using (var pincelTexto = new SolidBrush(colorTexto))
                    {
                        g.DrawString(
                            valores[i] ?? "",
                            fuente,
                            pincelTexto,
                            areaTexto,
                            formato);
                    }

                    x += anchoColumna;
                }
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormJornada
            // 
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "FormJornada";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.ResumeLayout(false);

        }
    }
}