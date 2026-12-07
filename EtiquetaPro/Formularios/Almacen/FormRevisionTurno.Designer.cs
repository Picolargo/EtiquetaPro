namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormRevisionTurno
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblEncabezado;
        private MetroFramework.Controls.MetroLabel lblContadores;
        private MetroFramework.Controls.MetroGrid gridPendientes;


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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRevisionTurno));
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
            this.btn_SeleccionarTodos = new Sunny.UI.UIButton();
            this.btn_Rechazar = new Sunny.UI.UIButton();
            this.btn_Actualizar = new Sunny.UI.UIButton();
            this.btn_ConfirmarEntrega = new Sunny.UI.UIButton();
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
            this.lblContadores.Location = new System.Drawing.Point(170, 105);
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
            // btn_SeleccionarTodos
            // 
            this.btn_SeleccionarTodos.BackColor = System.Drawing.Color.White;
            this.btn_SeleccionarTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_SeleccionarTodos.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_SeleccionarTodos.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_SeleccionarTodos.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_SeleccionarTodos.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_SeleccionarTodos.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_SeleccionarTodos.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_SeleccionarTodos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_SeleccionarTodos.Location = new System.Drawing.Point(20, 89);
            this.btn_SeleccionarTodos.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_SeleccionarTodos.Name = "btn_SeleccionarTodos";
            this.btn_SeleccionarTodos.Radius = 0;
            this.btn_SeleccionarTodos.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_SeleccionarTodos.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_SeleccionarTodos.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_SeleccionarTodos.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_SeleccionarTodos.Size = new System.Drawing.Size(137, 35);
            this.btn_SeleccionarTodos.TabIndex = 1000;
            this.btn_SeleccionarTodos.Text = "Seleccionar todos";
            this.btn_SeleccionarTodos.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_SeleccionarTodos.Click += new System.EventHandler(this.btn_SeleccionarTodos_Click);
            // 
            // btn_Rechazar
            // 
            this.btn_Rechazar.BackColor = System.Drawing.Color.White;
            this.btn_Rechazar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Rechazar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Rechazar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Rechazar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Rechazar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Rechazar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Rechazar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Rechazar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Rechazar.Location = new System.Drawing.Point(20, 625);
            this.btn_Rechazar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Rechazar.Name = "btn_Rechazar";
            this.btn_Rechazar.Radius = 0;
            this.btn_Rechazar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Rechazar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Rechazar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Rechazar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Rechazar.Size = new System.Drawing.Size(147, 35);
            this.btn_Rechazar.TabIndex = 1001;
            this.btn_Rechazar.Text = "Rechazar etiqueta";
            this.btn_Rechazar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Rechazar.Click += new System.EventHandler(this.btn_Rechazar_Click);
            // 
            // btn_Actualizar
            // 
            this.btn_Actualizar.BackColor = System.Drawing.Color.White;
            this.btn_Actualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Actualizar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Actualizar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Actualizar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Actualizar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Actualizar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Actualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Actualizar.Location = new System.Drawing.Point(173, 625);
            this.btn_Actualizar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Actualizar.Name = "btn_Actualizar";
            this.btn_Actualizar.Radius = 0;
            this.btn_Actualizar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.Size = new System.Drawing.Size(147, 35);
            this.btn_Actualizar.TabIndex = 1002;
            this.btn_Actualizar.Text = "Actualizar";
            this.btn_Actualizar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Actualizar.Click += new System.EventHandler(this.btn_Actualizar_Click);
            // 
            // btn_ConfirmarEntrega
            // 
            this.btn_ConfirmarEntrega.BackColor = System.Drawing.Color.White;
            this.btn_ConfirmarEntrega.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ConfirmarEntrega.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_ConfirmarEntrega.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_ConfirmarEntrega.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_ConfirmarEntrega.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_ConfirmarEntrega.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_ConfirmarEntrega.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_ConfirmarEntrega.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ConfirmarEntrega.Location = new System.Drawing.Point(848, 625);
            this.btn_ConfirmarEntrega.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ConfirmarEntrega.Name = "btn_ConfirmarEntrega";
            this.btn_ConfirmarEntrega.Radius = 0;
            this.btn_ConfirmarEntrega.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ConfirmarEntrega.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ConfirmarEntrega.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ConfirmarEntrega.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ConfirmarEntrega.Size = new System.Drawing.Size(172, 35);
            this.btn_ConfirmarEntrega.TabIndex = 1003;
            this.btn_ConfirmarEntrega.Text = "Confirmar entrega";
            this.btn_ConfirmarEntrega.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ConfirmarEntrega.Click += new System.EventHandler(this.btn_ConfirmarEntrega_Click);
            // 
            // FormRevisionTurno
            // 
            this.ClientSize = new System.Drawing.Size(1040, 680);
            this.Controls.Add(this.btn_ConfirmarEntrega);
            this.Controls.Add(this.btn_Actualizar);
            this.Controls.Add(this.btn_Rechazar);
            this.Controls.Add(this.btn_SeleccionarTodos);
            this.Controls.Add(this.gridPendientes);
            this.Controls.Add(this.lblContadores);
            this.Controls.Add(this.lblEncabezado);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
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
        private Sunny.UI.UIButton btn_SeleccionarTodos;
        private Sunny.UI.UIButton btn_Rechazar;
        private Sunny.UI.UIButton btn_Actualizar;
        private Sunny.UI.UIButton btn_ConfirmarEntrega;
    }
}