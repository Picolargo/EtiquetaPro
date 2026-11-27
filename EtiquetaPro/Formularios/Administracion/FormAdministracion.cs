using System;
using System.Data;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Administracion
{
    public partial class FormAdministracion : MetroForm
    {
        private DatabaseHelper _db;

        public FormAdministracion()
        {
            InitializeComponent();
            _db = new DatabaseHelper();

            grid_claves_desh.MultiSelect = false;
            grid_claves_desh.ReadOnly = true;
            grid_claves_desh.AllowUserToAddRows = false;
            grid_claves_desh.AllowUserToDeleteRows = false;
            grid_claves_desh.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
        }

        private void FormAdministracion_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
            {
                MessageBox.Show("No tiene permisos para acceder a este módulo.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            CargarCalidades();
            CargarMotivos();
            CargarClavesProducto();
        }
        // ==========================================
        // PESTAÑA: CLAVES DE PRODUCTO
        // ==========================================
        private void CargarClavesProducto()
        {
            try
            {
                const string query = @"
            SELECT clave, producto, activo
            FROM public.cat_claves_producto_lote
            ORDER BY clave;";

                grid_claves_desh.DataSource = _db.ExecuteSelectQuery(query);

                grid_claves_desh.Columns["clave"].HeaderText = "Clave";
                grid_claves_desh.Columns["producto"].HeaderText = "Producto";
                grid_claves_desh.Columns["activo"].HeaderText = "Activo";

                grid_claves_desh.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                grid_claves_desh.Columns["clave"].FillWeight = 20;
                grid_claves_desh.Columns["producto"].FillWeight = 65;
                grid_claves_desh.Columns["activo"].FillWeight = 15;

                grid_claves_desh.ClearSelection();
                grid_claves_desh.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Error al cargar las claves:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_agregar_clave_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            using (var formulario = new FormClaveProductoDialog())
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                    CargarClavesProducto();
            }
        }

        private void grid_claves_desh_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            var fila = grid_claves_desh.Rows[e.RowIndex];

            if (fila.IsNewRow)
                return;

            string clave = Convert.ToString(fila.Cells["clave"].Value);
            string producto = Convert.ToString(fila.Cells["producto"].Value);
            bool activo = Convert.ToBoolean(fila.Cells["activo"].Value);

            using (var formulario = new FormClaveProductoDialog(
                clave, producto, activo))
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                    CargarClavesProducto();
            }
        }

        private void btn_delete_clave_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            if (grid_claves_desh.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Selecciona la clave que deseas borrar.",
                    "Seleccionar clave",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            var fila = grid_claves_desh.SelectedRows[0];
            string clave = Convert.ToString(fila.Cells["clave"].Value);
            string producto = Convert.ToString(fila.Cells["producto"].Value);

            if (MessageBox.Show(
                this,
                "¿Deseas borrar la clave " + clave + " (" + producto + ")?\n\n" +
                "Los lotes existentes no se modificarán, pero esta clave " +
                "dejará de aceptarse al guardar capturas o correcciones.\n\n" +
                "También puedes desactivarla desde la ventana de edición.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                const string query = @"
            DELETE FROM public.cat_claves_producto_lote
            WHERE clave = @clave;";

                int afectados;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@clave", clave);

                    conexion.Open();
                    afectados = comando.ExecuteNonQuery();
                }

                MessageBox.Show(
                    this,
                    afectados == 1
                        ? "Clave eliminada correctamente."
                        : "La clave ya no existe. Se actualizará el catálogo.",
                    "Catálogo de claves",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarClavesProducto();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(
                    this,
                    ex.SqlState == "23503"
                        ? "No se puede borrar la clave porque tiene registros relacionados."
                        : "Error al borrar la clave:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Error al borrar la clave:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ==========================================
        // PESTAÑA: CALIDADES
        // ==========================================
        private void CargarCalidades()
        {
            try
            {
                string query = "SELECT id_calidad, codigo, nombre, grupo, color_hex, orden, activo FROM public.calidad_estatus ORDER BY orden";
                var dt = _db.ExecuteSelectQuery(query);
                gridCalidades.DataSource = dt;
                if (gridCalidades.Columns.Contains("id_calidad")) gridCalidades.Columns["id_calidad"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar calidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCalidad_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCalidadDialog())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    CargarCalidades();
            }
        }

        private void btnToggleCalidad_Click(object sender, EventArgs e)
        {
            if (gridCalidades.CurrentRow == null) return;

            int idCalidad = Convert.ToInt32(gridCalidades.CurrentRow.Cells["id_calidad"].Value);
            bool activoActual = Convert.ToBoolean(gridCalidades.CurrentRow.Cells["activo"].Value);
            string accion = activoActual ? "desactivar" : "activar";

            if (MessageBox.Show($"¿Estás seguro de {accion} esta calidad?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string query = "UPDATE public.calidad_estatus SET activo = @activo WHERE id_calidad = @id";
                    var p = new NpgsqlParameter[]
                    {
                        new NpgsqlParameter("@activo", !activoActual),
                        new NpgsqlParameter("@id", idCalidad)
                    };
                    _db.ExecuteNonQuery(query, p);
                    CargarCalidades();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar: " + ex.Message);
                }
            }
        }

        private void gridCalidades_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = gridCalidades.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells["id_calidad"].Value);
                string codigo = row.Cells["codigo"].Value.ToString();
                string nombre = row.Cells["nombre"].Value.ToString();
                string grupo = row.Cells["grupo"].Value.ToString();
                string color = row.Cells["color_hex"].Value.ToString();
                short orden = Convert.ToInt16(row.Cells["orden"].Value);
                bool activo = Convert.ToBoolean(row.Cells["activo"].Value);

                using (var frm = new FormCalidadDialog(id, codigo, nombre, grupo, color, orden, activo))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                        CargarCalidades();
                }
            }
        }

        // ==========================================
        // PESTAÑA: MOTIVOS
        // ==========================================
        private void CargarMotivos()
        {
            try
            {
                string qDev = "SELECT id_motivo, codigo, nombre, requiere_detalle, activo FROM public.motivo_devolucion ORDER BY orden";
                gridMotivosDevolucion.DataSource = _db.ExecuteSelectQuery(qDev);
                if (gridMotivosDevolucion.Columns.Contains("id_motivo")) gridMotivosDevolucion.Columns["id_motivo"].Visible = false;

                string qReimp = "SELECT id_motivo, codigo, nombre, requiere_detalle, es_default, activo FROM public.motivo_reimpresion ORDER BY orden";
                gridMotivosReimpresion.DataSource = _db.ExecuteSelectQuery(qReimp);
                if (gridMotivosReimpresion.Columns.Contains("id_motivo")) gridMotivosReimpresion.Columns["id_motivo"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar motivos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ==========================================
        // PESTAÑA: MOTIVOS (Eventos)
        // ==========================================

        private void btnAddDevolucion_Click(object sender, EventArgs e)
        {
            using (var frm = new FormMotivoDialog(false)) // false = Devolución
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    CargarMotivos();
            }
        }

        private void btnAddReimpresion_Click(object sender, EventArgs e)
        {
            using (var frm = new FormMotivoDialog(true)) // true = Reimpresión
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    CargarMotivos();
            }
        }

        private void gridMotivosDevolucion_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = gridMotivosDevolucion.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells["id_motivo"].Value);
                string codigo = row.Cells["codigo"].Value.ToString();
                string nombre = row.Cells["nombre"].Value.ToString();
                bool reqDetalle = Convert.ToBoolean(row.Cells["requiere_detalle"].Value);
                bool activo = Convert.ToBoolean(row.Cells["activo"].Value);

                using (var frm = new FormMotivoDialog(false, id, codigo, nombre, reqDetalle, activo))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                        CargarMotivos();
                }
            }
        }

        private void gridMotivosReimpresion_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = gridMotivosReimpresion.Rows[e.RowIndex];
                int id = Convert.ToInt32(row.Cells["id_motivo"].Value);
                string codigo = row.Cells["codigo"].Value.ToString();
                string nombre = row.Cells["nombre"].Value.ToString();
                bool reqDetalle = Convert.ToBoolean(row.Cells["requiere_detalle"].Value);
                bool activo = Convert.ToBoolean(row.Cells["activo"].Value);
                bool esDefault = Convert.ToBoolean(row.Cells["es_default"].Value);

                using (var frm = new FormMotivoDialog(true, id, codigo, nombre, reqDetalle, activo, esDefault))
                {
                    if (frm.ShowDialog(this) == DialogResult.OK)
                        CargarMotivos();
                }
            }
        }
    }
}