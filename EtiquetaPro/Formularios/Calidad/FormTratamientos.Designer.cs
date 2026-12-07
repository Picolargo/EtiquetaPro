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
        private MetroFramework.Controls.MetroCheckBox chkSinTratamiento;
        private MetroFramework.Controls.MetroCheckBox chkSoloRechazos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTratamientos));
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.btn_Limpiar = new Sunny.UI.UIButton();
            this.btn_Buscar = new Sunny.UI.UIButton();
            this.btn_Tratamiento = new Sunny.UI.UIButton();
            this.btn_Exportar = new Sunny.UI.UIButton();
            this.lblDesde = new MetroFramework.Controls.MetroLabel();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new MetroFramework.Controls.MetroLabel();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblTurno = new MetroFramework.Controls.MetroLabel();
            this.cmbTurno = new System.Windows.Forms.ComboBox();
            this.lblBuscar = new MetroFramework.Controls.MetroLabel();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.chkSinTratamiento = new MetroFramework.Controls.MetroCheckBox();
            this.chkSoloRechazos = new MetroFramework.Controls.MetroCheckBox();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblResumen = new MetroFramework.Controls.MetroLabel();
            this.grid = new MetroFramework.Controls.MetroGrid();
            this.pnlFiltros.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.Transparent;
            this.pnlFiltros.Controls.Add(this.btn_Limpiar);
            this.pnlFiltros.Controls.Add(this.btn_Buscar);
            this.pnlFiltros.Controls.Add(this.btn_Tratamiento);
            this.pnlFiltros.Controls.Add(this.btn_Exportar);
            this.pnlFiltros.Controls.Add(this.lblDesde);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.lblHasta);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.lblTurno);
            this.pnlFiltros.Controls.Add(this.cmbTurno);
            this.pnlFiltros.Controls.Add(this.lblBuscar);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Controls.Add(this.chkSinTratamiento);
            this.pnlFiltros.Controls.Add(this.chkSoloRechazos);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(20, 60);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1060, 90);
            this.pnlFiltros.TabIndex = 0;
            // 
            // btn_Limpiar
            // 
            this.btn_Limpiar.BackColor = System.Drawing.Color.White;
            this.btn_Limpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Limpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Limpiar.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(125)))), ((int)(((byte)(140)))));
            this.btn_Limpiar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Limpiar.Location = new System.Drawing.Point(944, 8);
            this.btn_Limpiar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Limpiar.Name = "btn_Limpiar";
            this.btn_Limpiar.Radius = 0;
            this.btn_Limpiar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.Size = new System.Drawing.Size(72, 28);
            this.btn_Limpiar.TabIndex = 17;
            this.btn_Limpiar.Text = "Limpiar";
            this.btn_Limpiar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Limpiar.Click += new System.EventHandler(this.btn_Limpiar_Click);
            // 
            // btn_Buscar
            // 
            this.btn_Buscar.BackColor = System.Drawing.Color.White;
            this.btn_Buscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Buscar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Buscar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Buscar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Buscar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Buscar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Buscar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Buscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Buscar.Location = new System.Drawing.Point(866, 8);
            this.btn_Buscar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Buscar.Name = "btn_Buscar";
            this.btn_Buscar.Radius = 0;
            this.btn_Buscar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.Size = new System.Drawing.Size(72, 28);
            this.btn_Buscar.TabIndex = 16;
            this.btn_Buscar.Text = "Buscar";
            this.btn_Buscar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Buscar.Click += new System.EventHandler(this.btn_Buscar_Click);
            // 
            // btn_Tratamiento
            // 
            this.btn_Tratamiento.BackColor = System.Drawing.Color.White;
            this.btn_Tratamiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Tratamiento.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Tratamiento.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Tratamiento.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Tratamiento.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Tratamiento.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Tratamiento.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Tratamiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Tratamiento.Location = new System.Drawing.Point(610, 46);
            this.btn_Tratamiento.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Tratamiento.Name = "btn_Tratamiento";
            this.btn_Tratamiento.Radius = 0;
            this.btn_Tratamiento.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Tratamiento.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Tratamiento.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Tratamiento.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Tratamiento.Size = new System.Drawing.Size(250, 32);
            this.btn_Tratamiento.TabIndex = 15;
            this.btn_Tratamiento.Text = "Capturar / editar tratamiento";
            this.btn_Tratamiento.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Tratamiento.Click += new System.EventHandler(this.btn_Tratamiento_Click);
            // 
            // btn_Exportar
            // 
            this.btn_Exportar.BackColor = System.Drawing.Color.White;
            this.btn_Exportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Exportar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btn_Exportar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btn_Exportar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Exportar.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(180)))), ((int)(((byte)(100)))));
            this.btn_Exportar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(115)))), ((int)(((byte)(60)))));
            this.btn_Exportar.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(83)))));
            this.btn_Exportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Exportar.Location = new System.Drawing.Point(910, 46);
            this.btn_Exportar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Exportar.Name = "btn_Exportar";
            this.btn_Exportar.Radius = 0;
            this.btn_Exportar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(115)))), ((int)(((byte)(60)))));
            this.btn_Exportar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(115)))), ((int)(((byte)(60)))));
            this.btn_Exportar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(115)))), ((int)(((byte)(60)))));
            this.btn_Exportar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(115)))), ((int)(((byte)(60)))));
            this.btn_Exportar.Size = new System.Drawing.Size(130, 32);
            this.btn_Exportar.TabIndex = 14;
            this.btn_Exportar.Text = "Exportar a Excel";
            this.btn_Exportar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Exportar.Click += new System.EventHandler(this.btn_Exportar_Click);
            // 
            // lblDesde
            // 
            this.lblDesde.AutoSize = true;
            this.lblDesde.Location = new System.Drawing.Point(0, 10);
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.Size = new System.Drawing.Size(45, 19);
            this.lblDesde.TabIndex = 0;
            this.lblDesde.Text = "Desde";
            // 
            // dtpDesde
            // 
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(55, 8);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(115, 20);
            this.dtpDesde.TabIndex = 1;
            // 
            // lblHasta
            // 
            this.lblHasta.AutoSize = true;
            this.lblHasta.Location = new System.Drawing.Point(185, 10);
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.Size = new System.Drawing.Size(41, 19);
            this.lblHasta.TabIndex = 2;
            this.lblHasta.Text = "Hasta";
            // 
            // dtpHasta
            // 
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(235, 8);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(115, 20);
            this.dtpHasta.TabIndex = 3;
            // 
            // lblTurno
            // 
            this.lblTurno.AutoSize = true;
            this.lblTurno.Location = new System.Drawing.Point(365, 10);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Size = new System.Drawing.Size(41, 19);
            this.lblTurno.TabIndex = 4;
            this.lblTurno.Text = "Turno";
            // 
            // cmbTurno
            // 
            this.cmbTurno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTurno.Location = new System.Drawing.Point(415, 8);
            this.cmbTurno.Name = "cmbTurno";
            this.cmbTurno.Size = new System.Drawing.Size(120, 21);
            this.cmbTurno.TabIndex = 5;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(555, 10);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(47, 19);
            this.lblBuscar.TabIndex = 6;
            this.lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(610, 8);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(250, 20);
            this.txtBuscar.TabIndex = 7;
            this.txtBuscar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscar_KeyDown);
            // 
            // chkSinTratamiento
            // 
            this.chkSinTratamiento.AutoSize = true;
            this.chkSinTratamiento.Location = new System.Drawing.Point(0, 54);
            this.chkSinTratamiento.Name = "chkSinTratamiento";
            this.chkSinTratamiento.Size = new System.Drawing.Size(198, 15);
            this.chkSinTratamiento.TabIndex = 10;
            this.chkSinTratamiento.Text = "Mostrar etiquetas sin tratamiento";
            this.chkSinTratamiento.UseSelectable = true;
            this.chkSinTratamiento.CheckedChanged += new System.EventHandler(this.chkFiltro_CheckedChanged);
            // 
            // chkSoloRechazos
            // 
            this.chkSoloRechazos.AutoSize = true;
            this.chkSoloRechazos.Location = new System.Drawing.Point(290, 54);
            this.chkSoloRechazos.Name = "chkSoloRechazos";
            this.chkSoloRechazos.Size = new System.Drawing.Size(95, 15);
            this.chkSoloRechazos.TabIndex = 11;
            this.chkSoloRechazos.Text = "Solo rechazos";
            this.chkSoloRechazos.UseSelectable = true;
            this.chkSoloRechazos.CheckedChanged += new System.EventHandler(this.chkFiltro_CheckedChanged);
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.Transparent;
            this.pnlResumen.Controls.Add(this.lblResumen);
            this.pnlResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumen.Location = new System.Drawing.Point(20, 600);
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
            this.lblResumen.Size = new System.Drawing.Size(82, 19);
            this.lblResumen.TabIndex = 0;
            this.lblResumen.Text = "0 etiquetas";
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid.Location = new System.Drawing.Point(20, 150);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1060, 450);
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
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "FormTratamientos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Tratamiento de rechazos";
            this.Load += new System.EventHandler(this.FormTratamientos_Load);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);

        }

        private Sunny.UI.UIButton btn_Exportar;
        private Sunny.UI.UIButton btn_Tratamiento;
        private Sunny.UI.UIButton btn_Buscar;
        private Sunny.UI.UIButton btn_Limpiar;
    }
}
