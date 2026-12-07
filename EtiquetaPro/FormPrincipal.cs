using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;
using MetroFramework.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EtiquetaPro
{
    public partial class FormPrincipal : MetroForm, IPrincipalHost
    {
        // TIMER PARA CIERRE AUTOMÁTICO DE JORNADAS
        private System.Windows.Forms.Timer _timerJornadas;
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private readonly NotificacionService _notificaciones = new NotificacionService();
        private DateTime _ultimaActualizacionNotif = DateTime.MinValue;
        // null = aún no se sabe; true/false = estado de la última revisión de jornada
        private bool? _hayJornadaAbierta = null;
        private string _ultimoTurnoAbierto = string.Empty;

        /// <summary>True si la ventana se cerró por "Cerrar Sesión" (Program vuelve al login).</summary>
        public bool CerrarSesion { get; private set; }
        public FormPrincipal()
        {
            InitializeComponent();
            this.Load += FormPrincipal_Load;
            // Al cambiar el tamaño de la ventana se reacomoda la barra de estado.
            pnlStatus.Resize += (s, e) => AjustarBarraEstado();
            // Al volver de cualquier formulario hijo se actualiza el aviso (máx. cada 5 s)
            this.Activated += FormPrincipal_Activated;
            // Cerrar sesión: pide confirmación y regresa al login (ver Program.cs).
            btn_cerrar_sesion.Click += btn_cerrar_sesion_Click;
        }


        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            if (!Sesion.HaySesion)
            {
                MessageBox.Show("No hay sesión activa. Cerrando aplicación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Mostrar datos en la barra de estado
            lblUsuario.Text = "Usuario: " + Sesion.Actual.Usuario;
            lblPerfil.Text = "Perfil: " + Sesion.Actual.Perfil.ToDisplayNombre();

            // Aplicar reglas de visibilidad según el perfil
            ConfigurarMenuPorPermisos();
            //Refrescar el estado de la jornada al iniciar
            RefrescarJornada();
            // Aviso de pendientes según el perfil
            ConfigurarNotificaciones();
            // 🔥 INICIALIZAR TIMER DE CIERRE DE JORNADAS
            _timerJornadas = new System.Windows.Forms.Timer();
            _timerJornadas.Interval = 60000; // 60,000 milisegundos = 1 minuto
            _timerJornadas.Tick += TimerJornadas_Tick;
            _timerJornadas.Start();
        }
        private async void TimerJornadas_Tick(object sender, EventArgs e)
        {
            // Lo ejecutamos en un hilo separado para no congelar la UI principal
            await System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    _db.ExecuteScalarInt("SELECT public.fn_cerrar_jornadas_vencidas()");

                    // Opcional: Si quieres que la etiqueta de "Jornada: Turno X" 
                    // se actualice en tiempo real si se acaba de cerrar.
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        // Esto ya se ejecuta en el hilo de UI de forma segura
                        RefrescarJornada();
                        RefrescarNotificaciones();
                    });
                }
                catch (Exception ex)
                {
                    // Silencioso para no molestar al usuario con MessageBox cada minuto
                    System.Diagnostics.Debug.WriteLine("Error en timer de jornadas: " + ex.Message);
                }
            });
        }

        private void ConfigurarMenuPorPermisos()
        {
            var perfil = Sesion.Actual.Perfil;

            // Ejemplo: Ocultar botones si no tienen permiso
            btn_MenuAdmin.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.CATALOGO_ADMIN);
            btn_MenuJornada.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.JORNADA_ABRIR);
            btn_MenuCaptura.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ETIQUETA_CREAR);
            btn_MenuAlmacen.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.REVISION_CONSULTAR);
            btn_MenuEntregas.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ENTREGA_CONSULTAR);
            btn_MenuReportes.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.REPORTE_VER);
            btn_MenuConsulta.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ETIQUETA_CONSULTAR);
            btn_MenuCorrecciones.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ETIQUETA_EDITAR);
            btn_tratamiento.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.TRATAMIENTO_GESTIONAR);
        }

        // =========================================================
        // BARRA DE ESTADO (fuente Tall): acomodo dinámico sin empalmes
        // Orden: Usuario | Perfil | Jornada .......... Notificaciones
        // Las posiciones fijas del diseñador se empalmaban cuando el
        // texto crecía (p. ej. Perfil Supervisor + Jornada + Notificaciones).
        // =========================================================

        /// <summary>
        /// Coloca las etiquetas de la barra en secuencia según su ancho real
        /// (ya con fuente Tall). Notificaciones va pegada a la derecha, pero
        /// nunca invadiendo a Jornada: si no cabe, Jornada se abrevia
        /// ("Sin abrir - abrir nueva" -> "Sin abrir") y, en último caso, se
        /// trunca con "..." conservando el texto completo para restaurarlo
        /// en cuanto haya espacio de nuevo.
        /// </summary>
        private void AjustarBarraEstado()
        {
            if (pnlStatus == null || lblUsuario == null || lblPerfil == null ||
                lblJornada == null || lblNotificaciones == null || !IsHandleCreated)
                return;

            const int margen = 10;
            const int separacion = 16;

            // AutoSize: el Width debe ser el del texto real con fuente Tall.
            lblUsuario.AutoSize = true;
            lblPerfil.AutoSize = true;
            lblJornada.AutoSize = true;
            lblNotificaciones.AutoSize = true;
            pnlStatus.PerformLayout();

            // Si Jornada quedó abreviada en un acomodo anterior, se restaura
            // el texto completo (p. ej. al ensanchar la ventana).
            string guardado = lblJornada.Tag as string;
            string actual = lblJornada.Text ?? string.Empty;
            if (!string.IsNullOrEmpty(guardado) && guardado != actual &&
                (actual.EndsWith("...") ||
                 guardado.StartsWith(actual.TrimEnd('.')) ||
                 actual == guardado.Replace(" - abrir nueva", string.Empty)))
            {
                lblJornada.Text = guardado;
                pnlStatus.PerformLayout();
            }

            int anchoPanel = pnlStatus.ClientSize.Width;
            int altoPanel = pnlStatus.ClientSize.Height;

            // Grupo izquierdo en secuencia, sin posiciones fijas.
            lblUsuario.Left = margen;
            lblPerfil.Left = lblUsuario.Right + separacion;
            lblJornada.Left = lblPerfil.Right + separacion;

            // Notificaciones: a la derecha si cabe sin invadir a Jornada;
            // si no, justo después de Jornada.
            if (lblNotificaciones.Visible)
            {
                int izquierdaDerecha = anchoPanel - margen - lblNotificaciones.Width;
                int minimoLibre = lblJornada.Right + separacion;
                lblNotificaciones.Left = Math.Max(izquierdaDerecha, minimoLibre);
            }

            // Si Jornada aún se sale (o invade Notificaciones), abreviarla.
            int limite = lblNotificaciones.Visible
                ? lblNotificaciones.Left - separacion
                : anchoPanel - margen;

            if (lblJornada.Right > limite)
            {
                string completo = lblJornada.Text ?? string.Empty;
                string abreviado = completo.Replace(" - abrir nueva", string.Empty);
                if (abreviado != completo)
                {
                    lblJornada.Tag = completo;
                    lblJornada.Text = abreviado;
                    pnlStatus.PerformLayout();
                    limite = lblNotificaciones.Visible
                        ? lblNotificaciones.Left - separacion
                        : anchoPanel - margen;
                }
            }

            if (lblJornada.Right > limite)
            {
                lblJornada.Tag = lblJornada.Text;
                lblJornada.Text = TruncarTexto(
                    lblJornada, lblJornada.Text, limite - lblJornada.Left);
                pnlStatus.PerformLayout();
            }

            // Centrado vertical (las 4 etiquetas usan fuente Tall).
            foreach (Control c in new Control[] { lblUsuario, lblPerfil, lblJornada, lblNotificaciones })
            {
                c.Top = Math.Max(0, (altoPanel - c.Height) / 2);
            }

            pnlStatus.PerformLayout();
        }

        /// <summary>Acorta un texto con "..." hasta que quepa en el ancho dado.</summary>
        private static string TruncarTexto(Control etiqueta, string texto, int anchoMaximo)
        {
            if (string.IsNullOrEmpty(texto) || anchoMaximo <= 0) return texto;
            if (TextRenderer.MeasureText(texto, etiqueta.Font).Width <= anchoMaximo)
                return texto;

            while (texto.Length > 0 &&
                   TextRenderer.MeasureText(texto + "...", etiqueta.Font).Width > anchoMaximo)
            {
                texto = texto.Substring(0, texto.Length - 1);
            }

            return texto.TrimEnd() + "...";
        }

        // =========================================================
        // IMPLEMENTACIÓN DE IPrincipalHost
        // =========================================================

        public PerfilCodigo PerfilCodigo
        {
            get { return Sesion.HaySesion ? Sesion.Actual.Perfil : PerfilCodigo.DESCONOCIDO; }
        }

        public int IdUsuario
        {
            get { return Sesion.HaySesion ? Sesion.Actual.IdUsuario : 0; }
        }

        public JornadaAbiertaInfo JornadaAbiertaInfo
        {
            get { return null; } // Se implementará en M05
        }

        public void NotificarEstado(string mensaje)
        {
            System.Diagnostics.Debug.WriteLine("[Estado] " + mensaje);
        }


        // =========================================================
        // NOTIFICACIONES (lblNotificaciones según el perfil)
        // =========================================================

        private void ConfigurarNotificaciones()
        {
            // Su posición la calcula AjustarBarraEstado (sin ancla a la derecha,
            // porque eso la empalmaba con lblJornada al crecer el texto).
            lblNotificaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblNotificaciones.Cursor = Cursors.Hand;
            lblJornada.Cursor = Cursors.Hand;
            RefrescarNotificaciones();
        }

        private void FormPrincipal_Activated(object sender, EventArgs e)
        {
            if (Sesion.HaySesion && (DateTime.Now - _ultimaActualizacionNotif).TotalSeconds > 5)
            {
                RefrescarJornada();
                RefrescarNotificaciones();
            }
        }

        /// <summary>Cuenta los pendientes del perfil en segundo plano y actualiza la etiqueta.</summary>
        public async void RefrescarNotificaciones()
        {
            if (!Sesion.HaySesion) return;
            _ultimaActualizacionNotif = DateTime.Now;
            PerfilCodigo perfil = Sesion.Actual.Perfil;

            ResumenNotificacion resumen = null;
            try
            {
                resumen = await System.Threading.Tasks.Task.Run(() => _notificaciones.Obtener(perfil));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error al contar notificaciones: " + ex.Message);
            }

            if (IsDisposed || !IsHandleCreated) return;

            if (resumen == null)
            {
                lblNotificaciones.Text = "Notificaciones: --";
                AjustarBarraEstado();
                return;
            }

            lblNotificaciones.Visible = resumen.Visible;
            lblNotificaciones.Text = resumen.Texto;

            if (resumen.Cantidad > 0)
            {
                // Naranja de la marca cuando hay pendientes
                lblNotificaciones.UseCustomBackColor = true;
                lblNotificaciones.BackColor = Color.FromArgb(250, 125, 0);
                lblNotificaciones.UseCustomForeColor = true;
                lblNotificaciones.ForeColor = Color.White;
            }
            else
            {
                lblNotificaciones.UseCustomBackColor = false;
                lblNotificaciones.UseCustomForeColor = false;
            }

            // Reacomoda toda la barra (Notificaciones a la derecha, sin empalmar).
            AjustarBarraEstado();
        }

        /// <summary>Al hacer clic en el aviso se abre el formulario donde se atiende.</summary>
        private void lblNotificaciones_Click(object sender, EventArgs e)
        {
            switch (Sesion.Actual.Perfil)
            {
                case PerfilCodigo.SUPERVISOR:
                    btn_MenuCorrecciones_Click(sender, e);
                    break;
                case PerfilCodigo.ALMACEN:
                    btn_MenuAlmacen_Click(sender, e);
                    break;
                case PerfilCodigo.CALIDAD:
                    btn_tratamiento_Click(sender, e);
                    break;
            }
        }

        public void ActualizarInsigniaNotificaciones(int pendientes)
        {
            lblNotificaciones.Text = "Notificaciones: " + pendientes;
            AjustarBarraEstado();
        }

        public void RefrescarJornada()
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();
                // 🔥 Cerrar jornadas vencidas al abrir/refrescar el sistema
                try { db.ExecuteScalarInt("SELECT public.fn_cerrar_jornadas_vencidas()"); } catch { }
                // Consultamos si hay una jornada abierta y qué turno es
                string query = @"SELECT tc.nombre AS turno 
                                 FROM public.jornada j 
                                 INNER JOIN public.turno_catalogo tc ON tc.id_turno = j.id_turno 
                                 WHERE j.estado = 'ABIERTA' LIMIT 1";

                var dt = db.ExecuteSelectQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    string turno = dt.Rows[0]["turno"].ToString();
                    lblJornada.Text = "Jornada: " + turno;
                    lblJornada.UseCustomForeColor = true;
                    lblJornada.ForeColor = Color.Green;

                    _hayJornadaAbierta = true;
                    _ultimoTurnoAbierto = turno;
                }
                else
                {
                    lblJornada.Text = "Jornada: Sin abrir - abrir nueva";
                    lblJornada.UseCustomForeColor = true;
                    lblJornada.ForeColor = Color.Firebrick;

                    // Si estaba abierta y ahora no, la jornada terminó: se avisa una sola vez
                    bool seCerro = _hayJornadaAbierta == true;
                    _hayJornadaAbierta = false;
                    if (seCerro) AvisarJornadaTerminada();
                }

                AjustarBarraEstado();
            }
            catch (Exception ex)
            {
                lblJornada.Text = "Jornada: Error";
                lblJornada.UseCustomForeColor = false;
                System.Diagnostics.Debug.WriteLine("Error al refrescar jornada: " + ex.Message);
                AjustarBarraEstado();
            }
        }

        /// <summary>Avisa (una vez) que la jornada terminó y hay que abrir una nueva.</summary>
        private void AvisarJornadaTerminada()
        {
            // Si hay un formulario hijo abierto (FormPrincipal deshabilitado), ahí ya se ve el estado
            if (!this.CanFocus) return;

            // Solo a quien puede abrir jornadas
            if (!Sesion.HaySesion || !Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.JORNADA_ABRIR))
                return;

            string turno = string.IsNullOrEmpty(_ultimoTurnoAbierto) ? "anterior" : _ultimoTurnoAbierto;
            MessageBox.Show(this,
                "La jornada del turno " + turno + " terminó.\n\nAbre una nueva jornada para seguir capturando etiquetas.",
                "Jornada terminada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Cierra la sesión (con confirmación) y regresa al login; ver Program.cs.</summary>
        private void btn_cerrar_sesion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this,
                    "¿Deseas cerrar la sesión?",
                    "Cerrar sesión",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            CerrarSesion = true;

            // Detener el timer de jornadas antes de cerrar (al volver al login
            // no debe seguir disparando sobre esta ventana).
            if (_timerJornadas != null) _timerJornadas.Stop();

            Sesion.Cerrar();
            this.Close();
        }

        private void lblJornada_Click(object sender, EventArgs e)
        {
            if (Sesion.HaySesion && Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.JORNADA_ABRIR))
                btn_MenuJornada_Click(sender, e);
        }

        private void btn_MenuJornada_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Jornada.FormJornada())
            {
                frm.ShowDialog(this);
            }
            // Al volver, la etiqueta refleja si se abrió o editó la jornada
            RefrescarJornada();
        }

        private void btn_MenuCaptura_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Captura.FormCaptura())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_MenuCorrecciones_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Supervisor.FormPanelSupervisor())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_MenuConsulta_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Consulta.FormConsultaEtiquetas())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_MenuAlmacen_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Almacen.FormTurnosAlmacen())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_MenuEntregas_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Almacen.FormHistorialEntregas())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_MenuReportes_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Reportes.FormReportes())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_MenuAdmin_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Administracion.FormAdministracion())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_tratamiento_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Calidad.FormTratamientos())
            {
                frm.ShowDialog(this);
            }
        }
    }
}