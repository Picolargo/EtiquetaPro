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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.tabControl.SuspendLayout();
            this.tabCalidades.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCalidades)).BeginInit();
            this.tabMotivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosReimpresion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMotivosDevolucion)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabCalidades);
            this.tabControl.Controls.Add(this.tabMotivos);
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(20, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 2;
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
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCalidades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.gridCalidades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridCalidades.DefaultCellStyle = dataGridViewCellStyle11;
            this.gridCalidades.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridCalidades.EnableHeadersVisualStyles = false;
            this.gridCalidades.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridCalidades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridCalidades.Location = new System.Drawing.Point(0, 50);
            this.gridCalidades.Name = "gridCalidades";
            this.gridCalidades.ReadOnly = true;
            this.gridCalidades.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridCalidades.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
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
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosReimpresion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.gridMotivosReimpresion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMotivosReimpresion.DefaultCellStyle = dataGridViewCellStyle14;
            this.gridMotivosReimpresion.EnableHeadersVisualStyles = false;
            this.gridMotivosReimpresion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMotivosReimpresion.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMotivosReimpresion.Location = new System.Drawing.Point(10, 270);
            this.gridMotivosReimpresion.Name = "gridMotivosReimpresion";
            this.gridMotivosReimpresion.ReadOnly = true;
            this.gridMotivosReimpresion.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosReimpresion.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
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
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosDevolucion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.gridMotivosDevolucion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridMotivosDevolucion.DefaultCellStyle = dataGridViewCellStyle17;
            this.gridMotivosDevolucion.EnableHeadersVisualStyles = false;
            this.gridMotivosDevolucion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridMotivosDevolucion.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridMotivosDevolucion.Location = new System.Drawing.Point(10, 40);
            this.gridMotivosDevolucion.Name = "gridMotivosDevolucion";
            this.gridMotivosDevolucion.ReadOnly = true;
            this.gridMotivosDevolucion.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridMotivosDevolucion.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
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
            this.tabPage1.Location = new System.Drawing.Point(4, 38);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(852, 478);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "CLAVES";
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
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabPage tabPage1;
    }
}