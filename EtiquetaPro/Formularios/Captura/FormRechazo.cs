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

        public string Tratamiento
        {
            get { return txtTratamiento.Text.Trim(); }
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

            if (string.IsNullOrWhiteSpace(txtTratamiento.Text))
            {
                MessageBox.Show(
                    this,
                    "Escribe el tratamiento que se le dará al producto.",
                    "Dato obligatorio",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTratamiento.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}