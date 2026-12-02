namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormRevisionTurno
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblEncabezado;
        private MetroFramework.Controls.MetroLabel lblContadores;
        private MetroFramework.Controls.MetroGrid gridPendientes;
        private MetroFramework.Controls.MetroButton btnRechazar;
        private MetroFramework.Controls.MetroButton btnConfirmarEntrega;
        private MetroFramework.Controls.MetroButton btnActualizar;
        private System.Windows.Forms.Button btnSeleccionarTodos;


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
            this.lblEncabezado = new MetroFramework.Controls.MetroLabel();
            this.lblContadores = new MetroFramework.Controls.MetroLabel();
            this.gridPendientes = new MetroFramework.Controls.MetroGrid();
            this.chkSeleccionada = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.folio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.op = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cajon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kg = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.humedad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.calidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jefe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coordinador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.motivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRechazar = new MetroFramework.Controls.MetroButton();
            this.btnConfirmarEntrega = new MetroFramework.Controls.MetroButton();
            this.btnActualizar = new MetroFramework.Controls.MetroButton();
            this.btnSeleccionarTodos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridPendientes)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.AutoSize = true;
            this.lblEncabezado.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblEncabezado.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblEncabezado.Location = new System.Drawing.Point(20, 60);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(106, 25);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Jornada ---";
            // 
            // lblContadores
            // 
            this.lblContadores.AutoSize = true;
            this.lblContadores.Location = new System.Drawing.Point(142, 105);
            this.lblContadores.Name = "lblContadores";
            this.lblContadores.Size = new System.Drawing.Size(191, 19);
            this.lblContadores.TabIndex = 1;
            this.lblContadores.Text = "Pendientes: 0 | Seleccionadas: 0";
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
            this.chkSeleccionada,
            this.folio,
            this.lote,
            this.op,
            this.cajon,
            this.kg,
            this.humedad,
            this.calidad,
            this.jefe,
            this.coordinador,
            this.fecha,
            this.motivo});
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
            this.gridPendientes.Size = new System.Drawing.Size(1000, 480);
            this.gridPendientes.TabIndex = 2;
            this.gridPendientes.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridPendientes_CellValueChanged);
            this.gridPendientes.CurrentCellDirtyStateChanged += new System.EventHandler(this.gridPendientes_CurrentCellDirtyStateChanged);
            // 
            // chkSeleccionada
            // 
            this.chkSeleccionada.HeaderText = "OK";
            this.chkSeleccionada.Name = "chkSeleccionada";
            // 
            // folio
            // 
            this.folio.HeaderText = "Folio";
            this.folio.Name = "folio";
            // 
            // lote
            // 
            this.lote.HeaderText = "Lote";
            this.lote.Name = "lote";
            // 
            // op
            // 
            this.op.HeaderText = "OP";
            this.op.Name = "op";
            // 
            // cajon
            // 
            this.cajon.HeaderText = "Cajón";
            this.cajon.Name = "cajon";
            // 
            // kg
            // 
            this.kg.HeaderText = "Kg";
            this.kg.Name = "kg";
            // 
            // humedad
            // 
            this.humedad.HeaderText = "Humedad";
            this.humedad.Name = "humedad";
            // 
            // calidad
            // 
            this.calidad.HeaderText = "Calidad";
            this.calidad.Name = "calidad";
            // 
            // jefe
            // 
            this.jefe.HeaderText = "Jefe Turno";
            this.jefe.Name = "jefe";
            // 
            // coordinador
            // 
            this.coordinador.HeaderText = "Coordinador";
            this.coordinador.Name = "coordinador";
            // 
            // fecha
            // 
            this.fecha.HeaderText = "Capturada";
            this.fecha.Name = "fecha";
            // 
            // motivo
            // 
            this.motivo.HeaderText = "Motivo rechazo";
            this.motivo.Name = "motivo";
            // 
            // btnRechazar
            // 
            this.btnRechazar.Location = new System.Drawing.Point(20, 625);
            this.btnRechazar.Name = "btnRechazar";
            this.btnRechazar.Size = new System.Drawing.Size(140, 40);
            this.btnRechazar.TabIndex = 3;
            this.btnRechazar.Text = "Rechazar etiqueta";
            this.btnRechazar.UseSelectable = true;
            this.btnRechazar.Click += new System.EventHandler(this.btnRechazar_Click);
            // 
            // btnConfirmarEntrega
            // 
            this.btnConfirmarEntrega.Enabled = false;
            this.btnConfirmarEntrega.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnConfirmarEntrega.Location = new System.Drawing.Point(760, 625);
            this.btnConfirmarEntrega.Name = "btnConfirmarEntrega";
            this.btnConfirmarEntrega.Size = new System.Drawing.Size(260, 40);
            this.btnConfirmarEntrega.TabIndex = 4;
            this.btnConfirmarEntrega.Text = "Confirmar entrega e imprimir hoja";
            this.btnConfirmarEntrega.UseSelectable = true;
            this.btnConfirmarEntrega.Click += new System.EventHandler(this.btnConfirmarEntrega_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(170, 625);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(120, 40);
            this.btnActualizar.TabIndex = 5;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseSelectable = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnSeleccionarTodos
            // 
            this.btnSeleccionarTodos.Location = new System.Drawing.Point(20, 94);
            this.btnSeleccionarTodos.Name = "btnSeleccionarTodos";
            this.btnSeleccionarTodos.Size = new System.Drawing.Size(116, 30);
            this.btnSeleccionarTodos.TabIndex = 999;
            this.btnSeleccionarTodos.Text = "Seleccionar todos";
            this.btnSeleccionarTodos.UseVisualStyleBackColor = true;
            this.btnSeleccionarTodos.Click += new System.EventHandler(this.btnSeleccionarTodos_Click);
            // 
            // FormRevisionTurno
            // 
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.Controls.Add(this.btnSeleccionarTodos);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnConfirmarEntrega);
            this.Controls.Add(this.btnRechazar);
            this.Controls.Add(this.gridPendientes);
            this.Controls.Add(this.lblContadores);
            this.Controls.Add(this.lblEncabezado);
            this.Name = "FormRevisionTurno";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Revisión de turno";
            this.Load += new System.EventHandler(this.FormRevisionTurno_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridPendientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSeleccionada;
        private System.Windows.Forms.DataGridViewTextBoxColumn folio;
        private System.Windows.Forms.DataGridViewTextBoxColumn lote;
        private System.Windows.Forms.DataGridViewTextBoxColumn op;
        private System.Windows.Forms.DataGridViewTextBoxColumn cajon;
        private System.Windows.Forms.DataGridViewTextBoxColumn kg;
        private System.Windows.Forms.DataGridViewTextBoxColumn humedad;
        private System.Windows.Forms.DataGridViewTextBoxColumn calidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn jefe;
        private System.Windows.Forms.DataGridViewTextBoxColumn coordinador;
        private System.Windows.Forms.DataGridViewTextBoxColumn fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn motivo;
    }
}