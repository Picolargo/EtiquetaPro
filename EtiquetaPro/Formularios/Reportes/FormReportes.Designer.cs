namespace EtiquetaPro.Formularios.Reportes
{
    partial class FormReportes
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private MetroFramework.Controls.MetroButton btnBuscar;

        private MetroFramework.Controls.MetroGrid gridResumen;
        private MetroFramework.Controls.MetroGrid gridDetalle;
        private MetroFramework.Controls.MetroLabel lblDetalleTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblFecha = new MetroFramework.Controls.MetroLabel();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.gridResumen = new MetroFramework.Controls.MetroGrid();
            this.lblDetalleTitulo = new MetroFramework.Controls.MetroLabel();
            this.gridDetalle = new MetroFramework.Controls.MetroGrid();

            ((System.ComponentModel.ISupportInitialize)(this.gridResumen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(250, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Reporte de Producción";

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(20, 100);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(100, 19);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha Operativa:";

            // dtpFecha
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(130, 100);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(120, 20);
            this.dtpFecha.TabIndex = 2;

            // btnBuscar
            this.btnBuscar.Location = new System.Drawing.Point(260, 98);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 25);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Text = "Generar Reporte";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // gridResumen
            this.gridResumen.AllowUserToAddRows = false;
            this.gridResumen.AllowUserToDeleteRows = false;
            this.gridResumen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResumen.BackgroundColor = System.Drawing.Color.White;
            this.gridResumen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridResumen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResumen.Location = new System.Drawing.Point(20, 140);
            this.gridResumen.MultiSelect = false;
            this.gridResumen.Name = "gridResumen";
            this.gridResumen.ReadOnly = true;
            this.gridResumen.RowHeadersVisible = false;
            this.gridResumen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResumen.Size = new System.Drawing.Size(860, 150);
            this.gridResumen.TabIndex = 4;
            this.gridResumen.SelectionChanged += new System.EventHandler(this.gridResumen_SelectionChanged);

            // lblDetalleTitulo
            this.lblDetalleTitulo.AutoSize = true;
            this.lblDetalleTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblDetalleTitulo.Location = new System.Drawing.Point(20, 310);
            this.lblDetalleTitulo.Name = "lblDetalleTitulo";
            this.lblDetalleTitulo.Size = new System.Drawing.Size(200, 19);
            this.lblDetalleTitulo.TabIndex = 5;
            this.lblDetalleTitulo.Text = "Detalle de Etiquetas del Turno";

            // gridDetalle
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDetalle.BackgroundColor = System.Drawing.Color.White;
            this.gridDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalle.Location = new System.Drawing.Point(20, 340);
            this.gridDetalle.MultiSelect = false;
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersVisible = false;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(860, 250);
            this.gridDetalle.TabIndex = 6;

            // FormReportes
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.gridDetalle);
            this.Controls.Add(this.lblDetalleTitulo);
            this.Controls.Add(this.gridResumen);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormReportes";
            this.Text = "EtiquetaPro - Reportes";
            this.Load += new System.EventHandler(this.FormReportes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridResumen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}