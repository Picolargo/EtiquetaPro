using System;
using System.Data;
using System.Windows.Forms;
using MetroFramework.Forms;
using EtiquetaPro.Infraestructura;
using EtiquetaPro.Servicios;
using EtiquetaPro.Formularios.Supervisor; // Para FormCorreccionEtiqueta

namespace EtiquetaPro.Formularios.Supervisor
{
    public partial class FormPanelSupervisor : MetroForm
    {
        private readonly SupervisorService _service;

        public FormPanelSupervisor()
        {
            InitializeComponent();
            _service = new SupervisorService();
        }

        private void FormPanelSupervisor_Load(object sender, EventArgs e)
        {
            if (!Permisos.TienePermiso(Sesion.Actual.Perfil, PermisoCodigos.ETIQUETA_EDITAR))
            {
                MessageBox.Show("No tienes permisos para corregir etiquetas.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            CargarPendientes();
        }

        private void CargarPendientes()
        {
            try
            {
                // 1. Apagamos la autogeneración de columnas
                gridPendientes.AutoGenerateColumns = false;

                // 2. Obtenemos los datos
                DataTable dt = _service.ObtenerPendientesCorreccion();

                // 3. Asignamos los datos
                gridPendientes.DataSource = dt;

                // 4. Formatear fecha
                if (gridPendientes.Columns["colFecha"] != null)
                    gridPendientes.Columns["colFecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                

                lblInfo.Text = $"Etiquetas devueltas pendientes: {dt.Rows.Count}";
                gridPendientes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pendientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Corregir_Click(object sender, EventArgs e)
        {
            if (gridPendientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una etiqueta para corregir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = gridPendientes.SelectedRows[0];

            // Leemos las columnas ocultas usando su Name del diseñador
            long idEtiqueta = Convert.ToInt64(row.Cells["id_etiqueta"].Value);
            int versionActual = Convert.ToInt32(row.Cells["version_actual"].Value);

            using (var frm = new FormCorreccionEtiqueta(idEtiqueta, versionActual))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CargarPendientes(); // Refrescar al cerrar
                }
            }
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            CargarPendientes();
        }
    }
}