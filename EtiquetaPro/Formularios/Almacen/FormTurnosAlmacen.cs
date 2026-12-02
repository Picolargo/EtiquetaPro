using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MetroFramework.Forms;
using Npgsql;
using EtiquetaPro.Infraestructura;

namespace EtiquetaPro.Formularios.Almacen
{
    public partial class FormTurnosAlmacen : MetroForm
    {
        private DatabaseHelper _db;

        public FormTurnosAlmacen()
        {
            InitializeComponent();
            _db = new DatabaseHelper();
        }

        private void FormTurnosAlmacen_Load(object sender, EventArgs e)
        {
            if (!Sesion.HaySesion)
            {
                MessageBox.Show("No hay sesión activa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            CargarJornadasCerradas();
        }

        private void CargarJornadasCerradas()
        {
            try
            {
                // Solo jornadas CERRADAS que tengan al menos una etiqueta PENDIENTE_REVISION
                string query = @"
                    SELECT id_jornada, fecha_operativa, turno_nombre, total_etiquetas,
                           pendientes_revision, devueltas, entregadas, numero_entregas
                      FROM public.v_jornada_resumen
                     WHERE estado = 'CERRADA'
                       AND pendientes_revision > 0
                     ORDER BY fecha_operativa DESC, id_turno DESC";

                var dt = _db.ExecuteSelectQuery(query);
                gridJornadas.DataSource = dt;

                if (gridJornadas.Columns.Contains("id_jornada")) gridJornadas.Columns["id_jornada"].Visible = false;
                if (gridJornadas.Columns.Contains("fecha_operativa")) gridJornadas.Columns["fecha_operativa"].HeaderText = "Fecha";
                if (gridJornadas.Columns.Contains("turno_nombre")) gridJornadas.Columns["turno_nombre"].HeaderText = "Turno";
                if (gridJornadas.Columns.Contains("total_etiquetas")) gridJornadas.Columns["total_etiquetas"].HeaderText = "Total";
                if (gridJornadas.Columns.Contains("pendientes_revision")) gridJornadas.Columns["pendientes_revision"].HeaderText = "Pendientes";
                if (gridJornadas.Columns.Contains("devueltas")) gridJornadas.Columns["devueltas"].HeaderText = "Devueltas";
                if (gridJornadas.Columns.Contains("entregadas")) gridJornadas.Columns["entregadas"].HeaderText = "Entregadas";
                if (gridJornadas.Columns.Contains("numero_entregas")) gridJornadas.Columns["numero_entregas"].HeaderText = "# Entregas";

                lblInfo.Text = dt.Rows.Count == 0
                    ? "No hay jornadas cerradas con etiquetas pendientes de revisión."
                    : $"{dt.Rows.Count} jornada(s) pendiente(s) de revisión.";
            }
            catch (PostgresException pgEx)
            {
                MessageBox.Show($"Error BD ({pgEx.SqlState}): {pgEx.MessageText}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar jornadas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Revisar_Click(object sender, EventArgs e)
        {
            if (gridJornadas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una jornada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = gridJornadas.CurrentRow;
            long idJornada = Convert.ToInt64(row.Cells["id_jornada"].Value);
            string turno = row.Cells["turno_nombre"].Value?.ToString() ?? "";
            DateTime fecha = Convert.ToDateTime(row.Cells["fecha_operativa"].Value);

            using (var frm = new FormRevisionTurno(idJornada, fecha, turno))
            {
                frm.ShowDialog(this);
            }
            CargarJornadasCerradas(); // refrescar contadores
        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            CargarJornadasCerradas();
        }
    }
}