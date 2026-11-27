namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormHistorialEntregas
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblFiltro;
        private System.Windows.Forms.DateTimePicker dtpFiltro_1;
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblFiltro = new MetroFramework.Controls.MetroLabel();
            this.dtpFiltro_1 = new System.Windows.Forms.DateTimePicker();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.gridEntregas = new MetroFramework.Controls.MetroGrid();
            this.colIdEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFolio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTurno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnReimprimir = new MetroFramework.Controls.MetroButton();
            this.dtpFiltro_2 = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntregas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(189, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Historial de Entregas";
            // 
            // lblFiltro
            // 
            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Location = new System.Drawing.Point(20, 100);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(109, 19);
            this.lblFiltro.TabIndex = 1;
            this.lblFiltro.Text = "Filtrar por Fecha:";
            // 
            // dtpFiltro_1
            // 
            this.dtpFiltro_1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltro_1.Location = new System.Drawing.Point(146, 100);
            this.dtpFiltro_1.Name = "dtpFiltro_1";
            this.dtpFiltro_1.Size = new System.Drawing.Size(120, 20);
            this.dtpFiltro_1.TabIndex = 2;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(398, 100);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 25);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // gridEntregas
            // 
            this.gridEntregas.AllowUserToAddRows = false;
            this.gridEntregas.AllowUserToDeleteRows = false;
            this.gridEntregas.AllowUserToResizeRows = false;
            this.gridEntregas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEntregas.BackgroundColor = System.Drawing.Color.White;
            this.gridEntregas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEntregas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridEntregas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntregas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridEntregas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEntregas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIdEntrega,
            this.colFolio,
            this.colFecha,
            this.colTurno,
            this.colTotal});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEntregas.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridEntregas.EnableHeadersVisualStyles = false;
            this.gridEntregas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridEntregas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridEntregas.Location = new System.Drawing.Point(20, 140);
            this.gridEntregas.MultiSelect = false;
            this.gridEntregas.Name = "gridEntregas";
            this.gridEntregas.ReadOnly = true;
            this.gridEntregas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEntregas.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridEntregas.RowHeadersVisible = false;
            this.gridEntregas.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEntregas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEntregas.Size = new System.Drawing.Size(860, 420);
            this.gridEntregas.TabIndex = 4;
            // 
            // colIdEntrega
            // 
            this.colIdEntrega.DataPropertyName = "id_entrega";
            this.colIdEntrega.HeaderText = "ID";
            this.colIdEntrega.Name = "colIdEntrega";
            this.colIdEntrega.ReadOnly = true;
            this.colIdEntrega.Visible = false;
            // 
            // colFolio
            // 
            this.colFolio.DataPropertyName = "entrega_folio";
            this.colFolio.HeaderText = "Folio Entrega";
            this.colFolio.Name = "colFolio";
            this.colFolio.ReadOnly = true;
            // 
            // colFecha
            // 
            this.colFecha.DataPropertyName = "fecha_operativa";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy";
            this.colFecha.DefaultCellStyle = dataGridViewCellStyle2;
            this.colFecha.HeaderText = "Fecha Operativa";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            // 
            // colTurno
            // 
            this.colTurno.DataPropertyName = "turno_nombre";
            this.colTurno.HeaderText = "Turno";
            this.colTurno.Name = "colTurno";
            this.colTurno.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.DataPropertyName = "total_etiquetas";
            this.colTotal.HeaderText = "Etiquetas";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // btnReimprimir
            // 
            this.btnReimprimir.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnReimprimir.Location = new System.Drawing.Point(20, 575);
            this.btnReimprimir.Name = "btnReimprimir";
            this.btnReimprimir.Size = new System.Drawing.Size(200, 40);
            this.btnReimprimir.TabIndex = 5;
            this.btnReimprimir.Text = "Reimprimir Hoja Carta";
            this.btnReimprimir.UseSelectable = true;
            this.btnReimprimir.Click += new System.EventHandler(this.btnReimprimir_Click);
            // 
            // dtpFiltro_2
            // 
            this.dtpFiltro_2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltro_2.Location = new System.Drawing.Point(272, 99);
            this.dtpFiltro_2.Name = "dtpFiltro_2";
            this.dtpFiltro_2.Size = new System.Drawing.Size(120, 20);
            this.dtpFiltro_2.TabIndex = 6;
            // 
            // FormHistorialEntregas
            // 
            this.ClientSize = new System.Drawing.Size(900, 630);
            this.Controls.Add(this.dtpFiltro_2);
            this.Controls.Add(this.btnReimprimir);
            this.Controls.Add(this.gridEntregas);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.dtpFiltro_1);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormHistorialEntregas";
            this.Style = MetroFramework.MetroColorStyle.Orange;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DateTimePicker dtpFiltro_2;
    }
}