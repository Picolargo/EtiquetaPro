namespace EtiquetaPro.Formularios.Reportes
{
    partial class RptSeguimientoTratamientoControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Panel pnlResumen;
        private MetroFramework.Controls.MetroGrid grid;
        private MetroFramework.Controls.MetroLabel lblResumen;
        private MetroFramework.Controls.MetroLabel lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private MetroFramework.Controls.MetroLabel lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private MetroFramework.Controls.MetroLabel lblTurno;
        private System.Windows.Forms.ComboBox cmbTurno;
        private MetroFramework.Controls.MetroLabel lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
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
            this.grid = new MetroFramework.Controls.MetroGrid();
            this.lblResumen = new MetroFramework.Controls.MetroLabel();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblTurno = new MetroFramework.Controls.MetroLabel();
            this.cmbTurno = new System.Windows.Forms.ComboBox();
            this.lblEstado = new MetroFramework.Controls.MetroLabel();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new MetroFramework.Controls.MetroButton();
            this.btnExportar = new MetroFramework.Controls.MetroButton();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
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
            this.pnlFiltros.Controls.Add(this.lblEstado);
            this.pnlFiltros.Controls.Add(this.cmbEstado);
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
            // lblEstado
            // 
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(555, 10);
            this.lblEstado.Text = "Estado";
            this.lblEstado.TabIndex = 6;
            // 
            // cmbEstado
            // 
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Location = new System.Drawing.Point(610, 8);
            this.cmbEstado.Size = new System.Drawing.Size(220, 21);
            this.cmbEstado.TabIndex = 7;
            this.cmbEstado.SelectedIndexChanged += new System.EventHandler(this.cmbEstado_SelectedIndexChanged);
            // 
            // lblBuscar
            // 
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(0, 52);
            this.lblBuscar.Text = "Buscar";
            this.lblBuscar.TabIndex = 8;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Location = new System.Drawing.Point(55, 50);
            this.txtBuscar.Size = new System.Drawing.Size(480, 20);
            this.txtBuscar.TabIndex = 9;
            this.txtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyDown);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new System.Drawing.Point(610, 45);
            this.btnBuscar.Size = new System.Drawing.Size(100, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.TabIndex = 10;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(720, 45);
            this.btnLimpiar.Size = new System.Drawing.Size(100, 28);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseSelectable = true;
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Location = new System.Drawing.Point(840, 45);
            this.btnExportar.Size = new System.Drawing.Size(165, 28);
            this.btnExportar.Text = "Exportar a Excel";
            this.btnExportar.UseSelectable = true;
            this.btnExportar.TabIndex = 12;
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
            this.lblResumen.Text = "0 rechazos";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.TabIndex = 1;
            this.grid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grid_CellFormatting);
            // 
            // RptSeguimientoTratamientoControl
            // 
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlFiltros);
            this.Name = "RptSeguimientoTratamientoControl";
            this.Size = new System.Drawing.Size(1060, 544);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
