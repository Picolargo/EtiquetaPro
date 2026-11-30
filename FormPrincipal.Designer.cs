namespace EtiquetaPro
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        // Controles del menú lateral
        private System.Windows.Forms.Panel pnlMenu;
        private MetroFramework.Controls.MetroButton btnMenuInicio;
        private MetroFramework.Controls.MetroButton btnMenuJornada;
        private MetroFramework.Controls.MetroButton btnMenuCaptura;
        private MetroFramework.Controls.MetroButton btnMenuCorrecciones;
        private MetroFramework.Controls.MetroButton btnMenuConsulta;
        private MetroFramework.Controls.MetroButton btnMenuAlmacen;
        private MetroFramework.Controls.MetroButton btnMenuEntregas;
        private MetroFramework.Controls.MetroButton btnMenuReportes;
        private MetroFramework.Controls.MetroButton btnMenuAdmin;
        private MetroFramework.Controls.MetroButton btnMenuTratamientos;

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
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnMenuAdmin = new MetroFramework.Controls.MetroButton();
            this.btnMenuTratamientos = new MetroFramework.Controls.MetroButton();
            this.btnMenuReportes = new MetroFramework.Controls.MetroButton();
            this.btnMenuEntregas = new MetroFramework.Controls.MetroButton();
            this.btnMenuAlmacen = new MetroFramework.Controls.MetroButton();
            this.btnMenuConsulta = new MetroFramework.Controls.MetroButton();
            this.btnMenuCorrecciones = new MetroFramework.Controls.MetroButton();
            this.btnMenuCaptura = new MetroFramework.Controls.MetroButton();
            this.btnMenuJornada = new MetroFramework.Controls.MetroButton();
            this.btnMenuInicio = new MetroFramework.Controls.MetroButton();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblNotificaciones = new MetroFramework.Controls.MetroLabel();
            this.lblJornada = new MetroFramework.Controls.MetroLabel();
            this.lblPerfil = new MetroFramework.Controls.MetroLabel();
            this.lblUsuario = new MetroFramework.Controls.MetroLabel();
            this.pnlContenido = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.White;
            this.pnlMenu.Controls.Add(this.btnMenuAdmin);
            this.pnlMenu.Controls.Add(this.btnMenuTratamientos);
            this.pnlMenu.Controls.Add(this.btnMenuReportes);
            this.pnlMenu.Controls.Add(this.btnMenuEntregas);
            this.pnlMenu.Controls.Add(this.btnMenuAlmacen);
            this.pnlMenu.Controls.Add(this.btnMenuConsulta);
            this.pnlMenu.Controls.Add(this.btnMenuCorrecciones);
            this.pnlMenu.Controls.Add(this.btnMenuCaptura);
            this.pnlMenu.Controls.Add(this.btnMenuJornada);
            this.pnlMenu.Controls.Add(this.btnMenuInicio);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(20, 60);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(200, 520);
            this.pnlMenu.TabIndex = 0;
            // 
            // btnMenuAdmin
            // 
            this.btnMenuAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuAdmin.Location = new System.Drawing.Point(0, 400);
            this.btnMenuAdmin.Name = "btnMenuAdmin";
            this.btnMenuAdmin.Size = new System.Drawing.Size(200, 50);
            this.btnMenuAdmin.TabIndex = 7;
            this.btnMenuAdmin.Text = "Administración";
            this.btnMenuAdmin.UseSelectable = true;
            this.btnMenuAdmin.Click += new System.EventHandler(this.btnMenuAdmin_Click);
            // 
            // btnMenuTratamientos
            // 
            this.btnMenuTratamientos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuTratamientos.Location = new System.Drawing.Point(0, 450);
            this.btnMenuTratamientos.Name = "btnMenuTratamientos";
            this.btnMenuTratamientos.Size = new System.Drawing.Size(200, 50);
            this.btnMenuTratamientos.TabIndex = 9;
            this.btnMenuTratamientos.Text = "Tratamiento de Rechazos";
            this.btnMenuTratamientos.UseSelectable = true;
            this.btnMenuTratamientos.Visible = false;
            this.btnMenuTratamientos.Click += new System.EventHandler(this.btnMenuTratamientos_Click);
            // 
            // btnMenuReportes
            // 
            this.btnMenuReportes.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuReportes.Location = new System.Drawing.Point(0, 350);
            this.btnMenuReportes.Name = "btnMenuReportes";
            this.btnMenuReportes.Size = new System.Drawing.Size(200, 50);
            this.btnMenuReportes.TabIndex = 6;
            this.btnMenuReportes.Text = "Reportes";
            this.btnMenuReportes.UseSelectable = true;
            this.btnMenuReportes.Click += new System.EventHandler(this.btnMenuReportes_Click);
            // 
            // btnMenuEntregas
            // 
            this.btnMenuEntregas.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuEntregas.Location = new System.Drawing.Point(0, 300);
            this.btnMenuEntregas.Name = "btnMenuEntregas";
            this.btnMenuEntregas.Size = new System.Drawing.Size(200, 50);
            this.btnMenuEntregas.TabIndex = 5;
            this.btnMenuEntregas.Text = "Entregas";
            this.btnMenuEntregas.UseSelectable = true;
            this.btnMenuEntregas.Click += new System.EventHandler(this.btnMenuEntregas_Click);
            // 
            // btnMenuAlmacen
            // 
            this.btnMenuAlmacen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuAlmacen.Location = new System.Drawing.Point(0, 250);
            this.btnMenuAlmacen.Name = "btnMenuAlmacen";
            this.btnMenuAlmacen.Size = new System.Drawing.Size(200, 50);
            this.btnMenuAlmacen.TabIndex = 4;
            this.btnMenuAlmacen.Text = "Revisión Inventarios";
            this.btnMenuAlmacen.UseSelectable = true;
            this.btnMenuAlmacen.Click += new System.EventHandler(this.btnMenuAlmacen_Click);
            // 
            // btnMenuConsulta
            // 
            this.btnMenuConsulta.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuConsulta.Location = new System.Drawing.Point(0, 200);
            this.btnMenuConsulta.Name = "btnMenuConsulta";
            this.btnMenuConsulta.Size = new System.Drawing.Size(200, 50);
            this.btnMenuConsulta.TabIndex = 3;
            this.btnMenuConsulta.Text = "Consultar Etiquetas";
            this.btnMenuConsulta.UseSelectable = true;
            this.btnMenuConsulta.Click += new System.EventHandler(this.btnMenuConsulta_Click);
            // 
            // btnMenuCorrecciones
            // 
            this.btnMenuCorrecciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuCorrecciones.Location = new System.Drawing.Point(0, 150);
            this.btnMenuCorrecciones.Name = "btnMenuCorrecciones";
            this.btnMenuCorrecciones.Size = new System.Drawing.Size(200, 50);
            this.btnMenuCorrecciones.TabIndex = 8;
            this.btnMenuCorrecciones.Text = "Correcciones de Etiquetas";
            this.btnMenuCorrecciones.UseSelectable = true;
            this.btnMenuCorrecciones.Click += new System.EventHandler(this.btnMenuCorrecciones_Click);
            // 
            // btnMenuCaptura
            // 
            this.btnMenuCaptura.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuCaptura.Location = new System.Drawing.Point(0, 100);
            this.btnMenuCaptura.Name = "btnMenuCaptura";
            this.btnMenuCaptura.Size = new System.Drawing.Size(200, 50);
            this.btnMenuCaptura.TabIndex = 2;
            this.btnMenuCaptura.Text = "Captura de Etiquetas";
            this.btnMenuCaptura.UseSelectable = true;
            this.btnMenuCaptura.Click += new System.EventHandler(this.btnMenuCaptura_Click);
            // 
            // btnMenuJornada
            // 
            this.btnMenuJornada.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuJornada.Location = new System.Drawing.Point(0, 50);
            this.btnMenuJornada.Name = "btnMenuJornada";
            this.btnMenuJornada.Size = new System.Drawing.Size(200, 50);
            this.btnMenuJornada.TabIndex = 1;
            this.btnMenuJornada.Text = "Jornadas";
            this.btnMenuJornada.UseSelectable = true;
            this.btnMenuJornada.Click += new System.EventHandler(this.btnMenuJornada_Click);
            // 
            // btnMenuInicio
            // 
            this.btnMenuInicio.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenuInicio.Location = new System.Drawing.Point(0, 0);
            this.btnMenuInicio.Name = "btnMenuInicio";
            this.btnMenuInicio.Size = new System.Drawing.Size(200, 50);
            this.btnMenuInicio.TabIndex = 0;
            this.btnMenuInicio.Text = "Inicio";
            this.btnMenuInicio.UseSelectable = true;
            // 
            // pnlStatus
            // 
            this.pnlStatus.BackColor = System.Drawing.Color.Transparent;
            this.pnlStatus.Controls.Add(this.lblNotificaciones);
            this.pnlStatus.Controls.Add(this.lblJornada);
            this.pnlStatus.Controls.Add(this.lblPerfil);
            this.pnlStatus.Controls.Add(this.lblUsuario);
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(220, 540);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new System.Drawing.Size(760, 40);
            this.pnlStatus.TabIndex = 1;
            // 
            // lblNotificaciones
            // 
            this.lblNotificaciones.AutoSize = true;
            this.lblNotificaciones.Location = new System.Drawing.Point(650, 10);
            this.lblNotificaciones.Name = "lblNotificaciones";
            this.lblNotificaciones.Size = new System.Drawing.Size(104, 19);
            this.lblNotificaciones.TabIndex = 3;
            this.lblNotificaciones.Text = "Notificaciones: 0";
            this.lblNotificaciones.UseCustomBackColor = true;
            // 
            // lblJornada
            // 
            this.lblJornada.AutoSize = true;
            this.lblJornada.Location = new System.Drawing.Point(400, 10);
            this.lblJornada.Name = "lblJornada";
            this.lblJornada.Size = new System.Drawing.Size(112, 19);
            this.lblJornada.TabIndex = 2;
            this.lblJornada.Text = "Jornada: Sin abrir";
            this.lblJornada.UseCustomBackColor = true;
            // 
            // lblPerfil
            // 
            this.lblPerfil.AutoSize = true;
            this.lblPerfil.Location = new System.Drawing.Point(200, 10);
            this.lblPerfil.Name = "lblPerfil";
            this.lblPerfil.Size = new System.Drawing.Size(63, 19);
            this.lblPerfil.TabIndex = 1;
            this.lblPerfil.Text = "Perfil: ---";
            this.lblPerfil.UseCustomBackColor = true;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(10, 10);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(78, 19);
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
            this.pnlContenido.Size = new System.Drawing.Size(760, 480);
            this.pnlContenido.TabIndex = 2;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlMenu);
            this.Name = "FormPrincipal";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.ResumeLayout(false);

        }

        
    }
}