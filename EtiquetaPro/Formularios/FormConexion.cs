using System;
using System.Drawing;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios
{
    public partial class FormConexion : Form
    {
        public FormConexion()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            VerificarConfiguracion();
        }

        private void VerificarConfiguracion()
        {
            try
            {
                if (!ConnectionProvider.TieneConfiguracion())
                {
                    using (var cs = new Coneccion_Server())
                    {
                        cs.ShowDialog(this);
                    }

                    if (!ConnectionProvider.TieneConfiguracion())
                    {
                        DialogResult = DialogResult.Cancel;
                        Close();
                        return;
                    }
                }

                // Hay configuración guardada, pero puede estar apuntando a otro
                // servidor o traer otra contraseña (p. ej. la de una instancia
                // local ya no usada). Se prueba la conexión real; si falla, se
                // abre la configuración para corregirla en vez de dejar al
                // usuario atrapado en el login con un error genérico.
                if (!ProbarConexionGuardada())
                {
                    MessageBox.Show(this,
                        "No se pudo conectar con la configuración guardada (servidor: " +
                        Properties.Settings.Default.Servidor + ").\n\n" +
                        "Se abrirá la configuración de conexión para corregir " +
                        "el servidor, el usuario y la contraseña de PostgreSQL.",
                        "Conexión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    using (var cs = new Coneccion_Server())
                    {
                        cs.ShowDialog(this);
                    }

                    if (!ConnectionProvider.TieneConfiguracion() || !ProbarConexionGuardada())
                    {
                        DialogResult = DialogResult.Cancel;
                        Close();
                        return;
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Error al preparar la conexión: " + ex.Message,
                    "EtiquetaPro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private bool ProbarConexionGuardada()
        {
            try
            {
                var db = new DatabaseHelper(ConnectionProvider.CadenaEtiquetaPro());
                return db.TestConnection();
            }
            catch
            {
                return false;
            }
        }
    }
}