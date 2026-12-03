namespace EtiquetaPro.Formularios.Administracion
{
    partial class FormAdministracion
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroTabControl tabControl;
        private MetroFramework.Controls.MetroTabPage tabCalidades;
        private MetroFramework.Controls.MetroTabPage tabMotivos;

        private MetroFramework.Controls.MetroGrid gridCalidades;

        private MetroFramework.Controls.MetroGrid gridMotivosDevolucion;
        private MetroFramework.Controls.MetroGrid gridMotivosReimpresion;
        private MetroFramework.Controls.MetroLabel lblTituloDevolucion;
        private MetroFramework.Controls.MetroLabel lblTituloReimpresion;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle79 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle80 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle81 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle82 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle83 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle84 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle85 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle86 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle87 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle88 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle89 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle90 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle76 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle77 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle78 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new MetroFramework.Controls.MetroTabControl();
            this.tabCalidades = new MetroFramework.Controls.MetroTabPage();
            this.btn_ToggleCalidad = new Sunny.UI.UIButton();
            this.btn_AddCalidad = new Sunny.UI.UIButton();
            this.gridCalidades = new MetroFramework.Controls.MetroGrid();
            this.tabMotivos = new MetroFramework.Controls.MetroTabPage();
            this.btn_AddReimpresion = new Sunny.UI.UIButton();
            this.btn_AddDevolucion = new Sunny.UI.UIButton();
            this.gridMotivosReimpresion = new MetroFramework.Controls.MetroGrid();
            this.lblTituloReimpresion = new MetroFramework.Controls.MetroLabel();
            this.gridMotivosDevolucion = new MetroFramework.Controls.MetroGrid();
            this.lblTituloDevolucion = new MetroFramework.Controls.MetroLabel();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btndelete_clave = new Sunny.UI.UIButton();
            this.btnagregar_clave = new Sunny.UI.UIButton();
            this.lbl_titulo_claves = new MetroFramework.Controls.MetroLabel();
            this.grid_claves_desh = new MetroFramework.Controls.MetroGrid();
            this.Tabusuarios = new MetroFramework.Controls.MetroTabPage();
            this.gridUsuarios = new MetroFramework.Controls.MetroGrid();
            this.chkSoloActivos = new MetroFramework.Controls.MetroCheckBox();
            this.txtBuscarUsuario = new MetroFramework.Controls.MetroTextBox();
            this.lblBuscarUsuario = new MetroFramework.Controls.MetroLabel();
            this.btn_NuevoUsuario = new Sunny.UI.UIButton();
            this.btn_EditarUsuario = new Sunny.UI.UIButton();
            this.btn_PasswordUsuario = new Sunny.UI.UIButton();
            this.btn_ActivarUsuario = new Sunny.UI.UIButton();
            this.btn_EliminarUsuario = new Sunny.UI.UIButton();
            this.lblCompartidos = new MetroFramework.Controls.MetroLabel();
            this.tabControl.SuspendLayout();
            this.tabCalidades.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCalidades)).BeginInit();
            this.tabMotivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosReimpresion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosDevolucion)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_claves_desh)).BeginInit();
            this.Tabusuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsuarios)).BeginInit();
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
            this.tabControl.Size = new System.Drawing.Size(1169, 727);
            this.tabControl.TabIndex = 0;
            this.tabControl.UseSelectable = true;
            // 
            // tabCalidades
            // 
            this.tabCalidades.Controls.Add(this.btn_ToggleCalidad);
            this.tabCalidades.Controls.Add(this.btn_AddCalidad);
            this.tabCalidades.Controls.Add(this.gridCalidades);
            this.tabCalidades.HorizontalScrollbarBarColor = true;
            this.tabCalidades.HorizontalScrollbarHighlightOnWheel = false;
            this.tabCalidades.HorizontalScrollbarSize = 10;
            this.tabCalidades.Location = new System.Drawing.Point(4, 38);
            this.tabCalidades.Name = "tabCalidades";
            this.tabCalidades.Size = new System.Drawing.Size(1161, 685);
            this.tabCalidades.TabIndex = 0;
            this.tabCalidades.Text = "Calidades";
            this.tabCalidades.VerticalScrollbarBarColor = true;
            this.tabCalidades.VerticalScrollbarHighlightOnWheel = false;
            this.tabCalidades.VerticalScrollbarSize = 10;
            // 
            // btn_ToggleCalidad
            // 
            this.btn_ToggleCalidad.BackColor = System.Drawing.Color.White;
            this.btn_ToggleCalidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ToggleCalidad.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_ToggleCalidad.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_ToggleCalidad.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_ToggleCalidad.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_ToggleCalidad.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_ToggleCalidad.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_ToggleCalidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ToggleCalidad.Location = new System.Drawing.Point(146, 14);
            this.btn_ToggleCalidad.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ToggleCalidad.Name = "btn_ToggleCalidad";
            this.btn_ToggleCalidad.Radius = 0;
            this.btn_ToggleCalidad.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ToggleCalidad.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ToggleCalidad.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ToggleCalidad.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ToggleCalidad.Size = new System.Drawing.Size(144, 30);
            this.btn_ToggleCalidad.TabIndex = 28;
            this.btn_ToggleCalidad.Text = "Activar/Desactivar";
            this.btn_ToggleCalidad.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ToggleCalidad.Click += new System.EventHandler(this.btn_ToggleCalidad_Click);
            // 
            // btn_AddCalidad
            // 
            this.btn_AddCalidad.BackColor = System.Drawing.Color.White;
            this.btn_AddCalidad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddCalidad.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_AddCalidad.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_AddCalidad.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_AddCalidad.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_AddCalidad.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_AddCalidad.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_AddCalidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AddCalidad.Location = new System.Drawing.Point(-4, 14);
            this.btn_AddCalidad.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_AddCalidad.Name = "btn_AddCalidad";
            this.btn_AddCalidad.Radius = 0;
            this.btn_AddCalidad.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddCalidad.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddCalidad.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddCalidad.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddCalidad.Size = new System.Drawing.Size(144, 30);
            this.btn_AddCalidad.TabIndex = 27;
            this.btn_AddCalidad.Text = "+ Agregar Calidad";
            this.btn_AddCalidad.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AddCalidad.Click += new System.EventHandler(this.btn_AddCalidad_Click);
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
            dataGridViewCellStyle79.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle79.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle79.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle79.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle79.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle79.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle79.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCalidades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle79;
            this.gridCalidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle80.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle80.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle80.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle80.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle80.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle80.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle80.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridCalidades.DefaultCellStyle = dataGridViewCellStyle80;
            this.gridCalidades.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridCalidades.EnableHeadersVisualStyles = false;
            this.gridCalidades.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCalidades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridCalidades.Location = new System.Drawing.Point(0, 257);
            this.gridCalidades.Name = "gridCalidades";
            this.gridCalidades.ReadOnly = true;
            this.gridCalidades.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle81.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle81.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle81.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle81.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle81.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle81.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle81.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCalidades.RowHeadersDefaultCellStyle = dataGridViewCellStyle81;
            this.gridCalidades.RowHeadersVisible = false;
            this.gridCalidades.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridCalidades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCalidades.Size = new System.Drawing.Size(1161, 428);
            this.gridCalidades.TabIndex = 0;
            this.gridCalidades.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridCalidades_CellDoubleClick);
            // 
            // tabMotivos
            // 
            this.tabMotivos.Controls.Add(this.btn_AddReimpresion);
            this.tabMotivos.Controls.Add(this.btn_AddDevolucion);
            this.tabMotivos.Controls.Add(this.gridMotivosReimpresion);
            this.tabMotivos.Controls.Add(this.lblTituloReimpresion);
            this.tabMotivos.Controls.Add(this.gridMotivosDevolucion);
            this.tabMotivos.Controls.Add(this.lblTituloDevolucion);
            this.tabMotivos.HorizontalScrollbarBarColor = true;
            this.tabMotivos.HorizontalScrollbarHighlightOnWheel = false;
            this.tabMotivos.HorizontalScrollbarSize = 10;
            this.tabMotivos.Location = new System.Drawing.Point(4, 38);
            this.tabMotivos.Name = "tabMotivos";
            this.tabMotivos.Size = new System.Drawing.Size(1161, 685);
            this.tabMotivos.TabIndex = 1;
            this.tabMotivos.Text = "Motivos de Devolución / Reimpresión";
            this.tabMotivos.VerticalScrollbarBarColor = true;
            this.tabMotivos.VerticalScrollbarHighlightOnWheel = false;
            this.tabMotivos.VerticalScrollbarSize = 10;
            // 
            // btn_AddReimpresion
            // 
            this.btn_AddReimpresion.BackColor = System.Drawing.Color.White;
            this.btn_AddReimpresion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddReimpresion.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_AddReimpresion.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_AddReimpresion.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_AddReimpresion.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_AddReimpresion.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_AddReimpresion.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_AddReimpresion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AddReimpresion.Location = new System.Drawing.Point(500, 240);
            this.btn_AddReimpresion.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_AddReimpresion.Name = "btn_AddReimpresion";
            this.btn_AddReimpresion.Radius = 0;
            this.btn_AddReimpresion.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddReimpresion.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddReimpresion.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddReimpresion.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddReimpresion.Size = new System.Drawing.Size(180, 24);
            this.btn_AddReimpresion.TabIndex = 29;
            this.btn_AddReimpresion.Text = "+ Agregar Reimpresión";
            this.btn_AddReimpresion.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AddReimpresion.Click += new System.EventHandler(this.btn_AddReimpresion_Click);
            // 
            // btn_AddDevolucion
            // 
            this.btn_AddDevolucion.BackColor = System.Drawing.Color.White;
            this.btn_AddDevolucion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AddDevolucion.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_AddDevolucion.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_AddDevolucion.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_AddDevolucion.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_AddDevolucion.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_AddDevolucion.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_AddDevolucion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AddDevolucion.Location = new System.Drawing.Point(500, 10);
            this.btn_AddDevolucion.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_AddDevolucion.Name = "btn_AddDevolucion";
            this.btn_AddDevolucion.Radius = 0;
            this.btn_AddDevolucion.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddDevolucion.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddDevolucion.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddDevolucion.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AddDevolucion.Size = new System.Drawing.Size(180, 24);
            this.btn_AddDevolucion.TabIndex = 28;
            this.btn_AddDevolucion.Text = "+ Agregar Devolución";
            this.btn_AddDevolucion.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AddDevolucion.Click += new System.EventHandler(this.btn_AddDevolucion_Click);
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
            dataGridViewCellStyle82.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle82.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle82.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle82.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle82.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle82.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle82.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosReimpresion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle82;
            this.gridMotivosReimpresion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle83.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle83.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle83.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle83.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle83.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle83.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle83.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMotivosReimpresion.DefaultCellStyle = dataGridViewCellStyle83;
            this.gridMotivosReimpresion.EnableHeadersVisualStyles = false;
            this.gridMotivosReimpresion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMotivosReimpresion.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMotivosReimpresion.Location = new System.Drawing.Point(10, 270);
            this.gridMotivosReimpresion.Name = "gridMotivosReimpresion";
            this.gridMotivosReimpresion.ReadOnly = true;
            this.gridMotivosReimpresion.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle84.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle84.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle84.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle84.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle84.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle84.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle84.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosReimpresion.RowHeadersDefaultCellStyle = dataGridViewCellStyle84;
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
            dataGridViewCellStyle85.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle85.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle85.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle85.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle85.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle85.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle85.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosDevolucion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle85;
            this.gridMotivosDevolucion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle86.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle86.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle86.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle86.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle86.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle86.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle86.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMotivosDevolucion.DefaultCellStyle = dataGridViewCellStyle86;
            this.gridMotivosDevolucion.EnableHeadersVisualStyles = false;
            this.gridMotivosDevolucion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMotivosDevolucion.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMotivosDevolucion.Location = new System.Drawing.Point(10, 40);
            this.gridMotivosDevolucion.Name = "gridMotivosDevolucion";
            this.gridMotivosDevolucion.ReadOnly = true;
            this.gridMotivosDevolucion.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle87.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle87.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle87.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle87.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle87.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle87.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle87.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosDevolucion.RowHeadersDefaultCellStyle = dataGridViewCellStyle87;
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
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 38);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1161, 685);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Claves";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btndelete_clave);
            this.panel1.Controls.Add(this.btnagregar_clave);
            this.panel1.Controls.Add(this.lbl_titulo_claves);
            this.panel1.Controls.Add(this.grid_claves_desh);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1161, 685);
            this.panel1.TabIndex = 31;
            // 
            // btndelete_clave
            // 
            this.btndelete_clave.BackColor = System.Drawing.Color.White;
            this.btndelete_clave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btndelete_clave.FillColor = System.Drawing.Color.DarkOrange;
            this.btndelete_clave.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btndelete_clave.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btndelete_clave.FillHoverColor = System.Drawing.Color.Orange;
            this.btndelete_clave.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btndelete_clave.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btndelete_clave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btndelete_clave.Location = new System.Drawing.Point(637, 25);
            this.btndelete_clave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btndelete_clave.Name = "btndelete_clave";
            this.btndelete_clave.Radius = 0;
            this.btndelete_clave.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btndelete_clave.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btndelete_clave.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btndelete_clave.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btndelete_clave.Size = new System.Drawing.Size(126, 24);
            this.btndelete_clave.TabIndex = 30;
            this.btndelete_clave.Text = "- Borrar Clave";
            this.btndelete_clave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btndelete_clave.Click += new System.EventHandler(this.btndelete_clave_Click);
            // 
            // btnagregar_clave
            // 
            this.btnagregar_clave.BackColor = System.Drawing.Color.White;
            this.btnagregar_clave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnagregar_clave.FillColor = System.Drawing.Color.DarkOrange;
            this.btnagregar_clave.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btnagregar_clave.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btnagregar_clave.FillHoverColor = System.Drawing.Color.Orange;
            this.btnagregar_clave.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btnagregar_clave.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btnagregar_clave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnagregar_clave.Location = new System.Drawing.Point(487, 25);
            this.btnagregar_clave.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnagregar_clave.Name = "btnagregar_clave";
            this.btnagregar_clave.Radius = 0;
            this.btnagregar_clave.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btnagregar_clave.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btnagregar_clave.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btnagregar_clave.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btnagregar_clave.Size = new System.Drawing.Size(126, 24);
            this.btnagregar_clave.TabIndex = 29;
            this.btnagregar_clave.Text = "+ Agregar Clave";
            this.btnagregar_clave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnagregar_clave.Click += new System.EventHandler(this.btnagregar_clave_Click);
            // 
            // lbl_titulo_claves
            // 
            this.lbl_titulo_claves.AutoSize = true;
            this.lbl_titulo_claves.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lbl_titulo_claves.Location = new System.Drawing.Point(21, 25);
            this.lbl_titulo_claves.Name = "lbl_titulo_claves";
            this.lbl_titulo_claves.Size = new System.Drawing.Size(354, 19);
            this.lbl_titulo_claves.TabIndex = 5;
            this.lbl_titulo_claves.Text = "CLAVES DE PRODUCTOS MANZANA DESHIDRATADA";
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
            dataGridViewCellStyle88.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle88.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle88.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle88.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle88.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle88.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle88.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_claves_desh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle88;
            this.grid_claves_desh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle89.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle89.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle89.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle89.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle89.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle89.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle89.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid_claves_desh.DefaultCellStyle = dataGridViewCellStyle89;
            this.grid_claves_desh.EnableHeadersVisualStyles = false;
            this.grid_claves_desh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.grid_claves_desh.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.grid_claves_desh.Location = new System.Drawing.Point(21, 55);
            this.grid_claves_desh.Name = "grid_claves_desh";
            this.grid_claves_desh.ReadOnly = true;
            this.grid_claves_desh.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle90.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle90.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle90.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle90.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle90.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle90.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle90.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_claves_desh.RowHeadersDefaultCellStyle = dataGridViewCellStyle90;
            this.grid_claves_desh.RowHeadersVisible = false;
            this.grid_claves_desh.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grid_claves_desh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_claves_desh.Size = new System.Drawing.Size(820, 350);
            this.grid_claves_desh.TabIndex = 6;
            this.grid_claves_desh.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_claves_desh_CellDoubleClick);
            // 
            // Tabusuarios
            // 
            this.Tabusuarios.Controls.Add(this.btn_EliminarUsuario);
            this.Tabusuarios.Controls.Add(this.btn_ActivarUsuario);
            this.Tabusuarios.Controls.Add(this.btn_PasswordUsuario);
            this.Tabusuarios.Controls.Add(this.btn_EditarUsuario);
            this.Tabusuarios.Controls.Add(this.btn_NuevoUsuario);
            this.Tabusuarios.Controls.Add(this.gridUsuarios);
            this.Tabusuarios.Controls.Add(this.lblCompartidos);
            this.Tabusuarios.Controls.Add(this.chkSoloActivos);
            this.Tabusuarios.Controls.Add(this.txtBuscarUsuario);
            this.Tabusuarios.Controls.Add(this.lblBuscarUsuario);
            this.Tabusuarios.HorizontalScrollbarBarColor = true;
            this.Tabusuarios.HorizontalScrollbarHighlightOnWheel = false;
            this.Tabusuarios.HorizontalScrollbarSize = 10;
            this.Tabusuarios.Location = new System.Drawing.Point(4, 38);
            this.Tabusuarios.Name = "Tabusuarios";
            this.Tabusuarios.Size = new System.Drawing.Size(1161, 685);
            this.Tabusuarios.TabIndex = 3;
            this.Tabusuarios.Text = "Usuarios";
            this.Tabusuarios.VerticalScrollbarBarColor = true;
            this.Tabusuarios.VerticalScrollbarHighlightOnWheel = false;
            this.Tabusuarios.VerticalScrollbarSize = 10;
            // 
            // gridUsuarios
            // 
            this.gridUsuarios.AllowUserToAddRows = false;
            this.gridUsuarios.AllowUserToDeleteRows = false;
            this.gridUsuarios.AllowUserToResizeRows = false;
            this.gridUsuarios.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridUsuarios.BackgroundColor = System.Drawing.Color.White;
            this.gridUsuarios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridUsuarios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridUsuarios.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle76.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle76.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle76.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle76.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle76.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle76.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle76.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle76;
            this.gridUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle77.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle77.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle77.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle77.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle77.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle77.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle77.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridUsuarios.DefaultCellStyle = dataGridViewCellStyle77;
            this.gridUsuarios.EnableHeadersVisualStyles = false;
            this.gridUsuarios.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridUsuarios.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridUsuarios.Location = new System.Drawing.Point(16, 104);
            this.gridUsuarios.MultiSelect = false;
            this.gridUsuarios.Name = "gridUsuarios";
            this.gridUsuarios.ReadOnly = true;
            this.gridUsuarios.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle78.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle78.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle78.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle78.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle78.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle78.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle78.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridUsuarios.RowHeadersDefaultCellStyle = dataGridViewCellStyle78;
            this.gridUsuarios.RowHeadersVisible = false;
            this.gridUsuarios.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsuarios.Size = new System.Drawing.Size(820, 360);
            this.gridUsuarios.TabIndex = 9;
            this.gridUsuarios.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridUsuarios_CellDoubleClick);
            this.gridUsuarios.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridUsuarios_CellFormatting);
            this.gridUsuarios.SelectionChanged += new System.EventHandler(this.gridUsuarios_SelectionChanged);
            // 
            // chkSoloActivos
            // 
            this.chkSoloActivos.AutoSize = true;
            this.chkSoloActivos.Location = new System.Drawing.Point(396, 67);
            this.chkSoloActivos.Name = "chkSoloActivos";
            this.chkSoloActivos.Size = new System.Drawing.Size(86, 15);
            this.chkSoloActivos.TabIndex = 7;
            this.chkSoloActivos.Text = "Solo activos";
            this.chkSoloActivos.UseSelectable = true;
            this.chkSoloActivos.CheckedChanged += new System.EventHandler(this.chkSoloActivos_CheckedChanged);
            // 
            // txtBuscarUsuario
            // 
            // 
            // 
            // 
            this.txtBuscarUsuario.CustomButton.Image = null;
            this.txtBuscarUsuario.CustomButton.Location = new System.Drawing.Point(274, 2);
            this.txtBuscarUsuario.CustomButton.Name = "";
            this.txtBuscarUsuario.CustomButton.Size = new System.Drawing.Size(23, 23);
            this.txtBuscarUsuario.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtBuscarUsuario.CustomButton.TabIndex = 1;
            this.txtBuscarUsuario.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtBuscarUsuario.CustomButton.UseSelectable = true;
            this.txtBuscarUsuario.CustomButton.Visible = false;
            this.txtBuscarUsuario.Lines = new string[0];
            this.txtBuscarUsuario.Location = new System.Drawing.Point(76, 62);
            this.txtBuscarUsuario.MaxLength = 32767;
            this.txtBuscarUsuario.Name = "txtBuscarUsuario";
            this.txtBuscarUsuario.PasswordChar = '\0';
            this.txtBuscarUsuario.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtBuscarUsuario.SelectedText = "";
            this.txtBuscarUsuario.SelectionLength = 0;
            this.txtBuscarUsuario.SelectionStart = 0;
            this.txtBuscarUsuario.ShortcutsEnabled = true;
            this.txtBuscarUsuario.Size = new System.Drawing.Size(300, 28);
            this.txtBuscarUsuario.TabIndex = 6;
            this.txtBuscarUsuario.UseSelectable = true;
            this.txtBuscarUsuario.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtBuscarUsuario.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtBuscarUsuario.TextChanged += new System.EventHandler(this.txtBuscarUsuario_TextChanged);
            // 
            // lblBuscarUsuario
            // 
            this.lblBuscarUsuario.AutoSize = true;
            this.lblBuscarUsuario.Location = new System.Drawing.Point(16, 66);
            this.lblBuscarUsuario.Name = "lblBuscarUsuario";
            this.lblBuscarUsuario.Size = new System.Drawing.Size(47, 19);
            this.lblBuscarUsuario.TabIndex = 5;
            this.lblBuscarUsuario.Text = "Buscar";
            // 
            // btn_NuevoUsuario
            // 
            this.btn_NuevoUsuario.BackColor = System.Drawing.Color.White;
            this.btn_NuevoUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_NuevoUsuario.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_NuevoUsuario.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_NuevoUsuario.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_NuevoUsuario.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_NuevoUsuario.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_NuevoUsuario.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_NuevoUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_NuevoUsuario.Location = new System.Drawing.Point(-4, 16);
            this.btn_NuevoUsuario.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_NuevoUsuario.Name = "btn_NuevoUsuario";
            this.btn_NuevoUsuario.Radius = 0;
            this.btn_NuevoUsuario.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_NuevoUsuario.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_NuevoUsuario.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_NuevoUsuario.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_NuevoUsuario.Size = new System.Drawing.Size(126, 30);
            this.btn_NuevoUsuario.TabIndex = 30;
            this.btn_NuevoUsuario.Text = "Nuevo";
            this.btn_NuevoUsuario.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_NuevoUsuario.Click += new System.EventHandler(this.btn_NuevoUsuario_Click);
            // 
            // btn_EditarUsuario
            // 
            this.btn_EditarUsuario.BackColor = System.Drawing.Color.White;
            this.btn_EditarUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_EditarUsuario.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_EditarUsuario.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_EditarUsuario.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_EditarUsuario.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_EditarUsuario.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_EditarUsuario.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_EditarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_EditarUsuario.Location = new System.Drawing.Point(128, 16);
            this.btn_EditarUsuario.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_EditarUsuario.Name = "btn_EditarUsuario";
            this.btn_EditarUsuario.Radius = 0;
            this.btn_EditarUsuario.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarUsuario.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarUsuario.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarUsuario.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarUsuario.Size = new System.Drawing.Size(126, 30);
            this.btn_EditarUsuario.TabIndex = 31;
            this.btn_EditarUsuario.Text = "Editar";
            this.btn_EditarUsuario.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_EditarUsuario.Click += new System.EventHandler(this.btn_EditarUsuario_Click);
            // 
            // btn_PasswordUsuario
            // 
            this.btn_PasswordUsuario.BackColor = System.Drawing.Color.White;
            this.btn_PasswordUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_PasswordUsuario.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_PasswordUsuario.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_PasswordUsuario.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_PasswordUsuario.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_PasswordUsuario.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_PasswordUsuario.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_PasswordUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_PasswordUsuario.Location = new System.Drawing.Point(260, 16);
            this.btn_PasswordUsuario.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_PasswordUsuario.Name = "btn_PasswordUsuario";
            this.btn_PasswordUsuario.Radius = 0;
            this.btn_PasswordUsuario.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_PasswordUsuario.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_PasswordUsuario.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_PasswordUsuario.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_PasswordUsuario.Size = new System.Drawing.Size(160, 30);
            this.btn_PasswordUsuario.TabIndex = 32;
            this.btn_PasswordUsuario.Text = "Cambiar contraseña";
            this.btn_PasswordUsuario.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_PasswordUsuario.Click += new System.EventHandler(this.btn_PasswordUsuario_Click);
            // 
            // btn_ActivarUsuario
            // 
            this.btn_ActivarUsuario.BackColor = System.Drawing.Color.White;
            this.btn_ActivarUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ActivarUsuario.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_ActivarUsuario.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_ActivarUsuario.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_ActivarUsuario.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(65)))), ((int)(((byte)(55)))));
            this.btn_ActivarUsuario.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_ActivarUsuario.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_ActivarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ActivarUsuario.Location = new System.Drawing.Point(449, 16);
            this.btn_ActivarUsuario.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ActivarUsuario.Name = "btn_ActivarUsuario";
            this.btn_ActivarUsuario.Radius = 0;
            this.btn_ActivarUsuario.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_ActivarUsuario.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_ActivarUsuario.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_ActivarUsuario.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_ActivarUsuario.Size = new System.Drawing.Size(130, 30);
            this.btn_ActivarUsuario.TabIndex = 33;
            this.btn_ActivarUsuario.Text = "Desactivar";
            this.btn_ActivarUsuario.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ActivarUsuario.Click += new System.EventHandler(this.btn_ActivarUsuario_Click);
            // 
            // btn_EliminarUsuario
            // 
            this.btn_EliminarUsuario.BackColor = System.Drawing.Color.White;
            this.btn_EliminarUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_EliminarUsuario.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_EliminarUsuario.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_EliminarUsuario.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_EliminarUsuario.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(65)))), ((int)(((byte)(55)))));
            this.btn_EliminarUsuario.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_EliminarUsuario.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_EliminarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_EliminarUsuario.Location = new System.Drawing.Point(585, 16);
            this.btn_EliminarUsuario.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_EliminarUsuario.Name = "btn_EliminarUsuario";
            this.btn_EliminarUsuario.Radius = 0;
            this.btn_EliminarUsuario.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_EliminarUsuario.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_EliminarUsuario.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_EliminarUsuario.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_EliminarUsuario.Size = new System.Drawing.Size(130, 30);
            this.btn_EliminarUsuario.TabIndex = 34;
            this.btn_EliminarUsuario.Text = "Eliminar";
            this.btn_EliminarUsuario.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_EliminarUsuario.Click += new System.EventHandler(this.btn_EliminarUsuario_Click);
            // 
            // lblCompartidos
            // 
            this.lblCompartidos.AutoSize = true;
            this.lblCompartidos.FontSize = MetroFramework.MetroLabelSize.Small;
            this.lblCompartidos.Location = new System.Drawing.Point(510, 68);
            this.lblCompartidos.Name = "lblCompartidos";
            this.lblCompartidos.Size = new System.Drawing.Size(277, 15);
            this.lblCompartidos.TabIndex = 8;
            this.lblCompartidos.Text = "Los usuarios son compartidos con todos los sistemas.";
            // 
            // FormAdministracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1209, 807);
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
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_claves_desh)).EndInit();
            this.Tabusuarios.ResumeLayout(false);
            this.Tabusuarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsuarios)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabPage tabPage1;
        private MetroFramework.Controls.MetroGrid grid_claves_desh;
        private MetroFramework.Controls.MetroLabel lbl_titulo_claves;
        private MetroFramework.Controls.MetroTabPage Tabusuarios;
        private MetroFramework.Controls.MetroLabel lblBuscarUsuario;
        private MetroFramework.Controls.MetroTextBox txtBuscarUsuario;
        private MetroFramework.Controls.MetroCheckBox chkSoloActivos;
        private MetroFramework.Controls.MetroGrid gridUsuarios;
        private Sunny.UI.UIButton btn_AddCalidad;
        private Sunny.UI.UIButton btn_ToggleCalidad;
        private Sunny.UI.UIButton btn_AddDevolucion;
        private Sunny.UI.UIButton btn_AddReimpresion;
        private Sunny.UI.UIButton btnagregar_clave;
        private System.Windows.Forms.Panel panel1;
        private Sunny.UI.UIButton btndelete_clave;
        private Sunny.UI.UIButton btn_NuevoUsuario;
        private Sunny.UI.UIButton btn_EditarUsuario;
        private Sunny.UI.UIButton btn_PasswordUsuario;
        private Sunny.UI.UIButton btn_ActivarUsuario;
        private Sunny.UI.UIButton btn_EliminarUsuario;
        private MetroFramework.Controls.MetroLabel lblCompartidos;
    }
}