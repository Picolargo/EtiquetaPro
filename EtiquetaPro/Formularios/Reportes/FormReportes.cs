using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using EtiquetaPro.Infraestructura;
using MetroFramework.Forms;

namespace EtiquetaPro.Formularios.Reportes
{
    public partial class FormReportes : MetroForm
    {
        public FormReportes()
        {
            InitializeComponent();
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            List<ReporteDefinicion> disponibles = ReporteCatalogo.Disponibles(Sesion.Actual);

            if (disponibles.Count == 0)
            {
                MessageBox.Show("No tienes permisos para ver reportes.", "Acceso Denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            cmbReporte.DisplayMember = "Nombre";
            cmbReporte.DataSource = disponibles;
            cmbReporte.SelectedIndexChanged += cmbReporte_SelectedIndexChanged;

            MostrarReporte(disponibles[0]);
        }

        private void cmbReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            var def = cmbReporte.SelectedItem as ReporteDefinicion;
            if (def != null) MostrarReporte(def);
        }

        private void MostrarReporte(ReporteDefinicion def)
        {
            pnlReporte.SuspendLayout();

            foreach (Control c in new List<Control>(pnlReporte.Controls.Cast<Control>()))
            {
                pnlReporte.Controls.Remove(c);
                c.Dispose();
            }

            UserControl ctl = def.Crear();
            ctl.Dock = DockStyle.Fill;
            pnlReporte.Controls.Add(ctl);
            pnlReporte.ResumeLayout(true);

            var rep = ctl as IReporteControl;
            if (rep != null) rep.Cargar();
        }
    }
}
