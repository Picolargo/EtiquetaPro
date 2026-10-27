using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;
using System;
using System.Windows.Forms;

namespace EtiquetaPro
{
    public partial class FormPrincipal : MetroForm, IPrincipalHost
    {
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
    }
}