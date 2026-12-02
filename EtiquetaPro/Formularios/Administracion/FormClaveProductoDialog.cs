using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;

namespace EtiquetaPro.Formularios.Administracion
{
    public class FormClaveProductoDialog : MetroForm
    {
        private readonly string _claveOriginal;

        private MetroTextBox txtClave;
        private MetroTextBox txtProducto;
        private MetroCheckBox chkActivo;
        private MetroButton btnGuardar;
        private MetroButton btnCancelar;

        // Agregar.
        public FormClaveProductoDialog()
            : this(null, "", true)
        {
        }

        // Editar.
        public FormClaveProductoDialog(
            string claveOriginal,
            string producto,
            bool activo)
        {
            _claveOriginal = claveOriginal;

            ConstruirFormulario();

            Text = _claveOriginal == null
                ? "Agregar clave"
                : "Editar clave";

            txtClave.Text = claveOriginal ?? "";
            txtProducto.Text = producto ?? "";
            chkActivo.Checked = activo;
        }

        private void ConstruirFormulario()
        {
            ClientSize = new Size(460, 310);
            Style = MetroColorStyle.Orange;
            Resizable = false;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            var lblClave = new MetroLabel
            {
                Text = "Clave (3 o 4 letras)",
                Location = new Point(25, 75),
                AutoSize = true
            };

            txtClave = new MetroTextBox
            {
                Location = new Point(25, 100),
                Size = new Size(170, 28),
                MaxLength = 4,
                TabIndex = 0
            };

            var lblProducto = new MetroLabel
            {
                Text = "Producto",
                Location = new Point(25, 140),
                AutoSize = true
            };

            txtProducto = new MetroTextBox
            {
                Location = new Point(25, 165),
                Size = new Size(410, 28),
                MaxLength = 100,
                TabIndex = 1
            };

            chkActivo = new MetroCheckBox
            {
                Text = "Activo",
                Location = new Point(25, 210),
                AutoSize = true,
                TabIndex = 2
            };

            btnGuardar = new MetroButton
            {
                Text = "Guardar",
                Location = new Point(215, 255),
                Size = new Size(105, 30),
                TabIndex = 3
            };

            btnCancelar = new MetroButton
            {
                Text = "Cancelar",
                Location = new Point(330, 255),
                Size = new Size(105, 30),
                DialogResult = DialogResult.Cancel,
                TabIndex = 4
            };

            btnGuardar.Click += btnGuardar_Click;

            Controls.AddRange(new Control[]
            {
                lblClave,
                txtClave,
                lblProducto,
                txtProducto,
                chkActivo,
                btnGuardar,
                btnCancelar
            });

            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
            {
                MessageBox.Show(
                    this,
                    "No tienes permiso para administrar catálogos.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string clave = txtClave.Text.Trim().ToUpperInvariant();
            string producto = txtProducto.Text.Trim();

            if (!Regex.IsMatch(clave, @"\A[A-Z]{3,4}\z"))
            {
                MessageBox.Show(
                    this,
                    "La clave debe contener 3 o 4 letras de A a Z, " +
                    "sin espacios, números ni acentos.\n\n" +
                    "Ejemplos: MDH o CUES.",
                    "Clave incorrecta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtClave.Focus();
                txtClave.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(producto) ||
                producto.Length > 100)
            {
                MessageBox.Show(
                    this,
                    "Escribe el nombre del producto, con un máximo " +
                    "de 100 caracteres.",
                    "Producto requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtProducto.Focus();
                return;
            }

            txtClave.Text = clave;

            // Renombrar una clave no cambia los lotes ya guardados.
            if (_claveOriginal != null &&
                !string.Equals(
                    _claveOriginal, clave, StringComparison.Ordinal))
            {
                if (MessageBox.Show(
                    this,
                    "Cambiar la clave de " + _claveOriginal + " a " +
                    clave + " no modificará los lotes existentes.\n\n" +
                    "La clave anterior dejará de aceptarse al guardar " +
                    "capturas o correcciones.\n\n¿Deseas continuar?",
                    "Cambiar clave",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }
            }

            btnGuardar.Enabled = false;

            try
            {
                string query = _claveOriginal == null
                    ? @"INSERT INTO public.cat_claves_producto_lote
                            (clave, producto, activo)
                        VALUES
                            (@clave, @producto, @activo);"
                    : @"UPDATE public.cat_claves_producto_lote
                        SET clave = @clave,
                            producto = @producto,
                            activo = @activo
                        WHERE clave = @original;";

                int afectados;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@clave", clave);
                    comando.Parameters.AddWithValue("@producto", producto);
                    comando.Parameters.AddWithValue(
                        "@activo", chkActivo.Checked);

                    if (_claveOriginal != null)
                    {
                        comando.Parameters.AddWithValue(
                            "@original", _claveOriginal);
                    }

                    conexion.Open();
                    afectados = comando.ExecuteNonQuery();
                }

                if (afectados != 1)
                {
                    MessageBox.Show(
                        this,
                        "La clave ya no existe. Cierra esta ventana " +
                        "y vuelve a consultar el catálogo.",
                        "Registro no disponible",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (PostgresException ex)
            {
                string mensaje;

                if (ex.SqlState == "23505")
                {
                    mensaje = "La clave " + clave + " ya está registrada.";
                }
                else if (ex.SqlState == "23503")
                {
                    mensaje =
                        "No se puede cambiar la clave porque tiene " +
                        "registros relacionados.";
                }
                else
                {
                    mensaje = "Error al guardar:\n\n" + ex.Message;
                }

                MessageBox.Show(
                    this,
                    mensaje,
                    "No se pudo guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Error al guardar:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormClaveProductoDialog
            // 
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "FormClaveProductoDialog";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.ResumeLayout(false);

        }
    }
}