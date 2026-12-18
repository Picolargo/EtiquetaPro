using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace EtiquetaPro.Servicios
{
    /// <summary>
    /// Exporta a Excel (EPPlus) lo que se ve en un DataGridView: solo columnas visibles.
    /// </summary>
    public static class ExcelExportador
    {
        static ExcelExportador()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Picolargo");
        }

        public static void ExportarConDialogo(IWin32Window owner, DataGridView grid,
            string hoja, string titulo, string nombreBase)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show(owner, "No hay datos para exportar.", "Exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
                dlg.FileName = nombreBase + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (dlg.ShowDialog(owner) != DialogResult.OK) return;

                try
                {
                    Exportar(grid, hoja, titulo, dlg.FileName);
                    MessageBox.Show(owner, "Archivo guardado correctamente.", "Exportar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, "No se pudo exportar: " + ex.Message, "Exportar",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public static void Exportar(DataGridView grid, string hoja, string titulo, string ruta)
        {
            ExportarVarias(ruta, new[] { new HojaExcel(grid, hoja, titulo) });
        }

        public class HojaExcel
        {
            public DataGridView Grid;
            public string Nombre;
            public string Titulo;
            public HojaExcel(DataGridView grid, string nombre, string titulo)
            {
                Grid = grid; Nombre = nombre; Titulo = titulo;
            }
        }

        /// <summary>Exporta varias grids, cada una en su propia hoja.</summary>
        public static void ExportarVarias(IWin32Window owner, string nombreBase, params HojaExcel[] hojas)
        {
            if (hojas == null || hojas.Length == 0 || hojas[0].Grid == null || hojas[0].Grid.Rows.Count == 0)
            {
                MessageBox.Show(owner, "No hay datos para exportar.", "Exportar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Libro de Excel (*.xlsx)|*.xlsx";
                dlg.FileName = nombreBase + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (dlg.ShowDialog(owner) != DialogResult.OK) return;

                try
                {
                    ExportarVarias(dlg.FileName, hojas);
                    MessageBox.Show(owner, "Archivo guardado correctamente.", "Exportar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, "No se pudo exportar: " + ex.Message, "Exportar",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void ExportarVarias(string ruta, HojaExcel[] hojas)
        {
            using (var pkg = new ExcelPackage())
            {
                foreach (var h in hojas)
                    if (h.Grid != null) AgregarHoja(pkg, h.Grid, h.Nombre, h.Titulo);
                pkg.SaveAs(new FileInfo(ruta));
            }
        }

        private static void AgregarHoja(ExcelPackage pkg, DataGridView grid, string hoja, string titulo)
        {
            {
                var ws = pkg.Workbook.Worksheets.Add(hoja);

                var columnas = new System.Collections.Generic.List<DataGridViewColumn>();
                foreach (DataGridViewColumn c in grid.Columns)
                    if (c.Visible) columnas.Add(c);
                int anchoTabla = Math.Max(columnas.Count, 1);

                int fila = 1;
                // Título y fecha: ocupan todo el ancho de la tabla (celdas combinadas)
                ws.Cells[fila, 1].Value = titulo;
                ws.Cells[fila, 1, fila, anchoTabla].Merge = true;
                var rTitulo = ws.Cells[fila, 1, fila, anchoTabla];
                rTitulo.Style.Font.Bold = true;
                rTitulo.Style.Font.Size = 14;
                rTitulo.Style.WrapText = false;
                rTitulo.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                rTitulo.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                fila++;

                ws.Cells[fila, 1].Value = "Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                ws.Cells[fila, 1, fila, anchoTabla].Merge = true;
                var rFecha = ws.Cells[fila, 1, fila, anchoTabla];
                rFecha.Style.WrapText = false;
                rFecha.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                fila += 2;

                int encabezado = fila;
                for (int i = 0; i < columnas.Count; i++)
                {
                    var celda = ws.Cells[encabezado, i + 1];
                    celda.Value = columnas[i].HeaderText;
                    celda.Style.Font.Bold = true;
                    celda.Style.Font.Color.SetColor(Color.White);
                    celda.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    celda.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(230, 126, 34));
                }
                fila++;

                foreach (DataGridViewRow r in grid.Rows)
                {
                    for (int i = 0; i < columnas.Count; i++)
                    {
                        object v = r.Cells[columnas[i].Index].Value;
                        if (v == null || v == DBNull.Value)
                        {
                            // Si la celda se muestra con un texto (p. ej. AW = NULL -> "N/A"
                            // vía CellFormatting), exportar ese mismo texto en vez de dejarla vacía.
                            string texto = r.Cells[columnas[i].Index].FormattedValue?.ToString();
                            if (!string.IsNullOrEmpty(texto))
                                ws.Cells[fila, i + 1].Value = texto;
                            continue;
                        }

                        var celda = ws.Cells[fila, i + 1];
                        celda.Value = v;
                        if (v is DateTime)
                        {
                            var d = (DateTime)v;
                            celda.Style.Numberformat.Format =
                                d.TimeOfDay == TimeSpan.Zero ? "dd/mm/yyyy" : "dd/mm/yyyy hh:mm";
                        }
                        else if (v is decimal || v is double || v is float)
                        {
                            celda.Style.Numberformat.Format = "#,##0.00";
                        }
                    }
                    fila++;
                }

                int ultima = fila - 1;
                if (ultima >= encabezado)
                {
                    var rango = ws.Cells[encabezado, 1, ultima, columnas.Count];
                    rango.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    rango.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    rango.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    rango.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    rango.Style.VerticalAlignment = ExcelVerticalAlignment.Top;
                    ws.Cells[encabezado, 1, ultima, columnas.Count].AutoFilter = true;
                }

                if (ultima >= encabezado)
                    ws.Cells[encabezado, 1, ultima, anchoTabla].AutoFitColumns(8, 50);
                for (int i = 1; i <= columnas.Count; i++)
                    ws.Column(i).Style.WrapText = true;
                ws.View.FreezePanes(encabezado + 1, 1);

            }
        }
    }
}
