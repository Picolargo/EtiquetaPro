namespace EtiquetaPro.Formularios.Reportes
{
    partial class RptProduccionControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFiltro;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Panel pnlDetalleTitulo;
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
            this.pnlFiltro = new System.Windows.Forms.Panel();
            this.lblFecha = new MetroFramework.Controls.MetroLabel();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.split = new System.Windows.Forms.SplitContainer();
            this.gridResumen = new MetroFramework.Controls.MetroGrid();
            this.pnlDetalleTitulo = new System.Windows.Forms.Panel();
            this.lblDetalleTitulo = new MetroFramework.Controls.MetroLabel();
            this.gridDetalle = new MetroFramework.Controls.MetroGrid();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridResumen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            this.pnlFiltro.SuspendLayout();
            this.pnlDetalleTitulo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFiltro
            // 
            this.pnlFiltro.BackColor = System.Drawing.Color.Transparent;
            this.pnlFiltro.Controls.Add(this.lblFecha);
            this.pnlFiltro.Controls.Add(this.dtpFecha);
            this.pnlFiltro.Controls.Add(this.btnBuscar);
            this.pnlFiltro.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltro.Name = "pnlFiltro";
            this.pnlFiltro.Size = new System.Drawing.Size(1060, 44);
            this.pnlFiltro.TabIndex = 0;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(0, 12);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.TabIndex = 0;
            this.lblFecha.Text = "Fecha operativa:";
            // 
            // dtpFecha
            // 
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(120, 11);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(120, 20);
            this.dtpFecha.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(255, 8);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(130, 28);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Generar Reporte";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.split.Panel1.Controls.Add(this.gridResumen);
            this.split.Panel2.Controls.Add(this.gridDetalle);
            this.split.Panel2.Controls.Add(this.pnlDetalleTitulo);
            this.split.Size = new System.Drawing.Size(1060, 500);
            this.split.SplitterDistance = 150;
            this.split.TabIndex = 1;
            // 
            // gridResumen
            // 
            this.gridResumen.AllowUserToAddRows = false;
            this.gridResumen.AllowUserToDeleteRows = false;
            this.gridResumen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResumen.BackgroundColor = System.Drawing.Color.White;
            this.gridResumen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridResumen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridResumen.MultiSelect = false;
            this.gridResumen.Name = "gridResumen";
            this.gridResumen.ReadOnly = true;
            this.gridResumen.RowHeadersVisible = false;
            this.gridResumen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResumen.TabIndex = 0;
            this.gridResumen.SelectionChanged += new System.EventHandler(this.gridResumen_SelectionChanged);
            // 
            // pnlDetalleTitulo
            // 
            this.pnlDetalleTitulo.BackColor = System.Drawing.Color.Transparent;
            this.pnlDetalleTitulo.Controls.Add(this.lblDetalleTitulo);
            this.pnlDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDetalleTitulo.Name = "pnlDetalleTitulo";
            this.pnlDetalleTitulo.Size = new System.Drawing.Size(1060, 30);
            this.pnlDetalleTitulo.TabIndex = 1;
            // 
            // lblDetalleTitulo
            // 
            this.lblDetalleTitulo.AutoSize = true;
            this.lblDetalleTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblDetalleTitulo.Location = new System.Drawing.Point(0, 6);
            this.lblDetalleTitulo.Name = "lblDetalleTitulo";
            this.lblDetalleTitulo.TabIndex = 0;
            this.lblDetalleTitulo.Text = "Detalle de Etiquetas del Turno";
            // 
            // gridDetalle
            // 
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridDetalle.BackgroundColor = System.Drawing.Color.White;
            this.gridDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetalle.MultiSelect = false;
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersVisible = false;
            this.gridDetalle.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.TabIndex = 0;
            // 
            // RptProduccionControl
            // 
            this.Controls.Add(this.split);
            this.Controls.Add(this.pnlFiltro);
            this.Name = "RptProduccionControl";
            this.Size = new System.Drawing.Size(1060, 544);
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridResumen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.pnlFiltro.ResumeLayout(false);
            this.pnlFiltro.PerformLayout();
            this.pnlDetalleTitulo.ResumeLayout(false);
            this.pnlDetalleTitulo.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
