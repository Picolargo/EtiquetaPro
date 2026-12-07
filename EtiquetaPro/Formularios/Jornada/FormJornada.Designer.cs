namespace EtiquetaPro.Formularios.Jornada
{
    partial class FormJornada
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblSubtitulo;
        private MetroFramework.Controls.MetroLabel lblTurno;
        private MetroFramework.Controls.MetroComboBox cmbTurno;
        private System.Windows.Forms.Panel pnlEstado;
        private MetroFramework.Controls.MetroLabel lblEstadoJornada;
        private MetroFramework.Controls.MetroLabel lblDetalleJornada;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormJornada));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblSubtitulo = new MetroFramework.Controls.MetroLabel();
            this.lblTurno = new MetroFramework.Controls.MetroLabel();
            this.cmbTurno = new MetroFramework.Controls.MetroComboBox();
            this.pnlEstado = new System.Windows.Forms.Panel();
            this.lblDetalleJornada = new MetroFramework.Controls.MetroLabel();
            this.lblEstadoJornada = new MetroFramework.Controls.MetroLabel();
            this.btn_ImprimirJornada = new Sunny.UI.UIButton();
            this.btn_Cerrar = new Sunny.UI.UIButton();
            this.btn_AbrirJornada = new Sunny.UI.UIButton();
            this.btn_EditarHorario = new Sunny.UI.UIButton();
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
            // btn_ImprimirJornada
            // 
            this.btn_ImprimirJornada.BackColor = System.Drawing.Color.White;
            this.btn_ImprimirJornada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ImprimirJornada.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_ImprimirJornada.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_ImprimirJornada.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_ImprimirJornada.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_ImprimirJornada.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_ImprimirJornada.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_ImprimirJornada.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ImprimirJornada.Location = new System.Drawing.Point(20, 375);
            this.btn_ImprimirJornada.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_ImprimirJornada.Name = "btn_ImprimirJornada";
            this.btn_ImprimirJornada.Radius = 0;
            this.btn_ImprimirJornada.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ImprimirJornada.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ImprimirJornada.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ImprimirJornada.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_ImprimirJornada.Size = new System.Drawing.Size(138, 35);
            this.btn_ImprimirJornada.TabIndex = 27;
            this.btn_ImprimirJornada.Text = "Imprimir Jornada";
            this.btn_ImprimirJornada.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_ImprimirJornada.Click += new System.EventHandler(this.btn_ImprimirJornada_Click);
            // 
            // btn_Cerrar
            // 
            this.btn_Cerrar.BackColor = System.Drawing.Color.White;
            this.btn_Cerrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Cerrar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_Cerrar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_Cerrar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Cerrar.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(65)))), ((int)(((byte)(55)))));
            this.btn_Cerrar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cerrar.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(40)))));
            this.btn_Cerrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cerrar.Location = new System.Drawing.Point(370, 375);
            this.btn_Cerrar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Cerrar.Name = "btn_Cerrar";
            this.btn_Cerrar.Radius = 0;
            this.btn_Cerrar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cerrar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cerrar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cerrar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cerrar.Size = new System.Drawing.Size(100, 35);
            this.btn_Cerrar.TabIndex = 29;
            this.btn_Cerrar.Text = "Regresar";
            this.btn_Cerrar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cerrar.Click += new System.EventHandler(this.btn_Cerrar_Click);
            // 
            // btn_AbrirJornada
            // 
            this.btn_AbrirJornada.BackColor = System.Drawing.Color.White;
            this.btn_AbrirJornada.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_AbrirJornada.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_AbrirJornada.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_AbrirJornada.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_AbrirJornada.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_AbrirJornada.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_AbrirJornada.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_AbrirJornada.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AbrirJornada.Location = new System.Drawing.Point(350, 124);
            this.btn_AbrirJornada.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_AbrirJornada.Name = "btn_AbrirJornada";
            this.btn_AbrirJornada.Radius = 0;
            this.btn_AbrirJornada.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AbrirJornada.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AbrirJornada.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AbrirJornada.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_AbrirJornada.Size = new System.Drawing.Size(120, 35);
            this.btn_AbrirJornada.TabIndex = 30;
            this.btn_AbrirJornada.Text = "Abrir Jornada";
            this.btn_AbrirJornada.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_AbrirJornada.Click += new System.EventHandler(this.btn_AbrirJornada_Click);
            // 
            // btn_EditarHorario
            // 
            this.btn_EditarHorario.BackColor = System.Drawing.Color.White;
            this.btn_EditarHorario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_EditarHorario.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_EditarHorario.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_EditarHorario.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_EditarHorario.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_EditarHorario.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_EditarHorario.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_EditarHorario.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_EditarHorario.Location = new System.Drawing.Point(350, 165);
            this.btn_EditarHorario.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_EditarHorario.Name = "btn_EditarHorario";
            this.btn_EditarHorario.Radius = 0;
            this.btn_EditarHorario.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarHorario.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarHorario.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarHorario.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_EditarHorario.Size = new System.Drawing.Size(120, 35);
            this.btn_EditarHorario.TabIndex = 31;
            this.btn_EditarHorario.Text = "Editar Horario";
            this.btn_EditarHorario.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_EditarHorario.Click += new System.EventHandler(this.btn_EditarHorario_Click);
            // 
            // FormJornada
            // 
            this.ClientSize = new System.Drawing.Size(500, 430);
            this.Controls.Add(this.btn_EditarHorario);
            this.Controls.Add(this.btn_AbrirJornada);
            this.Controls.Add(this.btn_Cerrar);
            this.Controls.Add(this.btn_ImprimirJornada);
            this.Controls.Add(this.pnlEstado);
            this.Controls.Add(this.cmbTurno);
            this.Controls.Add(this.lblTurno);
            this.Controls.Add(this.lblSubtitulo);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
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
        private Sunny.UI.UIButton btn_ImprimirJornada;
        private Sunny.UI.UIButton btn_Cerrar;
        private Sunny.UI.UIButton btn_AbrirJornada;
        private Sunny.UI.UIButton btn_EditarHorario;
    }
}