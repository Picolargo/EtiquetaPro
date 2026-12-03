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
        public FormPrincipal()
        {
            InitializeComponent();
            this.Load += FormPrincipal_Load;
            // Al volver de cualquier formulario hijo se actualiza el aviso (máx. cada 5 s)
            this.Activated += FormPrincipal_Activated;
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
            lblNotificaciones.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNotificaciones.Cursor = Cursors.Hand;
            lblNotificaciones.Click += lblNotificaciones_Click;
            lblJornada.Cursor = Cursors.Hand;
            lblJornada.Click += lblJornada_Click;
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

            // Mantiene la etiqueta pegada al borde derecho aunque cambie el texto
            lblNotificaciones.Left = pnlStatus.ClientSize.Width - lblNotificaciones.Width - 12;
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
            }
            catch (Exception ex)
            {
                lblJornada.Text = "Jornada: Error";
                lblJornada.UseCustomForeColor = false;
                System.Diagnostics.Debug.WriteLine("Error al refrescar jornada: " + ex.Message);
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