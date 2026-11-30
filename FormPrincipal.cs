using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;
using System;
using System.Windows.Forms;

namespace EtiquetaPro
{
    public partial class FormPrincipal : MetroForm, IPrincipalHost
    {
        // TIMER PARA CIERRE AUTOMÁTICO DE JORNADAS
        private System.Windows.Forms.Timer _timerJornadas;
        private readonly DatabaseHelper _db = new DatabaseHelper();
        public FormPrincipal()
        {
            InitializeComponent();
            this.Load += FormPrincipal_Load;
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
            btnMenuAdmin.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.CATALOGO_ADMIN);
            btnMenuJornada.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.JORNADA_ABRIR);
            btnMenuCaptura.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ETIQUETA_CREAR);
            btnMenuAlmacen.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.REVISION_CONSULTAR);
            btnMenuEntregas.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ENTREGA_CONSULTAR);
            btnMenuReportes.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.REPORTE_VER);
            btnMenuConsulta.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ETIQUETA_CONSULTAR);
            btnMenuCorrecciones.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.ETIQUETA_EDITAR);
            btnMenuTratamientos.Visible = Permisos.TienePermiso(perfil, PermisoCodigos.TRATAMIENTO_GESTIONAR);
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
                    lblJornada.Text = "Jornada: " + dt.Rows[0]["turno"].ToString();
                }
                else
                {
                    lblJornada.Text = "Jornada: Sin abrir";
                }
            }
            catch (Exception ex)
            {
                lblJornada.Text = "Jornada: Error";
                System.Diagnostics.Debug.WriteLine("Error al refrescar jornada: " + ex.Message);
            }
        }

        private void btnMenuAdmin_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Administracion.FormAdministracion())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuJornada_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Jornada.FormJornada())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuCaptura_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Captura.FormCaptura())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuConsulta_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Consulta.FormConsultaEtiquetas())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuAlmacen_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Almacen.FormTurnosAlmacen())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuCorrecciones_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Supervisor.FormPanelSupervisor())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuEntregas_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Almacen.FormHistorialEntregas())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuTratamientos_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Calidad.FormTratamientos())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnMenuReportes_Click(object sender, EventArgs e)
        {
            using (var frm = new EtiquetaPro.Formularios.Reportes.FormReportes())
            {
                frm.ShowDialog(this);
            }
        }
    }
}