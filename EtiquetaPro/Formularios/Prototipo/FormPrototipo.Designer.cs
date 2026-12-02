namespace EtiquetaPro.Formularios.Prototipo
{
    partial class FormPrototipo
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroGrid _grid;
        private MetroFramework.Controls.MetroLabel _lblCarga;
        private MetroFramework.Controls.MetroLabel _lblFiltro;
        private MetroFramework.Controls.MetroTextBox _txtFiltro;
        private MetroFramework.Controls.MetroButton _btnCargar;
        private System.Windows.Forms.Panel _topPanel;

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
            this._topPanel = new System.Windows.Forms.Panel();
            this._lblCarga = new MetroFramework.Controls.MetroLabel();
            this._lblFiltro = new MetroFramework.Controls.MetroLabel();
            this._txtFiltro = new MetroFramework.Controls.MetroTextBox();
            this._btnCargar = new MetroFramework.Controls.MetroButton();
            this._grid = new MetroFramework.Controls.MetroGrid();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // _topPanel
            // 
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Location = new System.Drawing.Point(20, 60);
            this._topPanel.Name = "_topPanel";
            this._topPanel.Padding = new System.Windows.Forms.Padding(12);
            this._topPanel.Size = new System.Drawing.Size(1060, 84);
            this._topPanel.TabIndex = 5;
            // 
            // _lblCarga
            // 
            this._lblCarga.Location = new System.Drawing.Point(12, 8);
            this._lblCarga.Name = "_lblCarga";
            this._lblCarga.Size = new System.Drawing.Size(900, 22);
            this._lblCarga.TabIndex = 0;
            this._lblCarga.Text = "Listo. Pulsa «Cargar 5000» o espera a que se cargue solo.";
            // 
            // _lblFiltro
            // 
            this._lblFiltro.AutoSize = true;
            this._lblFiltro.Location = new System.Drawing.Point(12, 46);
            this._lblFiltro.Name = "_lblFiltro";
            this._lblFiltro.Size = new System.Drawing.Size(42, 19);
            this._lblFiltro.TabIndex = 1;
            this._lblFiltro.Text = "Filtro:";
            // 
            // _txtFiltro
            // 
            // 
            // 
            // 
            this._txtFiltro.CustomButton.Image = null;
            this._txtFiltro.CustomButton.Location = new System.Drawing.Point(294, 2);
            this._txtFiltro.CustomButton.Name = "";
            this._txtFiltro.CustomButton.Size = new System.Drawing.Size(23, 23);
            this._txtFiltro.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this._txtFiltro.CustomButton.TabIndex = 1;
            this._txtFiltro.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this._txtFiltro.CustomButton.UseSelectable = true;
            this._txtFiltro.CustomButton.Visible = false;
            this._txtFiltro.Lines = new string[0];
            this._txtFiltro.Location = new System.Drawing.Point(64, 42);
            this._txtFiltro.MaxLength = 32767;
            this._txtFiltro.Name = "_txtFiltro";
            this._txtFiltro.PasswordChar = '\0';
            this._txtFiltro.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this._txtFiltro.SelectedText = "";
            this._txtFiltro.SelectionLength = 0;
            this._txtFiltro.SelectionStart = 0;
            this._txtFiltro.ShortcutsEnabled = true;
            this._txtFiltro.Size = new System.Drawing.Size(320, 28);
            this._txtFiltro.TabIndex = 2;
            this._txtFiltro.UseSelectable = true;
            this._txtFiltro.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this._txtFiltro.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this._txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);
            // 
            // _btnCargar
            // 
            this._btnCargar.Location = new System.Drawing.Point(400, 40);
            this._btnCargar.Name = "_btnCargar";
            this._btnCargar.Size = new System.Drawing.Size(130, 30);
            this._btnCargar.TabIndex = 3;
            this._btnCargar.Text = "Cargar 5000";
            this._btnCargar.UseSelectable = true;
            this._btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // _grid
            // 
            this._grid.AllowUserToResizeRows = false;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle2;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(20, 144);
            this._grid.Name = "_grid";
            this._grid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this._grid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(1060, 486);
            this._grid.TabIndex = 4;
            // 
            // FormPrototipo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._topPanel);
            this.Name = "FormPrototipo";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Prototipo M01 — MetroGrid 5000 filas";
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);

        }
    }
}