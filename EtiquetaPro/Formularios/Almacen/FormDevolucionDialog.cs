using System;
using System.Data;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Almacen
{
    public partial class FormDevolucionDialog : MetroForm
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();

        public short IdMotivo { get; private set; }
        public string Detalle { get; private set; }

        public FormDevolucionDialog(string folioEtiqueta)
        {
            InitializeComponent();
            lblEtiqueta.Text = "Etiqueta: " + folioEtiqueta;
        }

        private void FormDevolucionDialog_Load(object sender, EventArgs e)
        {
            try
            {
                var dt = _db.ExecuteSelectQuery(
                    @"SELECT id_motivo, codigo, nombre, requiere_detalle
                        FROM public.motivo_devolucion
                       WHERE activo = true
                       ORDER BY orden");

                cboMotivo.DataSource = dt;
                cboMotivo.DisplayMember = "nombre";
                cboMotivo.ValueMember = "id_motivo";
                cboMotivo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar motivos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboMotivo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDetalle.Text = string.Empty;
            if (cboMotivo.SelectedValue == null) return;

            var drv = cboMotivo.SelectedItem as DataRowView;
            if (drv == null) return;

            bool requiere = Convert.ToBoolean(drv["requiere_detalle"]);
            txtDetalle.Enabled = requiere;
            lblDetalleRequerido.Visible = requiere;
        }

        private void btn_Aceptar_Click(object sender, EventArgs e)
        {
            if (cboMotivo.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un motivo de devolución.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var drv = cboMotivo.SelectedItem as DataRowView;
            bool requiere = drv != null && Convert.ToBoolean(drv["requiere_detalle"]);

            if (requiere && string.IsNullOrWhiteSpace(txtDetalle.Text))
            {
                MessageBox.Show("Este motivo requiere detalle. Escríbelo antes de continuar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDetalle.Focus();
                return;
            }

            IdMotivo = Convert.ToInt16(cboMotivo.SelectedValue);
            Detalle = string.IsNullOrWhiteSpace(txtDetalle.Text) ? null : txtDetalle.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}