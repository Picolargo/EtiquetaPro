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
            this._topPanel = new System.Windows.Forms.Panel();
            this._lblCarga = new MetroFramework.Controls.MetroLabel();
            this._lblFiltro = new MetroFramework.Controls.MetroLabel();
            this._txtFiltro = new MetroFramework.Controls.MetroTextBox();
            this._btnCargar = new MetroFramework.Controls.MetroButton();
            this._grid = new MetroFramework.Controls.MetroGrid();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._topPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _topPanel
            // 
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Height = 84;
            this._topPanel.Name = "_topPanel";
            this._topPanel.Padding = new System.Windows.Forms.Padding(12);
            // 
            // _lblCarga
            // 
            this._lblCarga.AutoSize = false;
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
            this._txtFiltro.Location = new System.Drawing.Point(64, 42);
            this._txtFiltro.Name = "_txtFiltro";
            this._txtFiltro.Size = new System.Drawing.Size(320, 28);
            this._txtFiltro.TabIndex = 2;
            this._txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);
            // 
            // _btnCargar
            // 
            this._btnCargar.Location = new System.Drawing.Point(400, 40);
            this._btnCargar.Name = "_btnCargar";
            this._btnCargar.Size = new System.Drawing.Size(130, 30);
            this._btnCargar.TabIndex = 3;
            this._btnCargar.Text = "Cargar 5000";
            this._btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // _grid
            // 
            this._grid.AllowUserToResizeRows = false;
            this._grid.AutoGenerateColumns = true;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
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
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prototipo M01 — MetroGrid 5000 filas";
            this._topPanel.ResumeLayout(false);
            this._topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}