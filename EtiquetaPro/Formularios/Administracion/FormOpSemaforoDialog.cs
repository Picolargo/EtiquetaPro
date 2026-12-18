using System;
using System.Drawing;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using MetroFramework;
using MetroFramework.Controls;
using MetroFramework.Forms;
using Npgsql;

namespace EtiquetaPro.Formularios.Administracion
{
    /// <summary>
    /// Alta/edición de una OP en el catálogo cat_op_semaforo.
    /// La lista de OPs se llena automáticamente desde Reporteo
    /// (public."Detalles_OP"); el usuario solo decide si esa OP
    /// requiere el campo Semáforo o no (por defecto, no).
    /// </summary>
    public class FormOpSemaforoDialog : MetroForm
    {
        private readonly string _opOriginal;

        private MetroComboBox cmbOP;
        private MetroCheckBox chkRequiereSemaforo;
        private MetroButton btnGuardar;
        private MetroButton btnCancelar;

        // Agregar.
        public FormOpSemaforoDialog()
            : this(null, false)
        {
        }

        // Editar.
        public FormOpSemaforoDialog(string opOriginal, bool requiereSemaforo)
        {
            _opOriginal = opOriginal;

            ConstruirFormulario();

            Text = _opOriginal == null
                ? "Agregar OP con semáforo"
                : "Editar OP con semáforo";

            CargarOPsDesdeReporteo();

            if (_opOriginal != null)
                cmbOP.Text = _opOriginal;

            // Por defecto false: la OP no requiere el campo Semáforo.
            chkRequiereSemaforo.Checked = requiereSemaforo;
        }

        private void ConstruirFormulario()
        {
            ClientSize = new Size(460, 340);
            Style = MetroColorStyle.Orange;
            Resizable = false;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            var lblOP = new MetroLabel
            {
                Text = "OP (orden de producción)",
                Location = new Point(25, 75),
                AutoSize = true
            };

            cmbOP = new MetroComboBox
            {
                Location = new Point(25, 100),
                Size = new Size(410, 29),
                TabIndex = 0
            };

            chkRequiereSemaforo = new MetroCheckBox
            {
                Text = "Requiere campo Semáforo (Verde / Rojo)",
                Location = new Point(25, 150),
                AutoSize = true,
                TabIndex = 1
            };

            var lblNota = new MetroLabel
            {
                Text = "Si está activado, al capturar y corregir etiquetas de esta OP\n" +
                       "se pedirá el semáforo y se imprimirá en la etiqueta.\n" +
                       "Si está desactivado, no se pide ni se imprime.",
                Location = new Point(25, 180),
                Size = new Size(410, 60),
                TabIndex = 2
            };

            btnGuardar = new MetroButton
            {
                Text = "Guardar",
                Location = new Point(215, 280),
                Size = new Size(105, 30),
                TabIndex = 3
            };

            btnCancelar = new MetroButton
            {
                Text = "Cancelar",
                Location = new Point(330, 280),
                Size = new Size(105, 30),
                DialogResult = DialogResult.Cancel,
                TabIndex = 4
            };

            btnGuardar.Click += btnGuardar_Click;

            Controls.AddRange(new Control[]
            {
                lblOP,
                cmbOP,
                chkRequiereSemaforo,
                lblNota,
                btnGuardar,
                btnCancelar
            });

            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        private void CargarOPsDesdeReporteo()
        {
            try
            {
                // Lista automática de OPs desde la otra base de datos (Reporteo).
                string qOPs = "SELECT DISTINCT \"Orden_Produccion\" FROM public.\"Detalles_OP\" WHERE \"Orden_Produccion\" IS NOT NULL ORDER BY \"Orden_Produccion\"";
                var dbReporteo = new DatabaseHelper(ConnectionProvider.CadenaReporteo());
                var dtOPs = dbReporteo.ExecuteSelectQuery(qOPs);

                cmbOP.DataSource = dtOPs;
                cmbOP.DisplayMember = "Orden_Produccion";
                cmbOP.ValueMember = "Orden_Produccion";
            }
            catch (Exception ex)
            {
                // Sin lista: el combo permite escribir la OP manualmente.
                string detalle = ex.InnerException != null
                    ? ex.InnerException.Message
                    : ex.Message;

                MessageBox.Show(
                    this,
                    "No se pudo cargar la lista de OP desde Reporteo:\n\n" + detalle +
                    "\n\nPuedes escribir la OP manualmente.",
                    "Sin lista de OP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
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

            string op = (cmbOP.Text ?? string.Empty).Trim().ToUpperInvariant();
            bool requiere = chkRequiereSemaforo.Checked;

            if (op.Length == 0 || op.Length > 20)
            {
                MessageBox.Show(
                    this,
                    "Selecciona o escribe la OP (máximo 20 caracteres).",
                    "OP requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbOP.Focus();
                return;
            }

            btnGuardar.Enabled = false;

            try
            {
                // Upsert: funciona igual para una OP nueva, para una que ya
                // tiene configuración y para una que solo viene de Reporteo
                // (todavía sin fila en el catálogo, editada desde el grid).
                const string query = @"
                    INSERT INTO public.cat_op_semaforo
                        (op_codigo, requiere_semaforo)
                    VALUES
                        (@op, @requiere)
                    ON CONFLICT (op_codigo)
                    DO UPDATE SET requiere_semaforo = EXCLUDED.requiere_semaforo;";

                int afectados;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                {
                    conexion.Open();

                    using (var transaccion = conexion.BeginTransaction())
                    using (var comando = new NpgsqlCommand(query, conexion, transaccion))
                    {
                        comando.Parameters.AddWithValue("@op", op);
                        comando.Parameters.AddWithValue("@requiere", requiere);

                        afectados = comando.ExecuteNonQuery();

                        // Si se renombró la OP, se quita la fila anterior.
                        if (afectados == 1 && _opOriginal != null &&
                            !string.Equals(_opOriginal.Trim(), op, StringComparison.OrdinalIgnoreCase))
                        {
                            using (var comandoBorrar = new NpgsqlCommand(@"
                                DELETE FROM public.cat_op_semaforo
                                WHERE UPPER(op_codigo) = UPPER(@original);",
                                conexion, transaccion))
                            {
                                comandoBorrar.Parameters.AddWithValue(
                                    "@original", _opOriginal);
                                comandoBorrar.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();
                    }
                }

                if (afectados != 1)
                {
                    MessageBox.Show(
                        this,
                        "No se pudo guardar la OP en el catálogo. " +
                        "Cierra esta ventana y vuelve a consultar el catálogo.",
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
                    mensaje = "La OP " + op + " ya está registrada en el catálogo.";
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
            // FormOpSemaforoDialog
            //
            this.ClientSize = new System.Drawing.Size(300, 300);
            this.Name = "FormOpSemaforoDialog";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.ResumeLayout(false);

        }
    }
}
