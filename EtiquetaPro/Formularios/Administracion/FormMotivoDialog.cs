using System;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Administracion
{
    public partial class FormMotivoDialog : MetroForm
    {
        private DatabaseHelper _db;
        private int? _idMotivo;
        private bool _esReimpresion; // true = Reimpresión, false = Devolución

        // Constructor para AGREGAR
        public FormMotivoDialog(bool esReimpresion)
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _idMotivo = null;
            _esReimpresion = esReimpresion;
            this.Text = esReimpresion ? "Agregar Motivo de Reimpresión" : "Agregar Motivo de Devolución";
            chkEsDefault.Visible = esReimpresion; // Solo aplica para reimpresión
        }

        // Constructor para EDITAR
        public FormMotivoDialog(bool esReimpresion, int id, string codigo, string nombre, bool requiereDetalle, bool activo, bool esDefault = false)
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _idMotivo = id;
            _esReimpresion = esReimpresion;
            this.Text = esReimpresion ? "Editar Motivo de Reimpresión" : "Editar Motivo de Devolución";

            txtCodigo.Text = codigo;
            txtNombre.Text = nombre;
            chkRequiereDetalle.Checked = requiereDetalle;
            chkActivo.Checked = activo;

            chkEsDefault.Visible = esReimpresion;
            chkEsDefault.Checked = esDefault;
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El código y el nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tabla = _esReimpresion ? "motivo_reimpresion" : "motivo_devolucion";

                // --- NUEVA VALIDACIÓN PARA ES_DEFAULT ---
                if (_esReimpresion && chkEsDefault.Checked)
                {
                    // Buscar si hay otro motivo que ya sea default (excluyendo el actual si lo estamos editando)
                    string qCheckDefault = "SELECT id_motivo, nombre FROM public.motivo_reimpresion WHERE es_default = true";
                    if (_idMotivo.HasValue)
                        qCheckDefault += " AND id_motivo != @id";

                    var pCheck = new NpgsqlParameter[] { new NpgsqlParameter("@id", _idMotivo ?? 0) };
                    var dtDefault = _db.ExecuteSelectQuery(qCheckDefault, pCheck);

                    if (dtDefault != null && dtDefault.Rows.Count > 0)
                    {
                        string nombreAnterior = dtDefault.Rows[0]["nombre"].ToString();
                        var result = MessageBox.Show($"El motivo \"{nombreAnterior}\" ya está asignado como predeterminado.\n\n¿Deseas quitárselo y asignárselo a este motivo?",
                                                     "Cambiar Predeterminado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            // Le quitamos el default al anterior
                            string qReset = "UPDATE public.motivo_reimpresion SET es_default = false WHERE es_default = true";
                            _db.ExecuteNonQuery(qReset);
                        }
                        else
                        {
                            // El usuario dijo que no, desmarcamos la casilla y abortamos el guardado
                            chkEsDefault.Checked = false;
                            return;
                        }
                    }
                }
                // ----------------------------------------

                if (_idMotivo == null) // INSERT
                {
                    string qNext = $"SELECT COALESCE(MAX(id_motivo), 0) + 1 FROM public.{tabla}";
                    int nextId = _db.ExecuteScalarInt(qNext);

                    string query;
                    NpgsqlParameter[] p;

                    if (_esReimpresion)
                    {
                        query = @"INSERT INTO public.motivo_reimpresion 
                                 (id_motivo, codigo, nombre, requiere_detalle, es_default, activo) 
                                 VALUES (@id, @codigo, @nombre, @req, @def, @activo)";
                        p = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@id", nextId),
                            new NpgsqlParameter("@codigo", txtCodigo.Text.Trim().ToUpper()),
                            new NpgsqlParameter("@nombre", txtNombre.Text.Trim()),
                            new NpgsqlParameter("@req", chkRequiereDetalle.Checked),
                            new NpgsqlParameter("@def", chkEsDefault.Checked),
                            new NpgsqlParameter("@activo", chkActivo.Checked)
                        };
                    }
                    else
                    {
                        query = @"INSERT INTO public.motivo_devolucion 
                                 (id_motivo, codigo, nombre, requiere_detalle, activo) 
                                 VALUES (@id, @codigo, @nombre, @req, @activo)";
                        p = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@id", nextId),
                            new NpgsqlParameter("@codigo", txtCodigo.Text.Trim().ToUpper()),
                            new NpgsqlParameter("@nombre", txtNombre.Text.Trim()),
                            new NpgsqlParameter("@req", chkRequiereDetalle.Checked),
                            new NpgsqlParameter("@activo", chkActivo.Checked)
                        };
                    }
                    _db.ExecuteNonQuery(query, p);
                }
                else // UPDATE
                {
                    string query;
                    NpgsqlParameter[] p;

                    if (_esReimpresion)
                    {
                        query = @"UPDATE public.motivo_reimpresion 
                                 SET codigo = @codigo, nombre = @nombre, requiere_detalle = @req, 
                                     es_default = @def, activo = @activo 
                                 WHERE id_motivo = @id";
                        p = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@codigo", txtCodigo.Text.Trim().ToUpper()),
                            new NpgsqlParameter("@nombre", txtNombre.Text.Trim()),
                            new NpgsqlParameter("@req", chkRequiereDetalle.Checked),
                            new NpgsqlParameter("@def", chkEsDefault.Checked),
                            new NpgsqlParameter("@activo", chkActivo.Checked),
                            new NpgsqlParameter("@id", _idMotivo.Value)
                        };
                    }
                    else
                    {
                        query = @"UPDATE public.motivo_devolucion 
                                 SET codigo = @codigo, nombre = @nombre, requiere_detalle = @req, 
                                     activo = @activo 
                                 WHERE id_motivo = @id";
                        p = new NpgsqlParameter[]
                        {
                            new NpgsqlParameter("@codigo", txtCodigo.Text.Trim().ToUpper()),
                            new NpgsqlParameter("@nombre", txtNombre.Text.Trim()),
                            new NpgsqlParameter("@req", chkRequiereDetalle.Checked),
                            new NpgsqlParameter("@activo", chkActivo.Checked),
                            new NpgsqlParameter("@id", _idMotivo.Value)
                        };
                    }
                    _db.ExecuteNonQuery(query, p);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Cancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}