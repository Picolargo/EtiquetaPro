namespace EtiquetaPro.Formularios.Calidad
{
    partial class FormTratamientos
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
        private MetroFramework.Controls.MetroLabel lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private MetroFramework.Controls.MetroButton btnBuscar;
        private MetroFramework.Controls.MetroButton btnLimpiar;
        private MetroFramework.Controls.MetroCheckBox chkSinTratamiento;
        private MetroFramework.Controls.MetroCheckBox chkSoloRechazos;
        private MetroFramework.Controls.MetroButton btnTratamiento;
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
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new MetroFramework.Controls.MetroButton();
            this.chkSinTratamiento = new MetroFramework.Controls.MetroCheckBox();
            this.chkSoloRechazos = new MetroFramework.Controls.MetroCheckBox();
            this.btnTratamiento = new MetroFramework.Controls.MetroButton();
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
            this.pnlFiltros.Size = new System.Drawing.Size(1060, 90);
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
            this.pnlFiltros.Controls.Add(this.chkSinTratamiento);
            this.pnlFiltros.Controls.Add(this.chkSoloRechazos);
            this.pnlFiltros.Controls.Add(this.btnTratamiento);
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
            this.lblBuscar.Location = new System.Drawing.Point(555, 10);
            this.lblBuscar.Text = "Buscar";
            this.lblBuscar.TabIndex = 6;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Location = new System.Drawing.Point(610, 8);
            this.txtBuscar.Size = new System.Drawing.Size(250, 20);
            this.txtBuscar.TabIndex = 7;
            this.txtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyDown);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Location = new System.Drawing.Point(875, 6);
            this.btnBuscar.Size = new System.Drawing.Size(80, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.TabIndex = 8;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(960, 6);
            this.btnLimpiar.Size = new System.Drawing.Size(80, 28);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseSelectable = true;
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // chkSinTratamiento
            // 
            this.chkSinTratamiento.Name = "chkSinTratamiento";
            this.chkSinTratamiento.AutoSize = true;
            this.chkSinTratamiento.Location = new System.Drawing.Point(0, 54);
            this.chkSinTratamiento.Text = "Mostrar etiquetas sin tratamiento";
            this.chkSinTratamiento.UseSelectable = true;
            this.chkSinTratamiento.TabIndex = 10;
            this.chkSinTratamiento.CheckedChanged += new System.EventHandler(this.chkFiltro_CheckedChanged);
            // 
            // chkSoloRechazos
            // 
            this.chkSoloRechazos.Name = "chkSoloRechazos";
            this.chkSoloRechazos.AutoSize = true;
            this.chkSoloRechazos.Location = new System.Drawing.Point(290, 54);
            this.chkSoloRechazos.Text = "Solo rechazos";
            this.chkSoloRechazos.UseSelectable = true;
            this.chkSoloRechazos.TabIndex = 11;
            this.chkSoloRechazos.CheckedChanged += new System.EventHandler(this.chkFiltro_CheckedChanged);
            // 
            // btnTratamiento
            // 
            this.btnTratamiento.Name = "btnTratamiento";
            this.btnTratamiento.Location = new System.Drawing.Point(610, 46);
            this.btnTratamiento.Size = new System.Drawing.Size(250, 32);
            this.btnTratamiento.Text = "Capturar / editar tratamiento";
            this.btnTratamiento.UseSelectable = true;
            this.btnTratamiento.TabIndex = 12;
            this.btnTratamiento.Click += new System.EventHandler(this.btnTratamiento_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Location = new System.Drawing.Point(875, 46);
            this.btnExportar.Size = new System.Drawing.Size(165, 32);
            this.btnExportar.Text = "Exportar a Excel";
            this.btnExportar.UseSelectable = true;
            this.btnExportar.TabIndex = 13;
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
            this.lblResumen.Text = "0 etiquetas";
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
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_CellDoubleClick);
            this.grid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grid_CellFormatting);
            // 
            // FormTratamientos
            // 
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlFiltros);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "FormTratamientos";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EtiquetaPro - Tratamiento de rechazos";
            this.Load += new System.EventHandler(this.FormTratamientos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
