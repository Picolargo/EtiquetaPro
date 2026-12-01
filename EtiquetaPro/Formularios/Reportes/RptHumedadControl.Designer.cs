namespace EtiquetaPro.Formularios.Reportes
{
    partial class RptHumedadControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Panel pnlResumen;
        private MetroFramework.Controls.MetroLabel lblResumen;
        private MetroFramework.Controls.MetroGrid gridResumen;
        private MetroFramework.Controls.MetroGrid gridDetalle;
        private System.Windows.Forms.SplitContainer split;
        private System.Windows.Forms.Panel pnlDetalleTitulo;
        private MetroFramework.Controls.MetroLabel lblDetalleTitulo;
        private MetroFramework.Controls.MetroLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private MetroFramework.Controls.MetroLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private MetroFramework.Controls.MetroLabel lblTurno;
        private System.Windows.Forms.ComboBox cmbTurno;
        private MetroFramework.Controls.MetroLabel lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private MetroFramework.Controls.MetroButton btnBuscar;
        private MetroFramework.Controls.MetroButton btnLimpiar;
        private MetroFramework.Controls.MetroButton btnExportar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblResumen = new MetroFramework.Controls.MetroLabel();
            this.gridResumen = new MetroFramework.Controls.MetroGrid();
            this.gridDetalle = new MetroFramework.Controls.MetroGrid();
            this.split = new System.Windows.Forms.SplitContainer();
            this.pnlDetalleTitulo = new System.Windows.Forms.Panel();
            this.lblDetalleTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblTurno = new MetroFramework.Controls.MetroLabel();
            this.cmbTurno = new System.Windows.Forms.ComboBox();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new MetroFramework.Controls.MetroButton();
            this.btnExportar = new MetroFramework.Controls.MetroButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridResumen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            this.split.Panel1.SuspendLayout();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            this.pnlDetalleTitulo.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.Transparent;
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1060, 84);
            this.pnlFiltros.TabIndex = 0;
            this.pnlFiltros.Controls.Add(this.lblDesde);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.lblHasta);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.lblTurno);
            this.pnlFiltros.Controls.Add(this.cmbTurno);
            this.pnlFiltros.Controls.Add(this.lblBuscar);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Controls.Add(this.btnBuscar);
            this.pnlFiltros.Controls.Add(this.btnLimpiar);
            this.pnlFiltros.Controls.Add(this.btnExportar);
            // 
            // lblDesde
            // 
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(0, 10);
            this.lblDesde.Text = "Desde";
            this.lblDesde.TabIndex = 0;
            // 
            // dtpDesde
            // 
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(55, 8);
            this.dtpDesde.Size = new System.Drawing.Size(115, 20);
            this.dtpDesde.TabIndex = 1;
            // 
            // lblHasta
            // 
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(185, 10);
            this.lblHasta.Text = "Hasta";
            this.lblHasta.TabIndex = 2;
            // 
            // dtpHasta
            // 
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(235, 8);
            this.dtpHasta.Size = new System.Drawing.Size(115, 20);
            this.dtpHasta.TabIndex = 3;
            // 
            // lblTurno
            // 
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.AutoSize = true;
            this.lblTurno.Location = new System.Drawing.Point(365, 10);
            this.lblTurno.Text = "Turno";
            this.lblTurno.TabIndex = 4;
            // 
            // cmbTurno
            // 
            this.cmbTurno.Name = "cmbTurno";
            this.cmbTurno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTurno.Location = new System.Drawing.Point(415, 8);
            this.cmbTurno.Size = new System.Drawing.Size(120, 21);
            this.cmbTurno.TabIndex = 5;
            // 
            // lblBuscar
            // 
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(0, 52);
            this.lblBuscar.Text = "Buscar";
            this.lblBuscar.TabIndex = 6;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Location = new System.Drawing.Point(55, 50);
            this.txtBuscar.Size = new System.Drawing.Size(480, 20);
            this.txtBuscar.TabIndex = 7;
            this.txtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyDown);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new System.Drawing.Point(610, 45);
            this.btnBuscar.Size = new System.Drawing.Size(100, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.TabIndex = 8;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(720, 45);
            this.btnLimpiar.Size = new System.Drawing.Size(100, 28);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseSelectable = true;
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Location = new System.Drawing.Point(840, 45);
            this.btnExportar.Size = new System.Drawing.Size(165, 28);
            this.btnExportar.Text = "Exportar a Excel";
            this.btnExportar.UseSelectable = true;
            this.btnExportar.TabIndex = 10;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.Transparent;
            this.pnlResumen.Controls.Add(this.lblResumen);
            this.pnlResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(1060, 30);
            this.pnlResumen.TabIndex = 2;
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblResumen.Location = new System.Drawing.Point(0, 6);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "0 registros";
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.split.Panel1.Controls.Add(this.gridResumen);
            this.split.Panel2.Controls.Add(this.gridDetalle);
            this.split.Panel2.Controls.Add(this.pnlDetalleTitulo);
            this.split.Size = new System.Drawing.Size(1060, 430);
            this.split.SplitterDistance = 150;
            this.split.TabIndex = 1;
            // 
            // pnlDetalleTitulo
            // 
            this.pnlDetalleTitulo.BackColor = System.Drawing.Color.Transparent;
            this.pnlDetalleTitulo.Controls.Add(this.lblDetalleTitulo);
            this.pnlDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDetalleTitulo.Name = "pnlDetalleTitulo";
            this.pnlDetalleTitulo.Size = new System.Drawing.Size(1060, 28);
            this.pnlDetalleTitulo.TabIndex = 1;
            // 
            // lblDetalleTitulo
            // 
            this.lblDetalleTitulo.AutoSize = true;
            this.lblDetalleTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblDetalleTitulo.Location = new System.Drawing.Point(0, 5);
            this.lblDetalleTitulo.Name = "lblDetalleTitulo";
            this.lblDetalleTitulo.TabIndex = 0;
            this.lblDetalleTitulo.Text = "Detalle por cajón";
            // 
            // gridResumen
            // 
            this.gridResumen.AllowUserToAddRows = false;
            this.gridResumen.AllowUserToDeleteRows = false;
            this.gridResumen.AllowUserToResizeRows = false;
            this.gridResumen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.gridResumen.BackgroundColor = System.Drawing.Color.White;
            this.gridResumen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridResumen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResumen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridResumen.MultiSelect = false;
            this.gridResumen.Name = "gridResumen";
            this.gridResumen.ReadOnly = true;
            this.gridResumen.RowHeadersVisible = false;
            this.gridResumen.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.gridResumen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridResumen.TabIndex = 0;
            // 
            // gridDetalle
            // 
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.AllowUserToResizeRows = false;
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
            // RptHumedadControl
            // 
            this.Controls.Add(this.split);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlFiltros);
            this.Name = "RptHumedadControl";
            this.Size = new System.Drawing.Size(1060, 544);
            ((System.ComponentModel.ISupportInitialize)(this.gridResumen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            this.pnlDetalleTitulo.ResumeLayout(false);
            this.pnlDetalleTitulo.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
