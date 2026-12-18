using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;

namespace EtiquetaPro.Formularios.Administracion
{
    public partial class FormAdministracion : MetroForm
    {
        private DatabaseHelper _db;
        private UsuarioService _usuarios;

        private const string MensajeAdminProtegido =
            "Usuario administrador protegido: solo se puede cambiar su contraseña.";

        public FormAdministracion()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
            _usuarios = new UsuarioService();

            grid_claves_desh.MultiSelect = false;
            grid_claves_desh.ReadOnly = true;
            grid_claves_desh.AllowUserToAddRows = false;
            grid_claves_desh.AllowUserToDeleteRows = false;
            grid_claves_desh.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            gridOpSemaforo.MultiSelect = false;
            gridOpSemaforo.ReadOnly = true;
            gridOpSemaforo.AllowUserToAddRows = false;
            gridOpSemaforo.AllowUserToDeleteRows = false;
            gridOpSemaforo.SelectionMode =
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

            // La pestaña de usuarios solo existe para quien tiene permiso
            bool puedeUsuarios = TieneAccesoUsuarios();
            if (!puedeUsuarios)
                tabControl.TabPages.Remove(Tabusuarios);

            CargarCalidades();
            CargarMotivos();
            CargarClavesProducto();
            CargarOpSemaforo();
            if (puedeUsuarios)
                CargarUsuarios();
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

        // ==========================================
        // PESTAÑA: USUARIOS (CRUD sobre Empleados."Usuarios")
        // ==========================================
        private bool TieneAccesoUsuarios()
        {
            return Permisos.TienePermiso(Sesion.Actual, PermisoCodigos.USUARIOS_GESTIONAR);
        }

        private bool FilaUsuario(out int id, out string usuario, out string noEmp, out string nivel, out bool activo)
        {
            id = 0; usuario = noEmp = nivel = string.Empty; activo = true;
            if (gridUsuarios.CurrentRow == null || !gridUsuarios.Columns.Contains("ID_User")) return false;

            DataGridViewRow r = gridUsuarios.CurrentRow;
            if (r.Cells["ID_User"].Value == null || r.Cells["ID_User"].Value == DBNull.Value) return false;

            id = Convert.ToInt32(r.Cells["ID_User"].Value);
            usuario = Convert.ToString(r.Cells["Usuario"].Value);
            noEmp = Convert.ToString(r.Cells["No_Empleado"].Value);
            nivel = Convert.ToString(r.Cells["Nivel"].Value);
            activo = r.Cells["Activo"].Value != null && r.Cells["Activo"].Value != DBNull.Value
                && Convert.ToBoolean(r.Cells["Activo"].Value);
            return true;
        }

        private void ActualizarBotonesUsuarios()
        {
            int id; string u, n, nv; bool a;
            bool hay = FilaUsuario(out id, out u, out n, out nv, out a);
            bool protegido = hay && UsuarioService.EsAdminProtegido(id, u);

            btn_EditarUsuario.Enabled = hay;
            btn_PasswordUsuario.Enabled = hay;
            btn_EliminarUsuario.Enabled = hay && !protegido;
            btn_ActivarUsuario.Enabled = hay && !(protegido && a);
            btn_ActivarUsuario.Text = (hay && !a) ? "Activar" : "Desactivar";
        }

        private void CargarUsuarios()
        {
            try
            {
                int? idSel = null;
                int id; string u, n, nv; bool a;
                if (FilaUsuario(out id, out u, out n, out nv, out a)) idSel = id;

                gridUsuarios.DataSource = _usuarios.Listar(txtBuscarUsuario.Text, chkSoloActivos.Checked);

                gridUsuarios.Columns["ID_User"].HeaderText = "ID";
                gridUsuarios.Columns["ID_User"].Width = 60;
                gridUsuarios.Columns["Usuario"].HeaderText = "Usuario";
                gridUsuarios.Columns["Usuario"].Width = 200;
                gridUsuarios.Columns["No_Empleado"].HeaderText = "No. empleado";
                gridUsuarios.Columns["No_Empleado"].Width = 140;
                gridUsuarios.Columns["Nivel"].HeaderText = "Nivel";
                gridUsuarios.Columns["Nivel"].Width = 180;
                gridUsuarios.Columns["Activo"].HeaderText = "Activo";
                gridUsuarios.Columns["Activo"].Width = 80;

                if (idSel.HasValue)
                {
                    foreach (DataGridViewRow row in gridUsuarios.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["ID_User"].Value) == idSel.Value)
                        {
                            row.Selected = true;
                            gridUsuarios.CurrentCell = row.Cells["Usuario"];
                            break;
                        }
                    }
                }
                ActualizarBotonesUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Error al cargar los usuarios:\n\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AvisarSincronizacion()
        {
            if (string.IsNullOrEmpty(_usuarios.AdvertenciaSync)) return;
            MessageBox.Show(this,
                "El cambio se guardó, pero no se pudo actualizar la copia del usuario en la base de etiquetas:\n\n"
                + _usuarios.AdvertenciaSync + "\n\nSe corregirá solo la próxima vez que ese usuario inicie sesión.",
                "Advertencia de sincronización", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void gridUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarBotonesUsuarios();
        }

        private void chkSoloActivos_CheckedChanged(object sender, EventArgs e)
        {
            CargarUsuarios();
        }
        private void gridUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) EditarUsuarioSeleccionado();
        }

