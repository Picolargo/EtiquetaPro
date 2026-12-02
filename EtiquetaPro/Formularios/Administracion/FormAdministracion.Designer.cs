namespace EtiquetaPro.Formularios.Administracion
{
    partial class FormAdministracion
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroTabControl tabControl;
        private MetroFramework.Controls.MetroTabPage tabCalidades;
        private MetroFramework.Controls.MetroTabPage tabMotivos;

        private MetroFramework.Controls.MetroGrid gridCalidades;
        private MetroFramework.Controls.MetroButton btnAddCalidad;
        private MetroFramework.Controls.MetroButton btnToggleCalidad;

        private MetroFramework.Controls.MetroGrid gridMotivosDevolucion;
        private MetroFramework.Controls.MetroGrid gridMotivosReimpresion;
        private MetroFramework.Controls.MetroLabel lblTituloDevolucion;
        private MetroFramework.Controls.MetroLabel lblTituloReimpresion;
        // Declaración de variables arriba:
        private MetroFramework.Controls.MetroButton btnAddDevolucion;
        private MetroFramework.Controls.MetroButton btnAddReimpresion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new MetroFramework.Controls.MetroTabControl();
            this.tabCalidades = new MetroFramework.Controls.MetroTabPage();
            this.gridCalidades = new MetroFramework.Controls.MetroGrid();
            this.btnToggleCalidad = new MetroFramework.Controls.MetroButton();
            this.btnAddCalidad = new MetroFramework.Controls.MetroButton();
            this.tabMotivos = new MetroFramework.Controls.MetroTabPage();
            this.btnAddDevolucion = new MetroFramework.Controls.MetroButton();
            this.btnAddReimpresion = new MetroFramework.Controls.MetroButton();
            this.gridMotivosReimpresion = new MetroFramework.Controls.MetroGrid();
            this.lblTituloReimpresion = new MetroFramework.Controls.MetroLabel();
            this.gridMotivosDevolucion = new MetroFramework.Controls.MetroGrid();
            this.lblTituloDevolucion = new MetroFramework.Controls.MetroLabel();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btn_delete_clave = new MetroFramework.Controls.MetroButton();
            this.btn_agregar_clave = new MetroFramework.Controls.MetroButton();
            this.grid_claves_desh = new MetroFramework.Controls.MetroGrid();
            this.lbl_titulo_claves = new MetroFramework.Controls.MetroLabel();
            this.Tabusuarios = new MetroFramework.Controls.MetroTabPage();
            this.tabControl.SuspendLayout();
            this.tabCalidades.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCalidades)).BeginInit();
            this.tabMotivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosReimpresion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosDevolucion)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_claves_desh)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabCalidades);
            this.tabControl.Controls.Add(this.tabMotivos);
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.Tabusuarios);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(20, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 3;
            this.tabControl.Size = new System.Drawing.Size(860, 520);
            this.tabControl.TabIndex = 0;
            this.tabControl.UseSelectable = true;
            // 
            // tabCalidades
            // 
            this.tabCalidades.Controls.Add(this.gridCalidades);
            this.tabCalidades.Controls.Add(this.btnToggleCalidad);
            this.tabCalidades.Controls.Add(this.btnAddCalidad);
            this.tabCalidades.HorizontalScrollbarBarColor = true;
            this.tabCalidades.HorizontalScrollbarHighlightOnWheel = false;
            this.tabCalidades.HorizontalScrollbarSize = 10;
            this.tabCalidades.Location = new System.Drawing.Point(4, 38);
            this.tabCalidades.Name = "tabCalidades";
            this.tabCalidades.Size = new System.Drawing.Size(852, 478);
            this.tabCalidades.TabIndex = 0;
            this.tabCalidades.Text = "Calidades";
            this.tabCalidades.VerticalScrollbarBarColor = true;
            this.tabCalidades.VerticalScrollbarHighlightOnWheel = false;
            this.tabCalidades.VerticalScrollbarSize = 10;
            // 
            // gridCalidades
            // 
            this.gridCalidades.AllowUserToAddRows = false;
            this.gridCalidades.AllowUserToDeleteRows = false;
            this.gridCalidades.AllowUserToResizeRows = false;
            this.gridCalidades.BackgroundColor = System.Drawing.Color.White;
            this.gridCalidades.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridCalidades.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridCalidades.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCalidades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridCalidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridCalidades.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridCalidades.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridCalidades.EnableHeadersVisualStyles = false;
            this.gridCalidades.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCalidades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridCalidades.Location = new System.Drawing.Point(0, 50);
            this.gridCalidades.Name = "gridCalidades";
            this.gridCalidades.ReadOnly = true;
            this.gridCalidades.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCalidades.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridCalidades.RowHeadersVisible = false;
            this.gridCalidades.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridCalidades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCalidades.Size = new System.Drawing.Size(852, 428);
            this.gridCalidades.TabIndex = 0;
            this.gridCalidades.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCalidades_CellDoubleClick);
            // 
            // btnToggleCalidad
            // 
            this.btnToggleCalidad.Location = new System.Drawing.Point(140, 10);
            this.btnToggleCalidad.Name = "btnToggleCalidad";
            this.btnToggleCalidad.Size = new System.Drawing.Size(120, 30);
            this.btnToggleCalidad.TabIndex = 2;
            this.btnToggleCalidad.Text = "Activar/Desactivar";
            this.btnToggleCalidad.UseSelectable = true;
            this.btnToggleCalidad.Click += new System.EventHandler(this.btnToggleCalidad_Click);
            // 
            // btnAddCalidad
            // 
            this.btnAddCalidad.Location = new System.Drawing.Point(10, 10);
            this.btnAddCalidad.Name = "btnAddCalidad";
            this.btnAddCalidad.Size = new System.Drawing.Size(120, 30);
            this.btnAddCalidad.TabIndex = 1;
            this.btnAddCalidad.Text = "+ Agregar Calidad";
            this.btnAddCalidad.UseSelectable = true;
            this.btnAddCalidad.Click += new System.EventHandler(this.btnAddCalidad_Click);
            // 
            // tabMotivos
            // 
            this.tabMotivos.Controls.Add(this.btnAddDevolucion);
            this.tabMotivos.Controls.Add(this.btnAddReimpresion);
            this.tabMotivos.Controls.Add(this.gridMotivosReimpresion);
            this.tabMotivos.Controls.Add(this.lblTituloReimpresion);
            this.tabMotivos.Controls.Add(this.gridMotivosDevolucion);
            this.tabMotivos.Controls.Add(this.lblTituloDevolucion);
            this.tabMotivos.HorizontalScrollbarBarColor = true;
            this.tabMotivos.HorizontalScrollbarHighlightOnWheel = false;
            this.tabMotivos.HorizontalScrollbarSize = 10;
            this.tabMotivos.Location = new System.Drawing.Point(4, 38);
            this.tabMotivos.Name = "tabMotivos";
            this.tabMotivos.Size = new System.Drawing.Size(852, 478);
            this.tabMotivos.TabIndex = 1;
            this.tabMotivos.Text = "Motivos de Devolución / Reimpresión";
            this.tabMotivos.VerticalScrollbarBarColor = true;
            this.tabMotivos.VerticalScrollbarHighlightOnWheel = false;
            this.tabMotivos.VerticalScrollbarSize = 10;
            // 
            // btnAddDevolucion
            // 
            this.btnAddDevolucion.Location = new System.Drawing.Point(500, 10);
            this.btnAddDevolucion.Name = "btnAddDevolucion";
            this.btnAddDevolucion.Size = new System.Drawing.Size(150, 25);
            this.btnAddDevolucion.TabIndex = 2;
            this.btnAddDevolucion.Text = "+ Agregar Devolución";
            this.btnAddDevolucion.UseSelectable = true;
            this.btnAddDevolucion.Click += new System.EventHandler(this.btnAddDevolucion_Click);
            // 
            // btnAddReimpresion
            // 
            this.btnAddReimpresion.Location = new System.Drawing.Point(500, 240);
            this.btnAddReimpresion.Name = "btnAddReimpresion";
            this.btnAddReimpresion.Size = new System.Drawing.Size(150, 25);
            this.btnAddReimpresion.TabIndex = 3;
            this.btnAddReimpresion.Text = "+ Agregar Reimpresión";
            this.btnAddReimpresion.UseSelectable = true;
            this.btnAddReimpresion.Click += new System.EventHandler(this.btnAddReimpresion_Click);
            // 
            // gridMotivosReimpresion
            // 
            this.gridMotivosReimpresion.AllowUserToAddRows = false;
            this.gridMotivosReimpresion.AllowUserToDeleteRows = false;
            this.gridMotivosReimpresion.AllowUserToResizeRows = false;
            this.gridMotivosReimpresion.BackgroundColor = System.Drawing.Color.White;
            this.gridMotivosReimpresion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridMotivosReimpresion.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridMotivosReimpresion.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosReimpresion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridMotivosReimpresion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMotivosReimpresion.DefaultCellStyle = dataGridViewCellStyle5;
            this.gridMotivosReimpresion.EnableHeadersVisualStyles = false;
            this.gridMotivosReimpresion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMotivosReimpresion.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMotivosReimpresion.Location = new System.Drawing.Point(10, 270);
            this.gridMotivosReimpresion.Name = "gridMotivosReimpresion";
            this.gridMotivosReimpresion.ReadOnly = true;
            this.gridMotivosReimpresion.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosReimpresion.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gridMotivosReimpresion.RowHeadersVisible = false;
            this.gridMotivosReimpresion.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridMotivosReimpresion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMotivosReimpresion.Size = new System.Drawing.Size(820, 180);
            this.gridMotivosReimpresion.TabIndex = 5;
            this.gridMotivosReimpresion.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMotivosReimpresion_CellDoubleClick);
            // 
            // lblTituloReimpresion
            // 
            this.lblTituloReimpresion.AutoSize = true;
            this.lblTituloReimpresion.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloReimpresion.Location = new System.Drawing.Point(10, 240);
            this.lblTituloReimpresion.Name = "lblTituloReimpresion";
            this.lblTituloReimpresion.Size = new System.Drawing.Size(259, 19);
            this.lblTituloReimpresion.TabIndex = 4;
            this.lblTituloReimpresion.Text = "Motivos de Reimpresión (Supervisor)";
            // 
            // gridMotivosDevolucion
            // 
            this.gridMotivosDevolucion.AllowUserToAddRows = false;
            this.gridMotivosDevolucion.AllowUserToDeleteRows = false;
            this.gridMotivosDevolucion.AllowUserToResizeRows = false;
            this.gridMotivosDevolucion.BackgroundColor = System.Drawing.Color.White;
            this.gridMotivosDevolucion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridMotivosDevolucion.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridMotivosDevolucion.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosDevolucion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.gridMotivosDevolucion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMotivosDevolucion.DefaultCellStyle = dataGridViewCellStyle8;
            this.gridMotivosDevolucion.EnableHeadersVisualStyles = false;
            this.gridMotivosDevolucion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMotivosDevolucion.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMotivosDevolucion.Location = new System.Drawing.Point(10, 40);
            this.gridMotivosDevolucion.Name = "gridMotivosDevolucion";
            this.gridMotivosDevolucion.ReadOnly = true;
            this.gridMotivosDevolucion.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosDevolucion.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.gridMotivosDevolucion.RowHeadersVisible = false;
            this.gridMotivosDevolucion.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridMotivosDevolucion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMotivosDevolucion.Size = new System.Drawing.Size(820, 180);
            this.gridMotivosDevolucion.TabIndex = 3;
            this.gridMotivosDevolucion.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMotivosDevolucion_CellDoubleClick);
            // 
            // lblTituloDevolucion
            // 
            this.lblTituloDevolucion.AutoSize = true;
            this.lblTituloDevolucion.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTituloDevolucion.Location = new System.Drawing.Point(10, 10);
            this.lblTituloDevolucion.Name = "lblTituloDevolucion";
            this.lblTituloDevolucion.Size = new System.Drawing.Size(235, 19);
            this.lblTituloDevolucion.TabIndex = 2;
            this.lblTituloDevolucion.Text = "Motivos de Devolución (Almacén)";
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.btn_delete_clave);
            this.tabPage1.Controls.Add(this.btn_agregar_clave);
            this.tabPage1.Controls.Add(this.grid_claves_desh);
            this.tabPage1.Controls.Add(this.lbl_titulo_claves);
            this.tabPage1.Location = new System.Drawing.Point(4, 38);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(852, 478);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "CLAVES";
            // 
            // btn_delete_clave
            // 
            this.btn_delete_clave.Location = new System.Drawing.Point(632, 21);
            this.btn_delete_clave.Name = "btn_delete_clave";
            this.btn_delete_clave.Size = new System.Drawing.Size(109, 25);
            this.btn_delete_clave.TabIndex = 7;
            this.btn_delete_clave.Text = "- Borrar Clave";
            this.btn_delete_clave.UseSelectable = true;
            this.btn_delete_clave.Click += new System.EventHandler(this.btn_delete_clave_Click);
            // 
            // btn_agregar_clave
            // 
            this.btn_agregar_clave.Location = new System.Drawing.Point(506, 21);
            this.btn_agregar_clave.Name = "btn_agregar_clave";
            this.btn_agregar_clave.Size = new System.Drawing.Size(110, 25);
            this.btn_agregar_clave.TabIndex = 4;
            this.btn_agregar_clave.Text = "+ Agregar Clave";
            this.btn_agregar_clave.UseSelectable = true;
            this.btn_agregar_clave.Click += new System.EventHandler(this.btn_agregar_clave_Click);
            // 
            // grid_claves_desh
            // 
            this.grid_claves_desh.AllowUserToAddRows = false;
            this.grid_claves_desh.AllowUserToDeleteRows = false;
            this.grid_claves_desh.AllowUserToResizeRows = false;
            this.grid_claves_desh.BackgroundColor = System.Drawing.Color.White;
            this.grid_claves_desh.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid_claves_desh.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.grid_claves_desh.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_claves_desh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.grid_claves_desh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid_claves_desh.DefaultCellStyle = dataGridViewCellStyle11;
            this.grid_claves_desh.EnableHeadersVisualStyles = false;
            this.grid_claves_desh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid_claves_desh.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_claves_desh.Location = new System.Drawing.Point(16, 51);
            this.grid_claves_desh.Name = "grid_claves_desh";
            this.grid_claves_desh.ReadOnly = true;
            this.grid_claves_desh.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_claves_desh.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.grid_claves_desh.RowHeadersVisible = false;
            this.grid_claves_desh.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid_claves_desh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_claves_desh.Size = new System.Drawing.Size(820, 350);
            this.grid_claves_desh.TabIndex = 6;
            this.grid_claves_desh.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_claves_desh_CellDoubleClick);
            // 
            // lbl_titulo_claves
            // 
            this.lbl_titulo_claves.AutoSize = true;
            this.lbl_titulo_claves.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lbl_titulo_claves.Location = new System.Drawing.Point(16, 21);
            this.lbl_titulo_claves.Name = "lbl_titulo_claves";
            this.lbl_titulo_claves.Size = new System.Drawing.Size(354, 19);
            this.lbl_titulo_claves.TabIndex = 5;
            this.lbl_titulo_claves.Text = "CLAVES DE PRODUCTOS MANZANA DESHIDRATADA";
            // 
            // Tabusuarios
            // 
            this.Tabusuarios.HorizontalScrollbarBarColor = true;
            this.Tabusuarios.HorizontalScrollbarHighlightOnWheel = false;
            this.Tabusuarios.HorizontalScrollbarSize = 10;
            this.Tabusuarios.Location = new System.Drawing.Point(4, 38);
            this.Tabusuarios.Name = "Tabusuarios";
            this.Tabusuarios.Size = new System.Drawing.Size(852, 478);
            this.Tabusuarios.TabIndex = 3;
            this.Tabusuarios.Text = "Usuarios";
            this.Tabusuarios.VerticalScrollbarBarColor = true;
            this.Tabusuarios.VerticalScrollbarHighlightOnWheel = false;
            this.Tabusuarios.VerticalScrollbarSize = 10;
            // 
            // FormAdministracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl);
            this.Name = "FormAdministracion";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Administración de Catálogos";
            this.Load += new System.EventHandler(this.FormAdministracion_Load);
            this.tabControl.ResumeLayout(false);
            this.tabCalidades.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridCalidades)).EndInit();
            this.tabMotivos.ResumeLayout(false);
            this.tabMotivos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosReimpresion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosDevolucion)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_claves_desh)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabPage tabPage1;
        private MetroFramework.Controls.MetroButton btn_agregar_clave;
        private MetroFramework.Controls.MetroGrid grid_claves_desh;
        private MetroFramework.Controls.MetroLabel lbl_titulo_claves;
        private MetroFramework.Controls.MetroButton btn_delete_clave;
        private MetroFramework.Controls.MetroTabPage Tabusuarios;
    }
}