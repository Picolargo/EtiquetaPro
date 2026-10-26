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
    }
}