namespace EtiquetaPro.Formularios.Captura
{
    partial class FormCaptura
    {
        private System.ComponentModel.IContainer components = null;

        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblLote;
        private MetroFramework.Controls.MetroTextBox txtLote;
        private MetroFramework.Controls.MetroLabel lblOp;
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

        private MetroFramework.Controls.MetroLabel lblComentarios;
        private MetroFramework.Controls.MetroTextBox txtComentarios;

        private System.Windows.Forms.GroupBox grpCalidad;
        private MetroFramework.Controls.MetroCheckBox chkVerde;
        private MetroFramework.Controls.MetroCheckBox chkDetector;
        private MetroFramework.Controls.MetroCheckBox chkInsp;
        private MetroFramework.Controls.MetroCheckBox chkFEspec;
        private MetroFramework.Controls.MetroCheckBox chkRechazo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCaptura));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.txtLote = new MetroFramework.Controls.MetroTextBox();
            this.lblOp = new MetroFramework.Controls.MetroLabel();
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
            this.lblComentarios = new MetroFramework.Controls.MetroLabel();
            this.txtComentarios = new MetroFramework.Controls.MetroTextBox();
            this.grpCalidad = new System.Windows.Forms.GroupBox();
            this.chkRechazo = new MetroFramework.Controls.MetroCheckBox();
            this.chkFEspec = new MetroFramework.Controls.MetroCheckBox();
            this.chkInsp = new MetroFramework.Controls.MetroCheckBox();
            this.chkDetector = new MetroFramework.Controls.MetroCheckBox();
            this.chkVerde = new MetroFramework.Controls.MetroCheckBox();
            this.cmbOP = new MetroFramework.Controls.MetroComboBox();
            this.lbl_receta = new MetroFramework.Controls.MetroLabel();
            this.btn_Limpiar = new Sunny.UI.UIButton();
            this.btn_Guardar = new Sunny.UI.UIButton();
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
            this.lblTitulo.Size = new System.Drawing.Size(189, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Captura de Etiquetas";
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(20, 110);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(66, 19);
            this.lblLote.TabIndex = 1;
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
            this.txtLote.Location = new System.Drawing.Point(120, 110);
            this.txtLote.MaxLength = 32767;
            this.txtLote.Name = "txtLote";
            this.txtLote.PasswordChar = '\0';
            this.txtLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtLote.SelectedText = "";
            this.txtLote.SelectionLength = 0;
            this.txtLote.SelectionStart = 0;
            this.txtLote.ShortcutsEnabled = true;
            this.txtLote.Size = new System.Drawing.Size(200, 23);
            this.txtLote.TabIndex = 2;
            this.txtLote.UseSelectable = true;
            this.txtLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            this.txtLote.Leave += new System.EventHandler(this.txtLote_Leave);
            // 
            // lblOp
            // 
            this.lblOp.AutoSize = true;
            this.lblOp.Location = new System.Drawing.Point(20, 150);
            this.lblOp.Name = "lblOp";
            this.lblOp.Size = new System.Drawing.Size(56, 19);
            this.lblOp.TabIndex = 3;
            this.lblOp.Text = "No. OP:";
            // 
            // lblCajon
            // 
            this.lblCajon.AutoSize = true;
            this.lblCajon.Location = new System.Drawing.Point(20, 190);
            this.lblCajon.Name = "lblCajon";
            this.lblCajon.Size = new System.Drawing.Size(82, 19);
            this.lblCajon.TabIndex = 5;
            this.lblCajon.Text = "No. CAJÓN:";
            // 
            // numCajon
            // 
            this.numCajon.Location = new System.Drawing.Point(120, 190);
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
            this.numCajon.TabIndex = 6;
            this.numCajon.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCajon.Leave += new System.EventHandler(this.numCajon_Leave);
            // 
            // lblKg
            // 
            this.lblKg.AutoSize = true;
            this.lblKg.Location = new System.Drawing.Point(20, 230);
            this.lblKg.Name = "lblKg";
            this.lblKg.Size = new System.Drawing.Size(104, 19);
            this.lblKg.TabIndex = 7;
            this.lblKg.Text = "CANTIDAD (Kg):";
            // 
            // numKg
            // 
            this.numKg.DecimalPlaces = 2;
            this.numKg.Location = new System.Drawing.Point(130, 230);
            this.numKg.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.numKg.Name = "numKg";
            this.numKg.Size = new System.Drawing.Size(80, 20);
            this.numKg.TabIndex = 8;
            // 
            // lblHumedad
            // 
            this.lblHumedad.AutoSize = true;
            this.lblHumedad.Location = new System.Drawing.Point(20, 270);
            this.lblHumedad.Name = "lblHumedad";
            this.lblHumedad.Size = new System.Drawing.Size(76, 19);
            this.lblHumedad.TabIndex = 9;
            this.lblHumedad.Text = "HUMEDAD:";
            // 
            // numHumedad
            // 
            this.numHumedad.DecimalPlaces = 2;
            this.numHumedad.Location = new System.Drawing.Point(130, 270);
            this.numHumedad.Name = "numHumedad";
            this.numHumedad.Size = new System.Drawing.Size(80, 20);
            this.numHumedad.TabIndex = 10;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(348, 110);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(149, 19);
            this.lblFecha.TabIndex = 11;
            this.lblFecha.Text = "FECHA ELABORACIÓN:";
            // 
            // dtpFechaElaboracion
            // 
            this.dtpFechaElaboracion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaElaboracion.Location = new System.Drawing.Point(522, 112);
            this.dtpFechaElaboracion.Name = "dtpFechaElaboracion";
            this.dtpFechaElaboracion.Size = new System.Drawing.Size(120, 20);
            this.dtpFechaElaboracion.TabIndex = 12;
            // 
            // lblJefe
            // 
            this.lblJefe.AutoSize = true;
            this.lblJefe.Location = new System.Drawing.Point(348, 150);
            this.lblJefe.Name = "lblJefe";
            this.lblJefe.Size = new System.Drawing.Size(87, 19);
            this.lblJefe.TabIndex = 13;
            this.lblJefe.Text = "JEFE TURNO:";
            // 
            // cmbJefeTurno
            // 
            this.cmbJefeTurno.FormattingEnabled = true;
            this.cmbJefeTurno.ItemHeight = 23;
            this.cmbJefeTurno.Location = new System.Drawing.Point(522, 152);
            this.cmbJefeTurno.Name = "cmbJefeTurno";
            this.cmbJefeTurno.Size = new System.Drawing.Size(200, 29);
            this.cmbJefeTurno.TabIndex = 14;
            this.cmbJefeTurno.UseSelectable = true;
            // 
            // lblCoord
            // 
            this.lblCoord.AutoSize = true;
            this.lblCoord.Location = new System.Drawing.Point(348, 192);
            this.lblCoord.Name = "lblCoord";
            this.lblCoord.Size = new System.Drawing.Size(159, 19);
            this.lblCoord.TabIndex = 15;
            this.lblCoord.Text = "INSPECTOR DE CALIDAD:";
            // 
            // cmbCoordinador
            // 
            this.cmbCoordinador.FormattingEnabled = true;
            this.cmbCoordinador.ItemHeight = 23;
            this.cmbCoordinador.Location = new System.Drawing.Point(522, 192);
            this.cmbCoordinador.Name = "cmbCoordinador";
            this.cmbCoordinador.Size = new System.Drawing.Size(200, 29);
            this.cmbCoordinador.TabIndex = 16;
            this.cmbCoordinador.UseSelectable = true;
            // 
            // lblComentarios
            // 
            this.lblComentarios.AutoSize = true;
            this.lblComentarios.Location = new System.Drawing.Point(20, 310);
            this.lblComentarios.Name = "lblComentarios";
            this.lblComentarios.Size = new System.Drawing.Size(104, 19);
            this.lblComentarios.TabIndex = 17;
            this.lblComentarios.Text = "COMENTARIOS:";
            // 
            // txtComentarios
            // 
            // 
            // 
            // 
            this.txtComentarios.CustomButton.Image = null;
            this.txtComentarios.CustomButton.Location = new System.Drawing.Point(592, 2);
            this.txtComentarios.CustomButton.Name = "";
            this.txtComentarios.CustomButton.Size = new System.Drawing.Size(55, 55);
            this.txtComentarios.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtComentarios.CustomButton.TabIndex = 1;
            this.txtComentarios.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtComentarios.CustomButton.UseSelectable = true;
            this.txtComentarios.CustomButton.Visible = false;
            this.txtComentarios.Lines = new string[0];
            this.txtComentarios.Location = new System.Drawing.Point(20, 340);
            this.txtComentarios.MaxLength = 32767;
            this.txtComentarios.Multiline = true;
            this.txtComentarios.Name = "txtComentarios";
            this.txtComentarios.PasswordChar = '\0';
            this.txtComentarios.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtComentarios.SelectedText = "";
            this.txtComentarios.SelectionLength = 0;
            this.txtComentarios.SelectionStart = 0;
            this.txtComentarios.ShortcutsEnabled = true;
            this.txtComentarios.Size = new System.Drawing.Size(650, 60);
            this.txtComentarios.TabIndex = 18;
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
            this.grpCalidad.Location = new System.Drawing.Point(734, 110);
            this.grpCalidad.Name = "grpCalidad";
            this.grpCalidad.Size = new System.Drawing.Size(138, 250);
            this.grpCalidad.TabIndex = 19;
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
            // cmbOP
            // 
            this.cmbOP.FormattingEnabled = true;
            this.cmbOP.ItemHeight = 23;
            this.cmbOP.Location = new System.Drawing.Point(120, 150);
            this.cmbOP.Name = "cmbOP";
            this.cmbOP.Size = new System.Drawing.Size(200, 29);
            this.cmbOP.TabIndex = 22;
            this.cmbOP.UseSelectable = true;
            this.cmbOP.SelectedIndexChanged += new System.EventHandler(this.cmbOP_Detalle_SelectedIndexChanged);
            this.cmbOP.Leave += new System.EventHandler(this.cmbOP_Leave);
            // 
            // lbl_receta
            // 
            this.lbl_receta.AutoSize = true;
            this.lbl_receta.Location = new System.Drawing.Point(20, 414);
            this.lbl_receta.Name = "lbl_receta";
            this.lbl_receta.Size = new System.Drawing.Size(0, 0);
            this.lbl_receta.TabIndex = 23;
            // 
            // btn_Limpiar
            // 
            this.btn_Limpiar.BackColor = System.Drawing.Color.White;
            this.btn_Limpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Limpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Limpiar.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(125)))), ((int)(((byte)(140)))));
            this.btn_Limpiar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Limpiar.Location = new System.Drawing.Point(687, 420);
            this.btn_Limpiar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Limpiar.Name = "btn_Limpiar";
            this.btn_Limpiar.Radius = 0;
            this.btn_Limpiar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.Size = new System.Drawing.Size(185, 30);
            this.btn_Limpiar.TabIndex = 24;
            this.btn_Limpiar.Text = "Limpiar";
            this.btn_Limpiar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Limpiar.Click += new System.EventHandler(this.btn_Limpiar_Click);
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
            this.btn_Guardar.Location = new System.Drawing.Point(687, 379);
            this.btn_Guardar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Guardar.Name = "btn_Guardar";
            this.btn_Guardar.Radius = 0;
            this.btn_Guardar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.Size = new System.Drawing.Size(185, 35);
            this.btn_Guardar.TabIndex = 25;
            this.btn_Guardar.Text = "GUARDAR ETIQUETA";
            this.btn_Guardar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Guardar.Click += new System.EventHandler(this.btn_Guardar_Click);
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
            this.txtAW.Location = new System.Drawing.Point(522, 230);
            this.txtAW.MaxLength = 32767;
            this.txtAW.Name = "txtAW";
            this.txtAW.PasswordChar = '\0';
            this.txtAW.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtAW.SelectedText = "";
            this.txtAW.SelectionLength = 0;
            this.txtAW.SelectionStart = 0;
            this.txtAW.ShortcutsEnabled = true;
            this.txtAW.Size = new System.Drawing.Size(200, 23);
            this.txtAW.TabIndex = 27;
            this.txtAW.Text = "N/A";
            this.txtAW.UseSelectable = true;
            this.txtAW.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtAW.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblAW
            // 
            this.lblAW.AutoSize = true;
            this.lblAW.Location = new System.Drawing.Point(348, 230);
            this.lblAW.Name = "lblAW";
            this.lblAW.Size = new System.Drawing.Size(33, 19);
            this.lblAW.TabIndex = 26;
            this.lblAW.Text = "AW:";
            // 
            // cmbSemaforo
            // 
            this.cmbSemaforo.FormattingEnabled = true;
            this.cmbSemaforo.ItemHeight = 23;
            this.cmbSemaforo.Items.AddRange(new object[] {
            "VERDE",
            "ROJO"});
            this.cmbSemaforo.Location = new System.Drawing.Point(522, 270);
            this.cmbSemaforo.Name = "cmbSemaforo";
            this.cmbSemaforo.Size = new System.Drawing.Size(200, 29);
            this.cmbSemaforo.TabIndex = 40;
            this.cmbSemaforo.UseSelectable = true;
            // 
            // lblSemaforo
            // 
            this.lblSemaforo.AutoSize = true;
            this.lblSemaforo.Location = new System.Drawing.Point(348, 270);
            this.lblSemaforo.Name = "lblSemaforo";
            this.lblSemaforo.Size = new System.Drawing.Size(70, 19);
            this.lblSemaforo.TabIndex = 39;
            this.lblSemaforo.Text = "Semaforo:";
            // 
            // FormCaptura
            // 
            this.ClientSize = new System.Drawing.Size(900, 500);
            this.Controls.Add(this.cmbSemaforo);
            this.Controls.Add(this.lblSemaforo);
            this.Controls.Add(this.txtAW);
            this.Controls.Add(this.lblAW);
            this.Controls.Add(this.btn_Guardar);
            this.Controls.Add(this.btn_Limpiar);
            this.Controls.Add(this.lbl_receta);
            this.Controls.Add(this.cmbOP);
            this.Controls.Add(this.grpCalidad);
            this.Controls.Add(this.txtComentarios);
            this.Controls.Add(this.lblComentarios);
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
            this.Controls.Add(this.lblOp);
            this.Controls.Add(this.txtLote);
            this.Controls.Add(this.lblLote);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FormCaptura";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Captura";
            this.Load += new System.EventHandler(this.FormCaptura_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCajon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHumedad)).EndInit();
            this.grpCalidad.ResumeLayout(false);
            this.grpCalidad.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MetroFramework.Controls.MetroComboBox cmbOP;
        private MetroFramework.Controls.MetroLabel lbl_receta;
        private Sunny.UI.UIButton btn_Limpiar;
        private Sunny.UI.UIButton btn_Guardar;
        private MetroFramework.Controls.MetroTextBox txtAW;
        private MetroFramework.Controls.MetroLabel lblAW;
        private MetroFramework.Controls.MetroComboBox cmbSemaforo;
        private MetroFramework.Controls.MetroLabel lblSemaforo;
    }
}