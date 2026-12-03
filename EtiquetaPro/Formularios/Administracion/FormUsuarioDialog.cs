using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MetroFramework.Forms;

namespace EtiquetaPro.Formularios.Administracion
{
    public enum ModoUsuarioDialog
    {
        Nuevo,
        Editar,
        SoloPassword
    }

    /// <summary>Alta, edición o cambio de contraseña de un usuario.</summary>
    public partial class FormUsuarioDialog : MetroForm
    {
        private readonly ModoUsuarioDialog _modo;

        public string Usuario { get { return txtUsuario.Text.Trim(); } }
        public string NoEmpleado { get { return txtNoEmpleado.Text.Trim(); } }
        public string Nivel { get { return Convert.ToString(cmbNivel.SelectedItem ?? cmbNivel.Text).Trim(); } }
        public string Password { get { return txtPassword.Text; } }
        public bool Activo { get { return chkActivo.Checked; } }

        /// <summary>Constructor sin parámetros: lo usa el diseñador de Visual Studio.</summary>
        public FormUsuarioDialog()
        {
            InitializeComponent();
        }

        /// <param name="niveles">Opciones del combo de nivel.</param>
        /// <param name="mensajeProtegido">Si no es null, se muestra como aviso (usuario administrador).</param>
        public FormUsuarioDialog(ModoUsuarioDialog modo, List<string> niveles,
            string usuario = "", string noEmpleado = "", string nivel = "", bool activo = true,
            string mensajeProtegido = null)
            : this()
        {
            _modo = modo;

            foreach (string n in niveles) cmbNivel.Items.Add(n);

            switch (modo)
            {
                case ModoUsuarioDialog.Nuevo: Text = "Nuevo usuario"; break;
                case ModoUsuarioDialog.Editar: Text = "Editar usuario"; break;
                default: Text = "Cambiar contraseña"; break;
            }

            txtUsuario.Text = usuario ?? string.Empty;
            txtNoEmpleado.Text = noEmpleado ?? string.Empty;
            chkActivo.Checked = activo;

            if (!string.IsNullOrWhiteSpace(nivel))
            {
                int i = cmbNivel.FindStringExact(nivel);
                if (i < 0) { cmbNivel.Items.Add(nivel); i = cmbNivel.Items.Count - 1; }
                cmbNivel.SelectedIndex = i;
            }

            if (modo == ModoUsuarioDialog.SoloPassword)
            {
                txtUsuario.Enabled = false;
                txtNoEmpleado.Enabled = false;
                cmbNivel.Enabled = false;
                chkActivo.Enabled = false;
            }

            lblAyuda.Text = modo == ModoUsuarioDialog.Editar
                ? "Deja la contraseña vacía para no cambiarla."
                : (modo == ModoUsuarioDialog.Nuevo ? "La contraseña es obligatoria." : "Escribe la nueva contraseña.");
            if (!string.IsNullOrEmpty(mensajeProtegido)) lblAyuda.Text = mensajeProtegido;
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkMostrar.Checked ? '\0' : '*';
        }

        private void Aviso(string texto, Control enfocar)
        {
            MessageBox.Show(this, texto, "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (enfocar != null) enfocar.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_modo != ModoUsuarioDialog.SoloPassword)
            {
                if (Usuario.Length == 0) { Aviso("Escribe el nombre de usuario.", txtUsuario); return; }
                if (NoEmpleado.Length == 0) { Aviso("Escribe el número de empleado.", txtNoEmpleado); return; }
                if (Nivel.Length == 0) { Aviso("Selecciona el nivel del usuario.", cmbNivel); return; }
            }

            bool passwordObligatoria = _modo != ModoUsuarioDialog.Editar;
            if (passwordObligatoria && txtPassword.Text.Length == 0)
            {
                Aviso("Escribe la contraseña.", txtPassword);
                return;
            }
            if (txtPassword.Text.Length > 0 && txtPassword.Text.Length < 4)
            {
                Aviso("La contraseña debe tener al menos 4 caracteres.", txtPassword);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
