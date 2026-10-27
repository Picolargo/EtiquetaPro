namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormTurnosAlmacen
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblInfo;
        private MetroFramework.Controls.MetroGrid gridJornadas;
        private MetroFramework.Controls.MetroButton btnRevisar;
        private MetroFramework.Controls.MetroButton btnActualizar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblInfo = new MetroFramework.Controls.MetroLabel();
            this.gridJornadas = new MetroFramework.Controls.MetroGrid();
            this.btnRevisar = new MetroFramework.Controls.MetroButton();
            this.btnActualizar = new MetroFramework.Controls.MetroButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridJornadas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(260, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Revisión de Almacén — Turnos";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(20, 95);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(100, 19);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Cargando...";
            // 
            // gridJornadas
            // 
            this.gridJornadas.AllowUserToAddRows = false;
            this.gridJornadas.AllowUserToDeleteRows = false;
            this.gridJornadas.AllowUserToResizeRows = false;
            this.gridJornadas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridJornadas.BackgroundColor = System.Drawing.Color.White;
            this.gridJornadas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridJornadas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridJornadas.Location = new System.Drawing.Point(20, 130);
            this.gridJornadas.Name = "gridJornadas";
            this.gridJornadas.ReadOnly = true;
            this.gridJornadas.RowHeadersVisible = false;
            this.gridJornadas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridJornadas.Size = new System.Drawing.Size(860, 400);
            this.gridJornadas.TabIndex = 2;
            // 
            // btnRevisar
            // 
            this.btnRevisar.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnRevisar.Location = new System.Drawing.Point(20, 545);
            this.btnRevisar.Name = "btnRevisar";
            this.btnRevisar.Size = new System.Drawing.Size(160, 40);
            this.btnRevisar.TabIndex = 3;
            this.btnRevisar.Text = "Revisar jornada";
            this.btnRevisar.UseSelectable = true;
            this.btnRevisar.Click += new System.EventHandler(this.btnRevisar_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(190, 545);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(120, 40);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseSelectable = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // FormTurnosAlmacen
            // 
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnRevisar);
            this.Controls.Add(this.gridJornadas);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormTurnosAlmacen";
            this.Text = "EtiquetaPro - Almacén";
            this.Load += new System.EventHandler(this.FormTurnosAlmacen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridJornadas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}