namespace EtiquetaPro
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        // Controles del menú lateral
        private System.Windows.Forms.Panel pnlMenu;

        // Controles de la barra de estado (Abajo)
        private System.Windows.Forms.Panel pnlStatus;
        private MetroFramework.Controls.MetroLabel lblUsuario;
        private MetroFramework.Controls.MetroLabel lblPerfil;
        private MetroFramework.Controls.MetroLabel lblJornada;
        private MetroFramework.Controls.MetroLabel lblNotificaciones;

        // Controles del área de contenido
        private System.Windows.Forms.Panel pnlContenido;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btn_MenuAdmin = new Sunny.UI.UIButton();
            this.btn_tratamiento = new Sunny.UI.UIButton();
            this.btn_MenuReportes = new Sunny.UI.UIButton();
            this.btn_MenuEntregas = new Sunny.UI.UIButton();
            this.btn_MenuAlmacen = new Sunny.UI.UIButton();
            this.btn_MenuConsulta = new Sunny.UI.UIButton();
            this.btn_MenuCorrecciones = new Sunny.UI.UIButton();
            this.btn_MenuCaptura = new Sunny.UI.UIButton();
            this.btn_MenuJornada = new Sunny.UI.UIButton();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblNotificaciones = new MetroFramework.Controls.MetroLabel();
            this.lblJornada = new MetroFramework.Controls.MetroLabel();
            this.lblPerfil = new MetroFramework.Controls.MetroLabel();
            this.lblUsuario = new MetroFramework.Controls.MetroLabel();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.btn_cerrar_sesion = new Sunny.UI.UIButton();
            this.pnlMenu.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.White;
            this.pnlMenu.Controls.Add(this.btn_MenuAdmin);
            this.pnlMenu.Controls.Add(this.btn_tratamiento);
            this.pnlMenu.Controls.Add(this.btn_MenuReportes);
            this.pnlMenu.Controls.Add(this.btn_MenuEntregas);
            this.pnlMenu.Controls.Add(this.btn_MenuAlmacen);
            this.pnlMenu.Controls.Add(this.btn_MenuConsulta);
            this.pnlMenu.Controls.Add(this.btn_MenuCorrecciones);
            this.pnlMenu.Controls.Add(this.btn_MenuCaptura);
            this.pnlMenu.Controls.Add(this.btn_MenuJornada);
            this.pnlMenu.Controls.Add(this.btn_cerrar_sesion);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(20, 60);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(200, 582);
            this.pnlMenu.TabIndex = 0;
            // 
            // btn_MenuAdmin
            // 
            this.btn_MenuAdmin.BackColor = System.Drawing.Color.White;
            this.btn_MenuAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuAdmin.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuAdmin.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuAdmin.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuAdmin.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuAdmin.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuAdmin.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuAdmin.Location = new System.Drawing.Point(0, 315);
            this.btn_MenuAdmin.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuAdmin.Name = "btn_MenuAdmin";
            this.btn_MenuAdmin.Radius = 0;
            this.btn_MenuAdmin.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAdmin.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAdmin.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAdmin.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAdmin.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuAdmin.TabIndex = 17;
            this.btn_MenuAdmin.Text = "Administración";
            this.btn_MenuAdmin.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuAdmin.Click += new System.EventHandler(this.btn_MenuAdmin_Click);
            // 
            // btn_tratamiento
            // 
            this.btn_tratamiento.BackColor = System.Drawing.Color.White;
            this.btn_tratamiento.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_tratamiento.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_tratamiento.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_tratamiento.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_tratamiento.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_tratamiento.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_tratamiento.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_tratamiento.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_tratamiento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_tratamiento.Location = new System.Drawing.Point(0, 280);
            this.btn_tratamiento.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_tratamiento.Name = "btn_tratamiento";
            this.btn_tratamiento.Radius = 0;
            this.btn_tratamiento.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_tratamiento.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_tratamiento.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_tratamiento.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_tratamiento.Size = new System.Drawing.Size(200, 35);
            this.btn_tratamiento.TabIndex = 18;
            this.btn_tratamiento.Text = "Tratamiento";
            this.btn_tratamiento.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_tratamiento.Click += new System.EventHandler(this.btn_tratamiento_Click);
            // 
            // btn_MenuReportes
            // 
            this.btn_MenuReportes.BackColor = System.Drawing.Color.White;
            this.btn_MenuReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuReportes.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuReportes.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuReportes.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuReportes.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuReportes.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuReportes.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuReportes.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuReportes.Location = new System.Drawing.Point(0, 245);
            this.btn_MenuReportes.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuReportes.Name = "btn_MenuReportes";
            this.btn_MenuReportes.Radius = 0;
            this.btn_MenuReportes.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuReportes.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuReportes.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuReportes.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuReportes.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuReportes.TabIndex = 16;
            this.btn_MenuReportes.Text = "Reportes";
            this.btn_MenuReportes.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuReportes.Click += new System.EventHandler(this.btn_MenuReportes_Click);
            // 
            // btn_MenuEntregas
            // 
            this.btn_MenuEntregas.BackColor = System.Drawing.Color.White;
            this.btn_MenuEntregas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuEntregas.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuEntregas.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuEntregas.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuEntregas.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuEntregas.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuEntregas.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuEntregas.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuEntregas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuEntregas.Location = new System.Drawing.Point(0, 210);
            this.btn_MenuEntregas.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuEntregas.Name = "btn_MenuEntregas";
            this.btn_MenuEntregas.Radius = 0;
            this.btn_MenuEntregas.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuEntregas.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuEntregas.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuEntregas.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuEntregas.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuEntregas.TabIndex = 15;
            this.btn_MenuEntregas.Text = "Entregas";
            this.btn_MenuEntregas.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuEntregas.Click += new System.EventHandler(this.btn_MenuEntregas_Click);
            // 
            // btn_MenuAlmacen
            // 
            this.btn_MenuAlmacen.BackColor = System.Drawing.Color.White;
            this.btn_MenuAlmacen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuAlmacen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuAlmacen.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuAlmacen.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuAlmacen.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuAlmacen.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuAlmacen.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuAlmacen.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuAlmacen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuAlmacen.Location = new System.Drawing.Point(0, 175);
            this.btn_MenuAlmacen.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuAlmacen.Name = "btn_MenuAlmacen";
            this.btn_MenuAlmacen.Radius = 0;
            this.btn_MenuAlmacen.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAlmacen.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAlmacen.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAlmacen.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuAlmacen.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuAlmacen.TabIndex = 14;
            this.btn_MenuAlmacen.Text = "Revisión Almacen";
            this.btn_MenuAlmacen.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuAlmacen.Click += new System.EventHandler(this.btn_MenuAlmacen_Click);
            // 
            // btn_MenuConsulta
            // 
            this.btn_MenuConsulta.BackColor = System.Drawing.Color.White;
            this.btn_MenuConsulta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuConsulta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuConsulta.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuConsulta.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuConsulta.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuConsulta.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuConsulta.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuConsulta.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuConsulta.Location = new System.Drawing.Point(0, 140);
            this.btn_MenuConsulta.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuConsulta.Name = "btn_MenuConsulta";
            this.btn_MenuConsulta.Radius = 0;
            this.btn_MenuConsulta.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuConsulta.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuConsulta.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuConsulta.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuConsulta.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuConsulta.TabIndex = 13;
            this.btn_MenuConsulta.Text = "Consultar Etiquetas";
            this.btn_MenuConsulta.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuConsulta.Click += new System.EventHandler(this.btn_MenuConsulta_Click);
            // 
            // btn_MenuCorrecciones
            // 
            this.btn_MenuCorrecciones.BackColor = System.Drawing.Color.White;
            this.btn_MenuCorrecciones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuCorrecciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuCorrecciones.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuCorrecciones.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuCorrecciones.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuCorrecciones.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuCorrecciones.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuCorrecciones.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuCorrecciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuCorrecciones.Location = new System.Drawing.Point(0, 105);
            this.btn_MenuCorrecciones.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuCorrecciones.Name = "btn_MenuCorrecciones";
            this.btn_MenuCorrecciones.Radius = 0;
            this.btn_MenuCorrecciones.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCorrecciones.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCorrecciones.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCorrecciones.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCorrecciones.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuCorrecciones.TabIndex = 12;
            this.btn_MenuCorrecciones.Text = "Correcciones de Etiquetas";
            this.btn_MenuCorrecciones.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuCorrecciones.Click += new System.EventHandler(this.btn_MenuCorrecciones_Click);
            // 
            // btn_MenuCaptura
            // 
            this.btn_MenuCaptura.BackColor = System.Drawing.Color.White;
            this.btn_MenuCaptura.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuCaptura.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuCaptura.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuCaptura.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuCaptura.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuCaptura.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuCaptura.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuCaptura.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuCaptura.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuCaptura.Location = new System.Drawing.Point(0, 70);
            this.btn_MenuCaptura.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuCaptura.Name = "btn_MenuCaptura";
            this.btn_MenuCaptura.Radius = 0;
            this.btn_MenuCaptura.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCaptura.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCaptura.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCaptura.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuCaptura.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuCaptura.TabIndex = 11;
            this.btn_MenuCaptura.Text = "Captura de Etiquetas";
            this.btn_MenuCaptura.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuCaptura.Click += new System.EventHandler(this.btn_MenuCaptura_Click);
            // 
            // btn_MenuJornada
            // 
            this.btn_MenuJornada.BackColor = System.Drawing.Color.White;
            this.btn_MenuJornada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_MenuJornada.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_MenuJornada.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuJornada.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_MenuJornada.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_MenuJornada.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_MenuJornada.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_MenuJornada.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_MenuJornada.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuJornada.Location = new System.Drawing.Point(0, 35);
            this.btn_MenuJornada.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_MenuJornada.Name = "btn_MenuJornada";
            this.btn_MenuJornada.Radius = 0;
            this.btn_MenuJornada.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuJornada.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuJornada.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuJornada.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_MenuJornada.Size = new System.Drawing.Size(200, 35);
            this.btn_MenuJornada.TabIndex = 10;
            this.btn_MenuJornada.Text = "Jornada";
            this.btn_MenuJornada.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_MenuJornada.Click += new System.EventHandler(this.btn_MenuJornada_Click);
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.Transparent;
            this.pnlStatus.Controls.Add(this.lblNotificaciones);
            this.pnlStatus.Controls.Add(this.lblJornada);
            this.pnlStatus.Controls.Add(this.lblPerfil);
            this.pnlStatus.Controls.Add(this.lblUsuario);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(220, 589);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(763, 53);
            this.pnlStatus.TabIndex = 1;
            // 
            // lblNotificaciones
            // 
            this.lblNotificaciones.AutoSize = true;
            this.lblNotificaciones.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblNotificaciones.Location = new System.Drawing.Point(618, 10);
            this.lblNotificaciones.Name = "lblNotificaciones";
            this.lblNotificaciones.Size = new System.Drawing.Size(136, 25);
            this.lblNotificaciones.TabIndex = 3;
            this.lblNotificaciones.Text = "Notificaciones: 0";
            this.lblNotificaciones.UseCustomBackColor = true;
            this.lblNotificaciones.Click += new System.EventHandler(this.lblNotificaciones_Click);
            // 
            // lblJornada
            // 
            this.lblJornada.AutoSize = true;
            this.lblJornada.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblJornada.Location = new System.Drawing.Point(400, 10);
            this.lblJornada.Name = "lblJornada";
            this.lblJornada.Size = new System.Drawing.Size(144, 25);
            this.lblJornada.TabIndex = 2;
            this.lblJornada.Text = "Jornada: Sin abrir";
            this.lblJornada.UseCustomBackColor = true;
            this.lblJornada.Click += new System.EventHandler(this.lblJornada_Click);
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblPerfil.Location = new System.Drawing.Point(200, 10);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(80, 25);
            this.lblPerfil.TabIndex = 1;
            this.lblPerfil.Text = "Perfil: ---";
            this.lblPerfil.UseCustomBackColor = true;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblUsuario.Location = new System.Drawing.Point(10, 10);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(100, 25);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Usuario: ---";
            this.lblUsuario.UseCustomBackColor = true;
            // 
            // pnlContenido
            // 
            this.pnlContenido.BackgroundImage = global::EtiquetaPro.Properties.Resources.Bienvenida_a_EtiquetaPro_con_manzanas;
            this.pnlContenido.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(220, 60);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Size = new System.Drawing.Size(763, 529);
            this.pnlContenido.TabIndex = 2;
            // 
            // btn_cerrar_sesion
            // 
            this.btn_cerrar_sesion.BackColor = System.Drawing.Color.White;
            this.btn_cerrar_sesion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btn_cerrar_sesion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cerrar_sesion.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_cerrar_sesion.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btn_cerrar_sesion.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btn_cerrar_sesion.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_cerrar_sesion.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_cerrar_sesion.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(30)))), ((int)(((byte)(20)))));
            this.btn_cerrar_sesion.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btn_cerrar_sesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_cerrar_sesion.Location = new System.Drawing.Point(0, 0);
            this.btn_cerrar_sesion.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_cerrar_sesion.Name = "btn_cerrar_sesion";
            this.btn_cerrar_sesion.Radius = 0;
            this.btn_cerrar_sesion.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(30)))), ((int)(((byte)(20)))));
            this.btn_cerrar_sesion.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(30)))), ((int)(((byte)(20)))));
            this.btn_cerrar_sesion.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(30)))), ((int)(((byte)(20)))));
            this.btn_cerrar_sesion.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(30)))), ((int)(((byte)(20)))));
            this.btn_cerrar_sesion.Size = new System.Drawing.Size(200, 35);
            this.btn_cerrar_sesion.TabIndex = 3;
            this.btn_cerrar_sesion.Text = "Cerrar Sesión";
            this.btn_cerrar_sesion.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 662);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPrincipal";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);

        }
        private Sunny.UI.UIButton btn_cerrar_sesion;
        private Sunny.UI.UIButton btn_MenuJornada;
        private Sunny.UI.UIButton btn_MenuCaptura;
        private Sunny.UI.UIButton btn_MenuCorrecciones;
        private Sunny.UI.UIButton btn_MenuConsulta;
        private Sunny.UI.UIButton btn_MenuAlmacen;
        private Sunny.UI.UIButton btn_MenuEntregas;
        private Sunny.UI.UIButton btn_MenuReportes;
        private Sunny.UI.UIButton btn_MenuAdmin;
        private Sunny.UI.UIButton btn_tratamiento;
    }
}