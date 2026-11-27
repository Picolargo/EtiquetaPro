namespace EtiquetaPro.Formularios.Jornada
{
    partial class FormJornada
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblSubtitulo;
        private MetroFramework.Controls.MetroLabel lblTurno;
        private MetroFramework.Controls.MetroComboBox cmbTurno;
        private MetroFramework.Controls.MetroButton btnAbrirJornada;
        private System.Windows.Forms.Panel pnlEstado;
        private MetroFramework.Controls.MetroLabel lblEstadoJornada;
        private MetroFramework.Controls.MetroLabel lblDetalleJornada;
        private MetroFramework.Controls.MetroButton btnCerrar;
        private MetroFramework.Controls.MetroButton btnEditarHorario;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblSubtitulo = new MetroFramework.Controls.MetroLabel();
            this.lblTurno = new MetroFramework.Controls.MetroLabel();
            this.cmbTurno = new MetroFramework.Controls.MetroComboBox();
            this.btnAbrirJornada = new MetroFramework.Controls.MetroButton();
            this.pnlEstado = new System.Windows.Forms.Panel();
            this.lblDetalleJornada = new MetroFramework.Controls.MetroLabel();
            this.lblEstadoJornada = new MetroFramework.Controls.MetroLabel();
            this.btnCerrar = new MetroFramework.Controls.MetroButton();
            this.btnEditarHorario = new MetroFramework.Controls.MetroButton();
            this.btnImprimirJornada = new MetroFramework.Controls.MetroButton();
            this.pnlEstado.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(182, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Control de Jornadas";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 90);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(285, 19);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Selecciona un turno para abrir el día operativo.";
            // 
            // lblTurno
            // 
            this.lblTurno.AutoSize = true;
            this.lblTurno.Location = new System.Drawing.Point(20, 140);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Size = new System.Drawing.Size(44, 19);
            this.lblTurno.TabIndex = 2;
            this.lblTurno.Text = "Turno:";
            // 
            // cmbTurno
            // 
            this.cmbTurno.FormattingEnabled = true;
            this.cmbTurno.ItemHeight = 23;
            this.cmbTurno.Location = new System.Drawing.Point(90, 140);
            this.cmbTurno.Name = "cmbTurno";
            this.cmbTurno.Size = new System.Drawing.Size(250, 29);
            this.cmbTurno.TabIndex = 3;
            this.cmbTurno.UseSelectable = true;
            // 
            // btnAbrirJornada
            // 
            this.btnAbrirJornada.Location = new System.Drawing.Point(350, 140);
            this.btnAbrirJornada.Name = "btnAbrirJornada";
            this.btnAbrirJornada.Size = new System.Drawing.Size(120, 30);
            this.btnAbrirJornada.TabIndex = 4;
            this.btnAbrirJornada.Text = "Abrir Jornada";
            this.btnAbrirJornada.UseSelectable = true;
            this.btnAbrirJornada.Click += new System.EventHandler(this.btnAbrirJornada_Click);
            // 
            // pnlEstado
            // 
            this.pnlEstado.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEstado.Controls.Add(this.lblDetalleJornada);
            this.pnlEstado.Controls.Add(this.lblEstadoJornada);
            this.pnlEstado.Location = new System.Drawing.Point(20, 210);
            this.pnlEstado.Name = "pnlEstado";
            this.pnlEstado.Size = new System.Drawing.Size(450, 150);
            this.pnlEstado.TabIndex = 5;
            // 
            // lblDetalleJornada
            // 
            this.lblDetalleJornada.AutoSize = true;
            this.lblDetalleJornada.Location = new System.Drawing.Point(15, 50);
            this.lblDetalleJornada.Name = "lblDetalleJornada";
            this.lblDetalleJornada.Size = new System.Drawing.Size(151, 19);
            this.lblDetalleJornada.TabIndex = 1;
            this.lblDetalleJornada.Text = "Cargando información...";
            this.lblDetalleJornada.UseCustomBackColor = true;
            // 
            // lblEstadoJornada
            // 
            this.lblEstadoJornada.AutoSize = true;
            this.lblEstadoJornada.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblEstadoJornada.Location = new System.Drawing.Point(15, 15);
            this.lblEstadoJornada.Name = "lblEstadoJornada";
            this.lblEstadoJornada.Size = new System.Drawing.Size(153, 19);
            this.lblEstadoJornada.TabIndex = 0;
            this.lblEstadoJornada.Text = "Consultando estado...";
            this.lblEstadoJornada.UseCustomBackColor = true;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(360, 380);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(110, 30);
            this.btnCerrar.TabIndex = 6;
            this.btnCerrar.Text = "Regresar";
            this.btnCerrar.UseSelectable = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnEditarHorario
            // 
            this.btnEditarHorario.Location = new System.Drawing.Point(350, 175);
            this.btnEditarHorario.Name = "btnEditarHorario";
            this.btnEditarHorario.Size = new System.Drawing.Size(120, 30);
            this.btnEditarHorario.TabIndex = 7;
            this.btnEditarHorario.Text = "Editar Horario";
            this.btnEditarHorario.UseSelectable = true;
            this.btnEditarHorario.Click += new System.EventHandler(this.btnEditarHorario_Click);
            // 
            // btnImprimirJornada
            // 
            this.btnImprimirJornada.Enabled = false;
            this.btnImprimirJornada.Location = new System.Drawing.Point(20, 380);
            this.btnImprimirJornada.Name = "btnImprimirJornada";
            this.btnImprimirJornada.Size = new System.Drawing.Size(110, 30);
            this.btnImprimirJornada.TabIndex = 8;
            this.btnImprimirJornada.Text = "Imprimir Jornada";
            this.btnImprimirJornada.UseSelectable = true;
            this.btnImprimirJornada.Click += new System.EventHandler(this.btnImprimirJornada_Click);
            // 
            // FormJornada
            // 
            this.ClientSize = new System.Drawing.Size(500, 430);
            this.Controls.Add(this.btnImprimirJornada);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.pnlEstado);
            this.Controls.Add(this.btnAbrirJornada);
            this.Controls.Add(this.cmbTurno);
            this.Controls.Add(this.lblTurno);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnEditarHorario);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormJornada";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Jornadas";
            this.Load += new System.EventHandler(this.FormJornada_Load);
            this.pnlEstado.ResumeLayout(false);
            this.pnlEstado.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private MetroFramework.Controls.MetroButton btnImprimirJornada;
    }
}