using System;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Captura
{
    public partial class FormRechazo : Form
    {
        public string RazonRechazo
        {
            get { return txtRazonRechazo.Text.Trim(); }
        }

        public string Ubicacion
        {
            get { return txtUbicacion.Text.Trim(); }
        }

        public FormRechazo()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazonRechazo.Text))
            {
                MessageBox.Show(
                    this,
                    "Escribe la razón de rechazo.",
                    "Dato obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtRazonRechazo.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUbicacion.Text))
            {
                MessageBox.Show(
                    this,
                    "Escribe la ubicación donde se encuentra el producto rechazado.",
                    "Dato obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUbicacion.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}