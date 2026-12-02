using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;
using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Administracion
{
    public partial class FormCalidadDialog : MetroForm
    {
        private DatabaseHelper _db;
        private int? _idCalidad; // Si es null, es nuevo. Si tiene valor, es edición.

        // Constructor para AGREGAR
        public FormCalidadDialog()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _idCalidad = null;
            this.Text = "Agregar Calidad";
        }

        // Constructor para EDITAR
        public FormCalidadDialog(int id, string codigo, string nombre, string grupo, string color, short orden, bool activo)
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _idCalidad = id;
            this.Text = "Editar Calidad";

            txtCodigo.Text = codigo;
            txtNombre.Text = nombre;
            cmbGrupo.Text = grupo;
            if (!string.IsNullOrEmpty(color))
            {
                try
                {
                    radColorBox1.Value = ColorTranslator.FromHtml(color);
                }
                catch
                {
                    radColorBox1.Value = Color.White; // Valor por defecto si no se puede convertir
                }
            }
            numOrden.Value = orden;
            chkActivo.Checked = activo;
        }
        /// <summary>
        /// Obtiene el color hexadecimal del RadColorBox
        /// </summary>
        private string ObtenerColorHex()
        {
            if (radColorBox1.Value != null)
            {
                Color color = radColorBox1.Value;
                return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            }
            return "#FFFFFF"; // Color por defecto
        }
        /// <summary>
        /// Valida si el número de orden ya está ocupado por otra calidad.
        /// Retorna true si el orden está disponible, false si ya existe.
        /// </summary>
        private bool ValidarOrdenDisponible(int orden)
        {
            try
            {
                // Si estamos editando, excluimos nuestra propia calidad de la búsqueda
                string query = "SELECT COUNT(1) FROM public.calidad_estatus WHERE orden = @orden";
                if (_idCalidad.HasValue)
                {
                    query += " AND id_calidad != @id";
                }

                var p = new NpgsqlParameter[]
                {
                    new NpgsqlParameter("@orden", (short)orden),
                    new NpgsqlParameter("@id", _idCalidad ?? 0)
                };

                int count = _db.ExecuteScalarInt(query, p);
                return count == 0; // Si es 0, el orden está libre
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar el orden: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El código y el nombre son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarOrdenDisponible((int)numOrden.Value))
            {
                MessageBox.Show("El número de Orden " + numOrden.Value + " ya está asignado a otra calidad. Por favor, elige uno distinto.",
                                "Orden Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numOrden.Focus();
                return;
            }
            try
            {
                if (_idCalidad == null) // INSERT
                {
                    string colorHex = ObtenerColorHex();
                    // Obtenemos el siguiente ID (o usamos SERIAL si tu tabla lo tiene)
                    string qNext = "SELECT COALESCE(MAX(id_calidad), 0) + 1 FROM public.calidad_estatus";
                    int nextId = _db.ExecuteScalarInt(qNext);

                    string query = @"INSERT INTO public.calidad_estatus 
                                    (id_calidad, codigo, nombre, grupo, color_hex, orden, activo) 
                                    VALUES (@id, @codigo, @nombre, @grupo, @color, @orden, @activo)";
                    var p = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@id", nextId),
                        new NpgsqlParameter("@codigo", txtCodigo.Text.Trim().ToUpper()),
                        new NpgsqlParameter("@nombre", txtNombre.Text.Trim()),
                        new NpgsqlParameter("@grupo", cmbGrupo.Text),
                        new NpgsqlParameter("@color", colorHex),
                        new NpgsqlParameter("@orden", (short)numOrden.Value),
                        new NpgsqlParameter("@activo", chkActivo.Checked)
                    };
                    _db.ExecuteNonQuery(query, p);
                }
                else // UPDATE
                {
                    string colorHex = ObtenerColorHex();
                    string query = @"UPDATE public.calidad_estatus 
                                    SET codigo = @codigo, nombre = @nombre, grupo = @grupo, 
                                        color_hex = @color, orden = @orden, activo = @activo 
                                    WHERE id_calidad = @id";
                    var p = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@codigo", txtCodigo.Text.Trim().ToUpper()),
                        new NpgsqlParameter("@nombre", txtNombre.Text.Trim()),
                        new NpgsqlParameter("@grupo", cmbGrupo.Text),
                        new NpgsqlParameter("@color", colorHex),
                        new NpgsqlParameter("@orden", (short)numOrden.Value),
                        new NpgsqlParameter("@activo", chkActivo.Checked),
                        new NpgsqlParameter("@id", _idCalidad.Value)
                    };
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