        private void EditarUsuarioSeleccionado()
        {
            if (!TieneAccesoUsuarios()) return;

            int id; string usuario, noEmp, nivel; bool activo;
            if (!FilaUsuario(out id, out usuario, out noEmp, out nivel, out activo)) return;

            bool protegido = UsuarioService.EsAdminProtegido(id, usuario);
            ModoUsuarioDialog modo = protegido ? ModoUsuarioDialog.SoloPassword : ModoUsuarioDialog.Editar;

            using (var dlg = new FormUsuarioDialog(modo, _usuarios.ObtenerNiveles(), usuario, noEmp, nivel, activo,
                protegido ? MensajeAdminProtegido : null))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    if (!protegido)
                    {
                        if (_usuarios.Duplicado(dlg.Usuario, dlg.NoEmpleado, id))
                        {
                            MessageBox.Show(this, "Ya existe otro usuario con ese nombre o número de empleado.",
                                "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (id == Sesion.Actual.IdUsuario && !dlg.Activo)
                        {
                            MessageBox.Show(this, "No puedes desactivar tu propio usuario.",
                                "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    _usuarios.Actualizar(id, dlg.Usuario, dlg.NoEmpleado, dlg.Nivel, dlg.Activo, dlg.Password);
                    AvisarSincronizacion();
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo guardar el usuario:\n\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void gridUsuarios_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !gridUsuarios.Columns.Contains("Activo")) return;
            object v = gridUsuarios.Rows[e.RowIndex].Cells["Activo"].Value;
            if (v != null && v != DBNull.Value && !Convert.ToBoolean(v))
                e.CellStyle.ForeColor = Color.Gray;
        }
        private System.Windows.Forms.Timer _timerBuscarUsuario;
        private void txtBuscarUsuario_TextChanged(object sender, EventArgs e)
        {
            // Espera 300 ms después de la última tecla antes de consultar.
            // Si el texto queda vacío, CargarUsuarios() trae todos (limpia el filtro).
            if (_timerBuscarUsuario == null)
            {
                _timerBuscarUsuario = new System.Windows.Forms.Timer();
                _timerBuscarUsuario.Interval = 300;
                _timerBuscarUsuario.Tick += delegate
                {
                    _timerBuscarUsuario.Stop();
                    if (!IsDisposed) CargarUsuarios();
                };
            }

            _timerBuscarUsuario.Stop();
            _timerBuscarUsuario.Start();
        }

        private void btn_AddCalidad_Click(object sender, EventArgs e)
        {
            using (var frm = new FormCalidadDialog())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    CargarCalidades();
            }
        }

        private void btn_ToggleCalidad_Click(object sender, EventArgs e)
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

        private void btn_AddDevolucion_Click(object sender, EventArgs e)
        {
            using (var frm = new FormMotivoDialog(false)) // false = Devolución
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    CargarMotivos();
            }
        }

        private void btn_AddReimpresion_Click(object sender, EventArgs e)
        {
            using (var frm = new FormMotivoDialog(true)) // true = Reimpresión
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    CargarMotivos();
            }
        }

        private void btnagregar_clave_Click(object sender, EventArgs e)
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
        private void btn_NuevoUsuario_Click(object sender, EventArgs e)
        {
            if (!TieneAccesoUsuarios()) return;

            using (var dlg = new FormUsuarioDialog(ModoUsuarioDialog.Nuevo, _usuarios.ObtenerNiveles()))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    if (_usuarios.Duplicado(dlg.Usuario, dlg.NoEmpleado, 0))
                    {
                        MessageBox.Show(this, "Ya existe un usuario con ese nombre o número de empleado.",
                            "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    _usuarios.Crear(dlg.Usuario, dlg.NoEmpleado, dlg.Nivel, dlg.Password, dlg.Activo);
                    AvisarSincronizacion();
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo crear el usuario:\n\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_EditarUsuario_Click(object sender, EventArgs e)
        {
            EditarUsuarioSeleccionado();
        }

        private void btn_PasswordUsuario_Click(object sender, EventArgs e)
        {
            if (!TieneAccesoUsuarios()) return;

            int id; string usuario, noEmp, nivel; bool activo;
            if (!FilaUsuario(out id, out usuario, out noEmp, out nivel, out activo)) return;

            using (var dlg = new FormUsuarioDialog(ModoUsuarioDialog.SoloPassword, _usuarios.ObtenerNiveles(),
                usuario, noEmp, nivel, activo))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _usuarios.CambiarPassword(id, dlg.Password);
                    MessageBox.Show(this, "Contraseña actualizada para " + usuario + ".", "Contraseña",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo cambiar la contraseña:\n\n" + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_ActivarUsuario_Click(object sender, EventArgs e)
        {
            if (!TieneAccesoUsuarios()) return;

            int id; string usuario, noEmp, nivel; bool activo;
            if (!FilaUsuario(out id, out usuario, out noEmp, out nivel, out activo)) return;

            bool nuevoEstado = !activo;

            if (!nuevoEstado)
            {
                if (UsuarioService.EsAdminProtegido(id, usuario))
                {
                    MessageBox.Show(this, "El usuario administrador no se puede desactivar.",
                        "Usuario protegido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (id == Sesion.Actual.IdUsuario)
                {
                    MessageBox.Show(this, "No puedes desactivar tu propio usuario.",
                        "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string accion = nuevoEstado ? "activar" : "desactivar";
            if (MessageBox.Show(this,
                "¿Deseas " + accion + " al usuario \"" + usuario + "\"?\n\n" +
                "El cambio aplica a todos los sistemas que usan este usuario.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _usuarios.CambiarActivo(id, nuevoEstado);
                AvisarSincronizacion();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo cambiar el estado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_EliminarUsuario_Click(object sender, EventArgs e)
        {
            if (!TieneAccesoUsuarios()) return;

            int id; string usuario, noEmp, nivel; bool activo;
            if (!FilaUsuario(out id, out usuario, out noEmp, out nivel, out activo)) return;

            if (UsuarioService.EsAdminProtegido(id, usuario))
            {
                MessageBox.Show(this, "El usuario administrador no se puede eliminar; solo se puede cambiar su contraseña.",
                    "Usuario protegido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (id == Sesion.Actual.IdUsuario)
            {
                MessageBox.Show(this, "No puedes eliminar tu propio usuario.",
                    "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(this,
                "¿Eliminar al usuario \"" + usuario + "\"?\n\n" +
                "Esta acción no se puede deshacer y aplica a todos los sistemas que usan este usuario. " +
                "Si solo quieres que deje de entrar, mejor desactívalo.",
                "Eliminar usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                _usuarios.Eliminar(id);
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_delete_calidad_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            if (gridCalidades.CurrentRow == null)
            {
                MessageBox.Show(
                    this,
                    "Selecciona la calidad que deseas borrar.",
                    "Seleccionar calidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int idCalidad = Convert.ToInt32(gridCalidades.CurrentRow.Cells["id_calidad"].Value);
            string codigo = Convert.ToString(gridCalidades.CurrentRow.Cells["codigo"].Value);
            string nombre = Convert.ToString(gridCalidades.CurrentRow.Cells["nombre"].Value);

            if (MessageBox.Show(
                this,
                "¿Deseas borrar permanentemente la calidad " + codigo + " (" + nombre + ")?\n\n" +
                "Esta acción no se puede deshacer. Si ya se usó en etiquetas capturadas, " +
                "la base de datos no permitirá borrarla; en ese caso desactívala.",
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
            DELETE FROM public.calidad_estatus
            WHERE id_calidad = @id;";

                int afectados;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idCalidad);

                    conexion.Open();
                    afectados = comando.ExecuteNonQuery();
                }

                MessageBox.Show(
                    this,
                    afectados == 1
                        ? "Calidad eliminada correctamente."
                        : "La calidad ya no existe. Se actualizará el catálogo.",
                    "Catálogo de calidades",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarCalidades();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(
                    this,
                    ex.SqlState == "23503"
                        ? "No se puede borrar la calidad porque ya está relacionada con etiquetas capturadas. Desactívala en su lugar."
                        : "Error al borrar la calidad:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Error al borrar la calidad:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_delete_devolucion_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            if (gridMotivosDevolucion.CurrentRow == null)
            {
                MessageBox.Show(
                    this,
                    "Selecciona el motivo de devolución que deseas borrar.",
                    "Seleccionar motivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int idMotivo = Convert.ToInt32(gridMotivosDevolucion.CurrentRow.Cells["id_motivo"].Value);
            string codigo = Convert.ToString(gridMotivosDevolucion.CurrentRow.Cells["codigo"].Value);
            string nombre = Convert.ToString(gridMotivosDevolucion.CurrentRow.Cells["nombre"].Value);

            if (MessageBox.Show(
                this,
                "¿Deseas borrar permanentemente el motivo de devolución " + codigo + " (" + nombre + ")?\n\n" +
                "Esta acción no se puede deshacer. Si ya se usó en devoluciones registradas, " +
                "la base de datos no permitirá borrarlo; en ese caso desactívalo.",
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
            DELETE FROM public.motivo_devolucion
            WHERE id_motivo = @id;";

                int afectados;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idMotivo);

                    conexion.Open();
                    afectados = comando.ExecuteNonQuery();
                }

                MessageBox.Show(
                    this,
                    afectados == 1
                        ? "Motivo de devolución eliminado correctamente."
                        : "El motivo ya no existe. Se actualizará el catálogo.",
                    "Catálogo de motivos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarMotivos();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(
                    this,
                    ex.SqlState == "23503"
                        ? "No se puede borrar el motivo porque ya está relacionado con devoluciones registradas. Desactívalo en su lugar."
                        : "Error al borrar el motivo de devolución:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Error al borrar el motivo de devolución:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_delete_reimpresion_Click(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            if (gridMotivosReimpresion.CurrentRow == null)
            {
                MessageBox.Show(
                    this,
                    "Selecciona el motivo de reimpresión que deseas borrar.",
                    "Seleccionar motivo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int idMotivo = Convert.ToInt32(gridMotivosReimpresion.CurrentRow.Cells["id_motivo"].Value);
            string codigo = Convert.ToString(gridMotivosReimpresion.CurrentRow.Cells["codigo"].Value);
            string nombre = Convert.ToString(gridMotivosReimpresion.CurrentRow.Cells["nombre"].Value);
            bool esDefault = Convert.ToBoolean(gridMotivosReimpresion.CurrentRow.Cells["es_default"].Value);

            string avisoDefault = esDefault
                ? "\n\nActualmente es el motivo de reimpresión por defecto; al borrarlo ya no habrá un valor por defecto seleccionado."
                : string.Empty;

            if (MessageBox.Show(
                this,
                "¿Deseas borrar permanentemente el motivo de reimpresión " + codigo + " (" + nombre + ")?\n\n" +
                "Esta acción no se puede deshacer. Si ya se usó en impresiones registradas, " +
                "la base de datos no permitirá borrarlo; en ese caso desactívalo." + avisoDefault,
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
            DELETE FROM public.motivo_reimpresion
            WHERE id_motivo = @id;";

                int afectados;

                using (var conexion = new NpgsqlConnection(
                    ConnectionProvider.CadenaEtiquetaPro()))
                using (var comando = new NpgsqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idMotivo);

                    conexion.Open();
                    afectados = comando.ExecuteNonQuery();
                }

                MessageBox.Show(
                    this,
                    afectados == 1
                        ? "Motivo de reimpresión eliminado correctamente."
                        : "El motivo ya no existe. Se actualizará el catálogo.",
                    "Catálogo de motivos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarMotivos();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(
                    this,
                    ex.SqlState == "23503"
                        ? "No se puede borrar el motivo porque ya está relacionado con impresiones registradas. Desactívalo en su lugar."
                        : "Error al borrar el motivo de reimpresión:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Error al borrar el motivo de reimpresión:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
        // PESTAÑA: OPs CON SEMÁFORO
        // El grid se llena AUTOMÁTICAMENTE con todas las OPs de Reporteo
        // (public."Detalles_OP"."Orden_Produccion"), cruzadas con el
        // catálogo cat_op_semaforo de etiquetapro: las que no están en el
        // catálogo aparecen con requiere_semaforo = false (por defecto).
        // Así solo hay que marcar cuáles requieren el campo Semáforo.
        // ==========================================
        private void CargarOpSemaforo()
        {
            try
            {
                // 1) Todas las OPs desde Reporteo (misma consulta que Captura/Corrección).
                var dbReporteo = new DatabaseHelper(ConnectionProvider.CadenaReporteo());
                string qOPs = "SELECT DISTINCT \"Orden_Produccion\" FROM public.\"Detalles_OP\" WHERE \"Orden_Produccion\" IS NOT NULL ORDER BY \"Orden_Produccion\"";
                DataTable dtReporteo = dbReporteo.ExecuteSelectQuery(qOPs);

                // 2) Configuración guardada en el catálogo de etiquetapro.
                DataTable dtCatalogo = _db.ExecuteSelectQuery(@"
            SELECT op_codigo, requiere_semaforo
            FROM public.cat_op_semaforo;");

                var configuradas = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow fila in dtCatalogo.Rows)
                {
                    string opCat = Convert.ToString(fila["op_codigo"]).Trim();
                    if (opCat.Length > 0)
                        configuradas[opCat] = Convert.ToBoolean(fila["requiere_semaforo"]);
                }

                // 3) El grid es exactamente la lista de Reporteo: si una OP se
                //    borra o se renombra allá, aquí desaparece/cambia al recargar.
                //    Este sistema solo guarda si requiere semáforo (true/false).
                var dt = new DataTable();
                dt.Columns.Add("op_codigo", typeof(string));
                dt.Columns.Add("requiere_semaforo", typeof(bool));

                var vistas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (DataRow fila in dtReporteo.Rows)
                {
                    string op = Convert.ToString(fila["Orden_Produccion"]).Trim();
                    if (op.Length == 0 || !vistas.Add(op))
                        continue;

                    bool requiere;
                    bool enCatalogo = configuradas.TryGetValue(op, out requiere);
                    dt.Rows.Add(op, enCatalogo && requiere);
                }

                dt.DefaultView.Sort = "op_codigo ASC";

                gridOpSemaforo.DataSource = dt;

                gridOpSemaforo.Columns["op_codigo"].HeaderText = "OP";
                gridOpSemaforo.Columns["requiere_semaforo"].HeaderText = "Requiere Semáforo";

                gridOpSemaforo.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                gridOpSemaforo.Columns["op_codigo"].FillWeight = 60;
                gridOpSemaforo.Columns["requiere_semaforo"].FillWeight = 40;

                gridOpSemaforo.ClearSelection();
                gridOpSemaforo.CurrentCell = null;
            }
            catch (Exception ex)
            {
                string detalle = ex.InnerException != null
                    ? ex.InnerException.Message
                    : ex.Message;

                MessageBox.Show(
                    this,
                    "Error al cargar las OP con semáforo:\n\n" + detalle +
                    "\n\nVerifica la conexión con Reporteo (de ahí salen las OPs) y " +
                    "con etiquetapro. Si el detalle indica que la tabla " +
                    "cat_op_semaforo no existe, ejecuta " +
                    "BaseDatos\\actualizacion_campo_semaforo.sql en la base " +
                    "'etiquetapro' a la que apunta la app.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool FilaOpSemaforo(out string op, out bool requiereSemaforo)
        {
            op = string.Empty;
            requiereSemaforo = false;

            if (gridOpSemaforo.CurrentRow == null)
                return false;

            object valorOp = gridOpSemaforo.CurrentRow.Cells["op_codigo"].Value;
            if (valorOp == null || valorOp == DBNull.Value)
                return false;

            op = Convert.ToString(valorOp);
            object valorReq = gridOpSemaforo.CurrentRow.Cells["requiere_semaforo"].Value;
            requiereSemaforo = valorReq != null && valorReq != DBNull.Value
                && Convert.ToBoolean(valorReq);
            return true;
        }

        private void EditarOpSemaforoSeleccionada()
        {
            if (!Permisos.TienePermiso(
                Sesion.Actual, PermisoCodigos.CATALOGO_ADMIN))
                return;

            string op;
            bool requiereSemaforo;
            if (!FilaOpSemaforo(out op, out requiereSemaforo))
            {
                MessageBox.Show(
                    this,
                    "Selecciona la OP que deseas editar.",
                    "Seleccionar OP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (var formulario = new FormOpSemaforoDialog(op, requiereSemaforo))
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                    CargarOpSemaforo();
            }
        }

        private void btn_EditOpSemaforo_Click(object sender, EventArgs e)
        {
            EditarOpSemaforoSeleccionada();
        }

        private void gridOpSemaforo_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                EditarOpSemaforoSeleccionada();
        }

    }
}