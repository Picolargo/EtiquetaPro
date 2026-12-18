namespace EtiquetaPro.Formularios.Supervisor
{
    partial class FormCorreccionEtiqueta
    {
        private System.ComponentModel.IContainer components = null;

        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblFolio;
        private MetroFramework.Controls.MetroLabel lblMotivoDevuelto;

        private MetroFramework.Controls.MetroLabel lblLote;
        private MetroFramework.Controls.MetroTextBox txtLote;
        private MetroFramework.Controls.MetroLabel lblOp;
        private MetroFramework.Controls.MetroComboBox cmbOP;
        private MetroFramework.Controls.MetroLabel lblCajon;
        private System.Windows.Forms.NumericUpDown numCajon;
        private MetroFramework.Controls.MetroLabel lblKg;
        private System.Windows.Forms.NumericUpDown numKg;
        private MetroFramework.Controls.MetroLabel lblHumedad;
        private System.Windows.Forms.NumericUpDown numHumedad;
        private MetroFramework.Controls.MetroLabel lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFechaElaboracion;
        private MetroFramework.Controls.MetroLabel lblJefe;
        private MetroFramework.Controls.MetroComboBox cmbJefeTurno;
        private MetroFramework.Controls.MetroLabel lblCoord;
        private MetroFramework.Controls.MetroComboBox cmbCoordinador;
        private MetroFramework.Controls.MetroLabel lblSupervisor;
        private MetroFramework.Controls.MetroTextBox txtSupervisor;
        private MetroFramework.Controls.MetroLabel lblComentarios;
        private MetroFramework.Controls.MetroTextBox txtComentarios;

        private System.Windows.Forms.GroupBox grpCalidad;
        private MetroFramework.Controls.MetroCheckBox chkVerde;
        private MetroFramework.Controls.MetroCheckBox chkDetector;
        private MetroFramework.Controls.MetroCheckBox chkInsp;
        private MetroFramework.Controls.MetroCheckBox chkFEspec;
        private MetroFramework.Controls.MetroCheckBox chkRechazo;

        private MetroFramework.Controls.MetroLabel lblMotivoCorreccion;
        private MetroFramework.Controls.MetroLabel lblObligatorio;
        private MetroFramework.Controls.MetroTextBox txtMotivoCorreccion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCorreccionEtiqueta));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblFolio = new MetroFramework.Controls.MetroLabel();
            this.lblMotivoDevuelto = new MetroFramework.Controls.MetroLabel();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.txtLote = new MetroFramework.Controls.MetroTextBox();
            this.lblOp = new MetroFramework.Controls.MetroLabel();
            this.cmbOP = new MetroFramework.Controls.MetroComboBox();
            this.lblCajon = new MetroFramework.Controls.MetroLabel();
            this.numCajon = new System.Windows.Forms.NumericUpDown();
            this.lblKg = new MetroFramework.Controls.MetroLabel();
            this.numKg = new System.Windows.Forms.NumericUpDown();
            this.lblHumedad = new MetroFramework.Controls.MetroLabel();
            this.numHumedad = new System.Windows.Forms.NumericUpDown();
            this.lblFecha = new MetroFramework.Controls.MetroLabel();
            this.dtpFechaElaboracion = new System.Windows.Forms.DateTimePicker();
            this.lblJefe = new MetroFramework.Controls.MetroLabel();
            this.cmbJefeTurno = new MetroFramework.Controls.MetroComboBox();
            this.lblCoord = new MetroFramework.Controls.MetroLabel();
            this.cmbCoordinador = new MetroFramework.Controls.MetroComboBox();
            this.lblSupervisor = new MetroFramework.Controls.MetroLabel();
            this.txtSupervisor = new MetroFramework.Controls.MetroTextBox();
            this.lblComentarios = new MetroFramework.Controls.MetroLabel();
            this.txtComentarios = new MetroFramework.Controls.MetroTextBox();
            this.grpCalidad = new System.Windows.Forms.GroupBox();
            this.chkRechazo = new MetroFramework.Controls.MetroCheckBox();
            this.chkFEspec = new MetroFramework.Controls.MetroCheckBox();
            this.chkInsp = new MetroFramework.Controls.MetroCheckBox();
            this.chkDetector = new MetroFramework.Controls.MetroCheckBox();
            this.chkVerde = new MetroFramework.Controls.MetroCheckBox();
            this.lblMotivoCorreccion = new MetroFramework.Controls.MetroLabel();
            this.lblObligatorio = new MetroFramework.Controls.MetroLabel();
            this.txtMotivoCorreccion = new MetroFramework.Controls.MetroTextBox();
            this.btn_Guardar = new Sunny.UI.UIButton();
            this.btn_Cancelar = new Sunny.UI.UIButton();
            this.txtAW = new MetroFramework.Controls.MetroTextBox();
            this.lblAW = new MetroFramework.Controls.MetroLabel();
            this.cmbSemaforo = new MetroFramework.Controls.MetroComboBox();
            this.lblSemaforo = new MetroFramework.Controls.MetroLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numCajon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHumedad)).BeginInit();
            this.grpCalidad.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(205, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Corrección de Etiqueta";
            // 
            // lblFolio
            // 
            this.lblFolio.AutoSize = true;
            this.lblFolio.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblFolio.Location = new System.Drawing.Point(20, 90);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(68, 19);
            this.lblFolio.TabIndex = 1;
            this.lblFolio.Text = "Folio: ---";
            // 
            // lblMotivoDevuelto
            // 
            this.lblMotivoDevuelto.AutoSize = true;
            this.lblMotivoDevuelto.ForeColor = System.Drawing.Color.Red;
            this.lblMotivoDevuelto.Location = new System.Drawing.Point(250, 90);
            this.lblMotivoDevuelto.Name = "lblMotivoDevuelto";
            this.lblMotivoDevuelto.Size = new System.Drawing.Size(142, 19);
            this.lblMotivoDevuelto.TabIndex = 2;
            this.lblMotivoDevuelto.Text = "Motivo devolución: ---";
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(20, 130);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(66, 19);
            this.lblLote.TabIndex = 3;
            this.lblLote.Text = "No. LOTE:";
            // 
            // txtLote
            // 
            // 
            // 
            // 
            this.txtLote.CustomButton.Image = null;
            this.txtLote.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtLote.CustomButton.Name = "";
            this.txtLote.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtLote.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtLote.CustomButton.TabIndex = 1;
            this.txtLote.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtLote.CustomButton.UseSelectable = true;
            this.txtLote.CustomButton.Visible = false;
            this.txtLote.Lines = new string[0];
            this.txtLote.Location = new System.Drawing.Point(120, 130);
            this.txtLote.MaxLength = 32767;
            this.txtLote.Name = "txtLote";
            this.txtLote.PasswordChar = '\0';
            this.txtLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLote.SelectedText = "";
            this.txtLote.SelectionLength = 0;
            this.txtLote.SelectionStart = 0;
            this.txtLote.ShortcutsEnabled = true;
            this.txtLote.Size = new System.Drawing.Size(200, 23);
            this.txtLote.TabIndex = 4;
            this.txtLote.UseSelectable = true;
            this.txtLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblOp
            // 
            this.lblOp.AutoSize = true;
            this.lblOp.Location = new System.Drawing.Point(20, 170);
            this.lblOp.Name = "lblOp";
            this.lblOp.Size = new System.Drawing.Size(56, 19);
            this.lblOp.TabIndex = 5;
            this.lblOp.Text = "No. OP:";
            // 
            // cmbOP
            // 
            this.cmbOP.FormattingEnabled = true;
            this.cmbOP.ItemHeight = 23;
            this.cmbOP.Location = new System.Drawing.Point(120, 170);
            this.cmbOP.Name = "cmbOP";
            this.cmbOP.Size = new System.Drawing.Size(200, 29);
            this.cmbOP.TabIndex = 6;
            this.cmbOP.UseSelectable = true;
            // 
            // lblCajon
            // 
            this.lblCajon.AutoSize = true;
            this.lblCajon.Location = new System.Drawing.Point(20, 210);
            this.lblCajon.Name = "lblCajon";
            this.lblCajon.Size = new System.Drawing.Size(82, 19);
            this.lblCajon.TabIndex = 7;
            this.lblCajon.Text = "No. CAJÓN:";
            // 
            // numCajon
            // 
            this.numCajon.Location = new System.Drawing.Point(120, 210);
            this.numCajon.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numCajon.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCajon.Name = "numCajon";
            this.numCajon.Size = new System.Drawing.Size(80, 20);
            this.numCajon.TabIndex = 8;
            this.numCajon.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblKg
            // 
            this.lblKg.AutoSize = true;
            this.lblKg.Location = new System.Drawing.Point(20, 250);
            this.lblKg.Name = "lblKg";
            this.lblKg.Size = new System.Drawing.Size(104, 19);
            this.lblKg.TabIndex = 9;
            this.lblKg.Text = "CANTIDAD (Kg):";
            // 
            // numKg
            // 
            this.numKg.DecimalPlaces = 2;
            this.numKg.Location = new System.Drawing.Point(130, 250);
            this.numKg.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numKg.Name = "numKg";
            this.numKg.Size = new System.Drawing.Size(80, 20);
            this.numKg.TabIndex = 10;
            // 
            // lblHumedad
            // 
            this.lblHumedad.AutoSize = true;
            this.lblHumedad.Location = new System.Drawing.Point(20, 290);
            this.lblHumedad.Name = "lblHumedad";
            this.lblHumedad.Size = new System.Drawing.Size(76, 19);
            this.lblHumedad.TabIndex = 11;
            this.lblHumedad.Text = "HUMEDAD:";
            // 
            // numHumedad
            // 
            this.numHumedad.DecimalPlaces = 2;
            this.numHumedad.Location = new System.Drawing.Point(130, 290);
            this.numHumedad.Name = "numHumedad";
            this.numHumedad.Size = new System.Drawing.Size(80, 20);
            this.numHumedad.TabIndex = 12;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(348, 130);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(149, 19);
            this.lblFecha.TabIndex = 13;
            this.lblFecha.Text = "FECHA ELABORACIÓN:";
            // 
            // dtpFechaElaboracion
            // 
            this.dtpFechaElaboracion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaElaboracion.Location = new System.Drawing.Point(522, 130);
            this.dtpFechaElaboracion.Name = "dtpFechaElaboracion";
            this.dtpFechaElaboracion.Size = new System.Drawing.Size(120, 20);
            this.dtpFechaElaboracion.TabIndex = 14;
            // 
            // lblJefe
            // 
            this.lblJefe.AutoSize = true;
            this.lblJefe.Location = new System.Drawing.Point(348, 170);
            this.lblJefe.Name = "lblJefe";
            this.lblJefe.Size = new System.Drawing.Size(87, 19);
            this.lblJefe.TabIndex = 15;
            this.lblJefe.Text = "JEFE TURNO:";
            // 
            // cmbJefeTurno
            // 
            this.cmbJefeTurno.FormattingEnabled = true;
            this.cmbJefeTurno.ItemHeight = 23;
            this.cmbJefeTurno.Location = new System.Drawing.Point(522, 170);
            this.cmbJefeTurno.Name = "cmbJefeTurno";
            this.cmbJefeTurno.Size = new System.Drawing.Size(200, 29);
            this.cmbJefeTurno.TabIndex = 16;
            this.cmbJefeTurno.UseSelectable = true;
            // 
            // lblCoord
            // 
            this.lblCoord.AutoSize = true;
            this.lblCoord.Location = new System.Drawing.Point(348, 210);
            this.lblCoord.Name = "lblCoord";
            this.lblCoord.Size = new System.Drawing.Size(159, 19);
            this.lblCoord.TabIndex = 17;
            this.lblCoord.Text = "INSPECTOR DE CALIDAD:";
            // 
            // cmbCoordinador
            // 
            this.cmbCoordinador.FormattingEnabled = true;
            this.cmbCoordinador.ItemHeight = 23;
            this.cmbCoordinador.Location = new System.Drawing.Point(522, 210);
            this.cmbCoordinador.Name = "cmbCoordinador";
            this.cmbCoordinador.Size = new System.Drawing.Size(200, 29);
            this.cmbCoordinador.TabIndex = 18;
            this.cmbCoordinador.UseSelectable = true;
            // 
            // lblSupervisor
            // 
            this.lblSupervisor.AutoSize = true;
            this.lblSupervisor.Location = new System.Drawing.Point(348, 290);
            this.lblSupervisor.Name = "lblSupervisor";
            this.lblSupervisor.Size = new System.Drawing.Size(88, 19);
            this.lblSupervisor.TabIndex = 35;
            this.lblSupervisor.Text = "SUPERVISOR:";
            // 
            // txtSupervisor
            // 
            // 
            // 
            // 
            this.txtSupervisor.CustomButton.Image = null;
            this.txtSupervisor.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtSupervisor.CustomButton.Name = "";
            this.txtSupervisor.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtSupervisor.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtSupervisor.CustomButton.TabIndex = 1;
            this.txtSupervisor.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtSupervisor.CustomButton.UseSelectable = true;
            this.txtSupervisor.CustomButton.Visible = false;
            this.txtSupervisor.Lines = new string[0];
            this.txtSupervisor.Location = new System.Drawing.Point(522, 290);
            this.txtSupervisor.MaxLength = 32767;
            this.txtSupervisor.Name = "txtSupervisor";
            this.txtSupervisor.PasswordChar = '\0';
            this.txtSupervisor.ReadOnly = true;
            this.txtSupervisor.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtSupervisor.SelectedText = "";
            this.txtSupervisor.SelectionLength = 0;
            this.txtSupervisor.SelectionStart = 0;
            this.txtSupervisor.ShortcutsEnabled = true;
            this.txtSupervisor.Size = new System.Drawing.Size(200, 23);
            this.txtSupervisor.TabIndex = 36;
            this.txtSupervisor.TabStop = false;
            this.txtSupervisor.UseSelectable = true;
            this.txtSupervisor.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtSupervisor.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblComentarios
            // 
            this.lblComentarios.AutoSize = true;
            this.lblComentarios.Location = new System.Drawing.Point(20, 340);
            this.lblComentarios.Name = "lblComentarios";
            this.lblComentarios.Size = new System.Drawing.Size(104, 19);
            this.lblComentarios.TabIndex = 19;
            this.lblComentarios.Text = "COMENTARIOS:";
            // 
            // txtComentarios
            // 
            // 
            // 
            // 
            this.txtComentarios.CustomButton.Image = null;
            this.txtComentarios.CustomButton.Location = new System.Drawing.Point(602, 2);
            this.txtComentarios.CustomButton.Name = "";
            this.txtComentarios.CustomButton.Size = new System.Drawing.Size(45, 45);
            this.txtComentarios.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtComentarios.CustomButton.TabIndex = 1;
            this.txtComentarios.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtComentarios.CustomButton.UseSelectable = true;
            this.txtComentarios.CustomButton.Visible = false;
            this.txtComentarios.Lines = new string[0];
            this.txtComentarios.Location = new System.Drawing.Point(20, 370);
            this.txtComentarios.MaxLength = 32767;
            this.txtComentarios.Multiline = true;
            this.txtComentarios.Name = "txtComentarios";
            this.txtComentarios.PasswordChar = '\0';
            this.txtComentarios.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtComentarios.SelectedText = "";
            this.txtComentarios.SelectionLength = 0;
            this.txtComentarios.SelectionStart = 0;
            this.txtComentarios.ShortcutsEnabled = true;
            this.txtComentarios.Size = new System.Drawing.Size(650, 50);
            this.txtComentarios.TabIndex = 20;
            this.txtComentarios.UseSelectable = true;
            this.txtComentarios.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtComentarios.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // grpCalidad
            // 
            this.grpCalidad.Controls.Add(this.chkRechazo);
            this.grpCalidad.Controls.Add(this.chkFEspec);
            this.grpCalidad.Controls.Add(this.chkInsp);
            this.grpCalidad.Controls.Add(this.chkDetector);
            this.grpCalidad.Controls.Add(this.chkVerde);
            this.grpCalidad.Location = new System.Drawing.Point(734, 130);
            this.grpCalidad.Name = "grpCalidad";
            this.grpCalidad.Size = new System.Drawing.Size(138, 250);
            this.grpCalidad.TabIndex = 21;
            this.grpCalidad.TabStop = false;
            this.grpCalidad.Text = "Estatus de Calidad";
            // 
            // chkRechazo
            // 
            this.chkRechazo.AutoSize = true;
            this.chkRechazo.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.chkRechazo.Location = new System.Drawing.Point(20, 190);
            this.chkRechazo.Name = "chkRechazo";
            this.chkRechazo.Size = new System.Drawing.Size(87, 19);
            this.chkRechazo.TabIndex = 4;
            this.chkRechazo.Text = "RECHAZO";
            this.chkRechazo.UseSelectable = true;
            // 
            // chkFEspec
            // 
            this.chkFEspec.AutoSize = true;
            this.chkFEspec.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.chkFEspec.Location = new System.Drawing.Point(20, 150);
            this.chkFEspec.Name = "chkFEspec";
            this.chkFEspec.Size = new System.Drawing.Size(77, 19);
            this.chkFEspec.TabIndex = 3;
            this.chkFEspec.Text = "F. ESPEC";
            this.chkFEspec.UseSelectable = true;
            // 
            // chkInsp
            // 
            this.chkInsp.AutoSize = true;
            this.chkInsp.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.chkInsp.Location = new System.Drawing.Point(20, 110);
            this.chkInsp.Name = "chkInsp";
            this.chkInsp.Size = new System.Drawing.Size(104, 19);
            this.chkInsp.TabIndex = 2;
            this.chkInsp.Text = "INSPECCIÓN";
            this.chkInsp.UseSelectable = true;
            // 
            // chkDetector
            // 
            this.chkDetector.AutoSize = true;
            this.chkDetector.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.chkDetector.Location = new System.Drawing.Point(20, 70);
            this.chkDetector.Name = "chkDetector";
            this.chkDetector.Size = new System.Drawing.Size(90, 19);
            this.chkDetector.TabIndex = 1;
            this.chkDetector.Text = "DETECTOR";
            this.chkDetector.UseSelectable = true;
            // 
            // chkVerde
            // 
            this.chkVerde.AutoSize = true;
            this.chkVerde.FontSize = MetroFramework.MetroCheckBoxSize.Medium;
            this.chkVerde.Location = new System.Drawing.Point(20, 30);
            this.chkVerde.Name = "chkVerde";
            this.chkVerde.Size = new System.Drawing.Size(99, 19);
            this.chkVerde.TabIndex = 0;
            this.chkVerde.Text = "APROBADO";
            this.chkVerde.UseSelectable = true;
            // 
            // lblMotivoCorreccion
            // 
            this.lblMotivoCorreccion.AutoSize = true;
            this.lblMotivoCorreccion.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblMotivoCorreccion.Location = new System.Drawing.Point(20, 430);
            this.lblMotivoCorreccion.Name = "lblMotivoCorreccion";
            this.lblMotivoCorreccion.Size = new System.Drawing.Size(203, 19);
            this.lblMotivoCorreccion.TabIndex = 22;
            this.lblMotivoCorreccion.Text = "MOTIVO DE LA CORRECCIÓN:";
            // 
            // lblObligatorio
            // 
            this.lblObligatorio.AutoSize = true;
            this.lblObligatorio.ForeColor = System.Drawing.Color.Red;
            this.lblObligatorio.Location = new System.Drawing.Point(229, 430);
            this.lblObligatorio.Name = "lblObligatorio";
            this.lblObligatorio.Size = new System.Drawing.Size(85, 19);
            this.lblObligatorio.TabIndex = 23;
            this.lblObligatorio.Text = "(Obligatorio)";
            // 
            // txtMotivoCorreccion
            // 
            // 
            // 
            // 
            this.txtMotivoCorreccion.CustomButton.Image = null;
            this.txtMotivoCorreccion.CustomButton.Location = new System.Drawing.Point(592, 2);
            this.txtMotivoCorreccion.CustomButton.Name = "";
            this.txtMotivoCorreccion.CustomButton.Size = new System.Drawing.Size(55, 55);
            this.txtMotivoCorreccion.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtMotivoCorreccion.CustomButton.TabIndex = 1;
            this.txtMotivoCorreccion.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtMotivoCorreccion.CustomButton.UseSelectable = true;
            this.txtMotivoCorreccion.CustomButton.Visible = false;
            this.txtMotivoCorreccion.Lines = new string[0];
            this.txtMotivoCorreccion.Location = new System.Drawing.Point(20, 455);
            this.txtMotivoCorreccion.MaxLength = 32767;
            this.txtMotivoCorreccion.Multiline = true;
            this.txtMotivoCorreccion.Name = "txtMotivoCorreccion";
            this.txtMotivoCorreccion.PasswordChar = '\0';
            this.txtMotivoCorreccion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMotivoCorreccion.SelectedText = "";
            this.txtMotivoCorreccion.SelectionLength = 0;
            this.txtMotivoCorreccion.SelectionStart = 0;
            this.txtMotivoCorreccion.ShortcutsEnabled = true;
            this.txtMotivoCorreccion.Size = new System.Drawing.Size(650, 60);
            this.txtMotivoCorreccion.TabIndex = 24;
            this.txtMotivoCorreccion.UseSelectable = true;
            this.txtMotivoCorreccion.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtMotivoCorreccion.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btn_Guardar
            // 
            this.btn_Guardar.BackColor = System.Drawing.Color.White;
            this.btn_Guardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Guardar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Guardar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Guardar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Guardar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Guardar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Guardar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Guardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Guardar.Location = new System.Drawing.Point(690, 520);
            this.btn_Guardar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Guardar.Name = "btn_Guardar";
            this.btn_Guardar.Radius = 0;
            this.btn_Guardar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.Size = new System.Drawing.Size(187, 40);
            this.btn_Guardar.TabIndex = 31;
            this.btn_Guardar.Text = "GUARDAR Y LIBERAR";
            this.btn_Guardar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Guardar.Click += new System.EventHandler(this.btn_Guardar_Click);
            // 
            // btn_Cancelar
            // 
            this.btn_Cancelar.BackColor = System.Drawing.Color.White;
            this.btn_Cancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cancelar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_Cancelar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_Cancelar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Cancelar.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(65)))), ((int)(((byte)(55)))));
            this.btn_Cancelar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_Cancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cancelar.Location = new System.Drawing.Point(584, 525);
            this.btn_Cancelar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Radius = 0;
            this.btn_Cancelar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.Size = new System.Drawing.Size(100, 35);
            this.btn_Cancelar.TabIndex = 32;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // txtAW
            // 
            // 
            // 
            // 
            this.txtAW.CustomButton.Image = null;
            this.txtAW.CustomButton.Location = new System.Drawing.Point(178, 1);
            this.txtAW.CustomButton.Name = "";
            this.txtAW.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtAW.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtAW.CustomButton.TabIndex = 1;
            this.txtAW.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtAW.CustomButton.UseSelectable = true;
            this.txtAW.CustomButton.Visible = false;
            this.txtAW.Lines = new string[] {
        "N/A"};
            this.txtAW.Location = new System.Drawing.Point(522, 250);
            this.txtAW.MaxLength = 32767;
            this.txtAW.Name = "txtAW";
            this.txtAW.PasswordChar = '\0';
            this.txtAW.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAW.SelectedText = "";
            this.txtAW.SelectionLength = 0;
            this.txtAW.SelectionStart = 0;
            this.txtAW.ShortcutsEnabled = true;
            this.txtAW.Size = new System.Drawing.Size(200, 23);
            this.txtAW.TabIndex = 34;
            this.txtAW.Text = "N/A";
            this.txtAW.UseSelectable = true;
            this.txtAW.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAW.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblAW
            // 
            this.lblAW.AutoSize = true;
            this.lblAW.Location = new System.Drawing.Point(348, 250);
            this.lblAW.Name = "lblAW";
            this.lblAW.Size = new System.Drawing.Size(33, 19);
            this.lblAW.TabIndex = 33;
            this.lblAW.Text = "AW:";
            // 
            // cmbSemaforo
            // 
            this.cmbSemaforo.FormattingEnabled = true;
            this.cmbSemaforo.ItemHeight = 23;
            this.cmbSemaforo.Items.AddRange(new object[] {
            "VERDE",
            "ROJO"});
            this.cmbSemaforo.Location = new System.Drawing.Point(522, 326);
            this.cmbSemaforo.Name = "cmbSemaforo";
            this.cmbSemaforo.Size = new System.Drawing.Size(200, 29);
            this.cmbSemaforo.TabIndex = 38;
            this.cmbSemaforo.UseSelectable = true;
            // 
            // lblSemaforo
            // 
            this.lblSemaforo.AutoSize = true;
            this.lblSemaforo.Location = new System.Drawing.Point(348, 326);
            this.lblSemaforo.Name = "lblSemaforo";
            this.lblSemaforo.Size = new System.Drawing.Size(70, 19);
            this.lblSemaforo.TabIndex = 37;
            this.lblSemaforo.Text = "Semaforo:";
            // 
            // FormCorreccionEtiqueta
            // 
            this.ClientSize = new System.Drawing.Size(900, 580);
            this.Controls.Add(this.cmbSemaforo);
            this.Controls.Add(this.lblSemaforo);
            this.Controls.Add(this.txtAW);
            this.Controls.Add(this.lblAW);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Guardar);
            this.Controls.Add(this.txtMotivoCorreccion);
            this.Controls.Add(this.lblObligatorio);
            this.Controls.Add(this.lblMotivoCorreccion);
            this.Controls.Add(this.grpCalidad);
            this.Controls.Add(this.txtComentarios);
            this.Controls.Add(this.lblComentarios);
            this.Controls.Add(this.txtSupervisor);
            this.Controls.Add(this.lblSupervisor);
            this.Controls.Add(this.cmbCoordinador);
            this.Controls.Add(this.lblCoord);
            this.Controls.Add(this.cmbJefeTurno);
            this.Controls.Add(this.lblJefe);
            this.Controls.Add(this.dtpFechaElaboracion);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.numHumedad);
            this.Controls.Add(this.lblHumedad);
            this.Controls.Add(this.numKg);
            this.Controls.Add(this.lblKg);
            this.Controls.Add(this.numCajon);
            this.Controls.Add(this.lblCajon);
            this.Controls.Add(this.cmbOP);
            this.Controls.Add(this.lblOp);
            this.Controls.Add(this.txtLote);
            this.Controls.Add(this.lblLote);
            this.Controls.Add(this.lblMotivoDevuelto);
            this.Controls.Add(this.lblFolio);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCorreccionEtiqueta";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Corregir Etiqueta";
            this.Load += new System.EventHandler(this.FormCorreccionEtiqueta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCajon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHumedad)).EndInit();
            this.grpCalidad.ResumeLayout(false);
            this.grpCalidad.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Guardar;
        private Sunny.UI.UIButton btn_Cancelar;
        private MetroFramework.Controls.MetroTextBox txtAW;
        private MetroFramework.Controls.MetroLabel lblAW;
        private MetroFramework.Controls.MetroComboBox cmbSemaforo;
        private MetroFramework.Controls.MetroLabel lblSemaforo;
    }
}