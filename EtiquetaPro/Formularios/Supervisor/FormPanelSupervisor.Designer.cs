namespace EtiquetaPro.Formularios.Supervisor
{
    partial class FormPanelSupervisor
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblInfo;
        private MetroFramework.Controls.MetroGrid gridPendientes;
        private MetroFramework.Controls.MetroButton btnCorregir;
        private MetroFramework.Controls.MetroButton btnActualizar;

        // Columnas del Grid
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdEtiqueta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVersion;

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
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblInfo = new MetroFramework.Controls.MetroLabel();
            this.gridPendientes = new MetroFramework.Controls.MetroGrid();
            this.id_etiqueta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.version_actual = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFolio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCajon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMotivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetalle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDevueltoPor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCorregir = new MetroFramework.Controls.MetroButton();
            this.btnActualizar = new MetroFramework.Controls.MetroButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridPendientes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(312, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Panel del Supervisor - Correcciones";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(20, 95);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(337, 19);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Etiquetas devueltas por Almacén pendientes de corregir.";
            // 
            // gridPendientes
            // 
            this.gridPendientes.AllowUserToAddRows = false;
            this.gridPendientes.AllowUserToDeleteRows = false;
            this.gridPendientes.AllowUserToResizeRows = false;
            this.gridPendientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPendientes.BackgroundColor = System.Drawing.Color.White;
            this.gridPendientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridPendientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridPendientes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridPendientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridPendientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPendientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id_etiqueta,
            this.version_actual,
            this.colFolio,
            this.colLote,
            this.colOP,
            this.colCajon,
            this.colMotivo,
            this.colDetalle,
            this.colDevueltoPor,
            this.colFecha});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridPendientes.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridPendientes.EnableHeadersVisualStyles = false;
            this.gridPendientes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridPendientes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridPendientes.Location = new System.Drawing.Point(20, 130);
            this.gridPendientes.MultiSelect = false;
            this.gridPendientes.Name = "gridPendientes";
            this.gridPendientes.ReadOnly = true;
            this.gridPendientes.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridPendientes.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridPendientes.RowHeadersVisible = false;
            this.gridPendientes.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridPendientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPendientes.Size = new System.Drawing.Size(960, 450);
            this.gridPendientes.TabIndex = 2;
            // 
            // id_etiqueta
            // 
            this.id_etiqueta.DataPropertyName = "id_etiqueta";
            this.id_etiqueta.HeaderText = "id_etiqueta";
            this.id_etiqueta.Name = "id_etiqueta";
            this.id_etiqueta.ReadOnly = true;
            this.id_etiqueta.Visible = false;
            // 
            // version_actual
            // 
            this.version_actual.DataPropertyName = "version_actual";
            this.version_actual.HeaderText = "version_actual";
            this.version_actual.Name = "version_actual";
            this.version_actual.ReadOnly = true;
            this.version_actual.Visible = false;
            // 
            // colFolio
            // 
            this.colFolio.DataPropertyName = "folio";
            this.colFolio.HeaderText = "Folio";
            this.colFolio.Name = "colFolio";
            this.colFolio.ReadOnly = true;
            // 
            // colLote
            // 
            this.colLote.DataPropertyName = "lote_codigo";
            this.colLote.HeaderText = "Lote";
            this.colLote.Name = "colLote";
            this.colLote.ReadOnly = true;
            // 
            // colOP
            // 
            this.colOP.DataPropertyName = "op_codigo";
            this.colOP.HeaderText = "OP";
            this.colOP.Name = "colOP";
            this.colOP.ReadOnly = true;
            // 
            // colCajon
            // 
            this.colCajon.DataPropertyName = "numero_cajon";
            this.colCajon.HeaderText = "Cajón";
            this.colCajon.Name = "colCajon";
            this.colCajon.ReadOnly = true;
            // 
            // colMotivo
            // 
            this.colMotivo.DataPropertyName = "motivo_nombre";
            this.colMotivo.HeaderText = "Motivo Devolución";
            this.colMotivo.Name = "colMotivo";
            this.colMotivo.ReadOnly = true;
            // 
            // colDetalle
            // 
            this.colDetalle.DataPropertyName = "devolucion_detalle";
            this.colDetalle.HeaderText = "Detalle";
            this.colDetalle.Name = "colDetalle";
            this.colDetalle.ReadOnly = true;
            // 
            // colDevueltoPor
            // 
            this.colDevueltoPor.DataPropertyName = "devuelta_por_nombre";
            this.colDevueltoPor.HeaderText = "Devuelto por";
            this.colDevueltoPor.Name = "colDevueltoPor";
            this.colDevueltoPor.ReadOnly = true;
            // 
            // colFecha
            // 
            this.colFecha.DataPropertyName = "devuelta_en";
            this.colFecha.HeaderText = "Fecha Devolución";
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            // 
            // btnCorregir
            // 
            this.btnCorregir.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnCorregir.Location = new System.Drawing.Point(20, 595);
            this.btnCorregir.Name = "btnCorregir";
            this.btnCorregir.Size = new System.Drawing.Size(180, 40);
            this.btnCorregir.TabIndex = 3;
            this.btnCorregir.Text = "Corregir y Reimprimir";
            this.btnCorregir.UseSelectable = true;
            this.btnCorregir.Click += new System.EventHandler(this.btnCorregir_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(210, 595);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(120, 40);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseSelectable = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // FormPanelSupervisor
            // 
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnCorregir);
            this.Controls.Add(this.gridPendientes);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormPanelSupervisor";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Panel del Supervisor";
            this.Load += new System.EventHandler(this.FormPanelSupervisor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridPendientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridViewTextBoxColumn id_etiqueta;
        private System.Windows.Forms.DataGridViewTextBoxColumn version_actual;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFolio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCajon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMotivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDevueltoPor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
    }
}