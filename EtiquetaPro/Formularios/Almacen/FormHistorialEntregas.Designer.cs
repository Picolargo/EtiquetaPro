namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormHistorialEntregas
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblFiltro;
        private System.Windows.Forms.DateTimePicker dtpFiltro;
        private MetroFramework.Controls.MetroButton btnBuscar;
        private MetroFramework.Controls.MetroGrid gridEntregas;
        private MetroFramework.Controls.MetroButton btnReimprimir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblFiltro = new MetroFramework.Controls.MetroLabel();
            this.dtpFiltro = new System.Windows.Forms.DateTimePicker();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.gridEntregas = new MetroFramework.Controls.MetroGrid();
            this.btnReimprimir = new MetroFramework.Controls.MetroButton();

            this.colIdEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFolio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTurno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlmacen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConfirmada = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.gridEntregas)).BeginInit();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(250, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Historial de Entregas";

            // lblFiltro
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Location = new System.Drawing.Point(20, 100);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(120, 19);
            this.lblFiltro.TabIndex = 1;
            this.lblFiltro.Text = "Filtrar por Fecha:";

            // dtpFiltro
            this.dtpFiltro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltro.Location = new System.Drawing.Point(146, 100);
            this.dtpFiltro.Name = "dtpFiltro";
            this.dtpFiltro.Size = new System.Drawing.Size(120, 20);
            this.dtpFiltro.TabIndex = 2;

            // btnBuscar
            this.btnBuscar.Location = new System.Drawing.Point(280, 98);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 25);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // gridEntregas
            this.gridEntregas.AllowUserToAddRows = false;
            this.gridEntregas.AllowUserToDeleteRows = false;
            this.gridEntregas.AllowUserToResizeRows = false;
            this.gridEntregas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEntregas.BackgroundColor = System.Drawing.Color.White;
            this.gridEntregas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEntregas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEntregas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIdEntrega, this.colFolio, this.colFecha, this.colTurno, this.colAlmacen, this.colTotal, this.colConfirmada});
            this.gridEntregas.Location = new System.Drawing.Point(20, 140);
            this.gridEntregas.MultiSelect = false;
            this.gridEntregas.Name = "gridEntregas";
            this.gridEntregas.ReadOnly = true;
            this.gridEntregas.RowHeadersVisible = false;
            this.gridEntregas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEntregas.Size = new System.Drawing.Size(860, 420);
            this.gridEntregas.TabIndex = 4;

            // colIdEntrega (Oculta)
            this.colIdEntrega.HeaderText = "ID";
            this.colIdEntrega.Name = "colIdEntrega";
            this.colIdEntrega.DataPropertyName = "id_entrega";
            this.colIdEntrega.Visible = false;

            // colFolio
            this.colFolio.HeaderText = "Folio Entrega";
            this.colFolio.Name = "colFolio";
            this.colFolio.DataPropertyName = "entrega_folio";

            // colFecha
            this.colFecha.HeaderText = "Fecha Operativa";
            this.colFecha.Name = "colFecha";
            this.colFecha.DataPropertyName = "fecha_operativa";
            this.colFecha.DefaultCellStyle.Format = "dd/MM/yyyy";

            // colTurno
            this.colTurno.HeaderText = "Turno";
            this.colTurno.Name = "colTurno";
            this.colTurno.DataPropertyName = "turno_nombre";

            // colAlmacen
            this.colAlmacen.HeaderText = "Almacenista";
            this.colAlmacen.Name = "colAlmacen";
            this.colAlmacen.DataPropertyName = "usuario_almacen";

            // colTotal
            this.colTotal.HeaderText = "Etiquetas";
            this.colTotal.Name = "colTotal";
            this.colTotal.DataPropertyName = "total_etiquetas";

            // colConfirmada
            this.colConfirmada.HeaderText = "Confirmada En";
            this.colConfirmada.Name = "colConfirmada";
            this.colConfirmada.DataPropertyName = "confirmada_en";
            this.colConfirmada.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            // btnReimprimir
            this.btnReimprimir.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnReimprimir.Location = new System.Drawing.Point(20, 575);
            this.btnReimprimir.Name = "btnReimprimir";
            this.btnReimprimir.Size = new System.Drawing.Size(200, 40);
            this.btnReimprimir.TabIndex = 5;
            this.btnReimprimir.Text = "Reimprimir Hoja Carta";
            this.btnReimprimir.UseSelectable = true;
            this.btnReimprimir.Click += new System.EventHandler(this.btnReimprimir_Click);

            // FormHistorialEntregas
            this.ClientSize = new System.Drawing.Size(900, 630);
            this.Controls.Add(this.btnReimprimir);
            this.Controls.Add(this.gridEntregas);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dtpFiltro);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormHistorialEntregas";
            this.Text = "EtiquetaPro - Historial de Entregas";
            this.Load += new System.EventHandler(this.FormHistorialEntregas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridEntregas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridViewTextBoxColumn colIdEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFolio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTurno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlmacen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConfirmada;
    }
}