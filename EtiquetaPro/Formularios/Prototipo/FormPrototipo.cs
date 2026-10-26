using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace EtiquetaPro.Formularios.Prototipo
{
    public partial class FormPrototipo : MetroFramework.Forms.MetroForm
    {
        public FormPrototipo()
        {
            InitializeComponent();
            this.Shown += FormPrototipo_Shown;
        }

        private void FormPrototipo_Shown(object sender, EventArgs e)
        {
            Cargar5000Filas();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            Cargar5000Filas();
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            if (_grid.DataSource is DataTable dt && dt.DefaultView != null)
            {
                string f = _txtFiltro.Text.Trim();
                if (string.IsNullOrEmpty(f))
                {
                    dt.DefaultView.RowFilter = string.Empty;
                }
                else
                {
                    string safe = f.Replace("'", "''");
                    dt.DefaultView.RowFilter =
                        $"Folio LIKE '%{safe}%' OR Lote LIKE '%{safe}%' OR Op LIKE '%{safe}%'";
                }
            }
        }

        private void Cargar5000Filas()
        {
            var sw = Stopwatch.StartNew();

            var dt = new DataTable();
            dt.Columns.Add("Folio", typeof(string));
            dt.Columns.Add("Lote", typeof(string));
            dt.Columns.Add("Op", typeof(string));
            dt.Columns.Add("Cajon", typeof(int));
            dt.Columns.Add("Kg", typeof(decimal));
            dt.Columns.Add("Humedad", typeof(decimal));
            dt.Columns.Add("Calidad", typeof(string));
            dt.Columns.Add("Estado", typeof(string));
            dt.Columns.Add("CapturadaEn", typeof(DateTime));

            const int N = 5000;
            for (int i = 1; i <= N; i++)
            {
                dt.Rows.Add(
                    "PL-2025-" + i.ToString("D6"),
                    "LOTE" + (i % 97).ToString("D3"),
                    "OP" + (i % 53).ToString("D3"),
                    (i % 500) + 1,
                    10.5m + (i % 100),
                    18.0m + (i % 20),
                    (i % 3 == 0) ? "VERDE" : (i % 3 == 1) ? "AMARILLO" : "ROJO",
                    (i % 4 == 0) ? "CAPTURADA" : (i % 4 == 1) ? "PENDIENTE_REVISION"
                        : (i % 4 == 2) ? "DEVUELTA" : "ENTREGADA",
                    DateTime.Today.AddMinutes(-i)
                );
            }

            _grid.SuspendLayout();
            _grid.DataSource = dt;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.AllowUserToAddRows = false;
            _grid.ReadOnly = true;
            _grid.ResumeLayout();

            sw.Stop();
            _lblCarga.Text = $"Cargadas {N:N0} filas en {sw.ElapsedMilliseconds} ms " +
                             $"(objetivo: < 1500 ms en equipo del propietario).";
        }
    }
}