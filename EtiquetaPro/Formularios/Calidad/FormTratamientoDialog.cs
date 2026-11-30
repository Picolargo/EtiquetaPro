using System;
using System.Drawing;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Calidad
{
    /// <summary>
    /// Diálogo para capturar o corregir el tratamiento de una etiqueta rechazada.
    /// Se construye por código (sin Designer).
    /// </summary>
    public class FormTratamientoDialog : Form
    {
        private readonly TextBox _txtTratamiento;

        public string Tratamiento
        {
            get { return _txtTratamiento.Text.Trim(); }
        }

        public FormTratamientoDialog(string folio, string razon, string ubicacion, string tratamientoActual)
        {
            Text = "Tratamiento del rechazo";
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(564, 440);

            var lblFolio = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(22, 16),
                Text = "Etiqueta " + folio
            };

            var lblRazonT = new Label { AutoSize = true, Location = new Point(22, 50), Text = "Razón de rechazo" };
            var txtRazon = new TextBox
            {
                Location = new Point(26, 74),
                Size = new Size(512, 80),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = SystemColors.Control,
                Text = razon ?? string.Empty
            };

            var lblUbicT = new Label { AutoSize = true, Location = new Point(22, 168), Text = "Ubicación" };
            var txtUbic = new TextBox
            {
                Location = new Point(26, 192),
                Size = new Size(512, 25),
                ReadOnly = true,
                BackColor = SystemColors.Control,
                Text = string.IsNullOrWhiteSpace(ubicacion) ? "(sin ubicación registrada)" : ubicacion
            };

            var lblTrat = new Label { AutoSize = true, Location = new Point(22, 232), Text = "Tratamiento" };
            _txtTratamiento = new TextBox
            {
                Location = new Point(26, 256),
                Size = new Size(512, 110),
                Multiline = true,
                AcceptsReturn = true,
                MaxLength = 10000,
                ScrollBars = ScrollBars.Vertical,
                Text = tratamientoActual ?? string.Empty
            };

            var btnGuardar = new Button { Location = new Point(270, 385), Size = new Size(130, 36), Text = "Guardar" };
            var btnCancelar = new Button
            {
                Location = new Point(408, 385),
                Size = new Size(130, 36),
                Text = "Cancelar",
                DialogResult = DialogResult.Cancel
            };

            btnGuardar.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(_txtTratamiento.Text))
                {
                    MessageBox.Show(this, "Escribe el tratamiento que se le dará al producto.",
                        "Dato obligatorio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtTratamiento.Focus();
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            CancelButton = btnCancelar;
            Controls.AddRange(new Control[]
            {
                lblFolio, lblRazonT, txtRazon, lblUbicT, txtUbic, lblTrat, _txtTratamiento, btnGuardar, btnCancelar
            });
        }
    }
}
