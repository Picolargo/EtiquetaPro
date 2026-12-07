namespace EtiquetaPro.Formularios.Jornada
{
    partial class FormEditarHorario
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblInfoJornada;
        private MetroFramework.Controls.MetroLabel lblHoraFin;
        private System.Windows.Forms.MaskedTextBox mtbHoraFin;
        private MetroFramework.Controls.MetroLabel lblEjemplo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEditarHorario));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblInfoJornada = new MetroFramework.Controls.MetroLabel();
            this.lblHoraFin = new MetroFramework.Controls.MetroLabel();
            this.mtbHoraFin = new System.Windows.Forms.MaskedTextBox();
            this.lblEjemplo = new MetroFramework.Controls.MetroLabel();
            this.btn_Guardar = new Sunny.UI.UIButton();
            this.btn_Cancelar = new Sunny.UI.UIButton();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(222, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Modificar Hora de Cierre";
            // 
            // lblInfoJornada
            // 
            this.lblInfoJornada.AutoSize = true;
            this.lblInfoJornada.Location = new System.Drawing.Point(20, 100);
            this.lblInfoJornada.Name = "lblInfoJornada";
            this.lblInfoJornada.Size = new System.Drawing.Size(103, 19);
            this.lblInfoJornada.TabIndex = 1;
            this.lblInfoJornada.Text = "Cargando info...";
            // 
            // lblHoraFin
            // 
            this.lblHoraFin.AutoSize = true;
            this.lblHoraFin.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblHoraFin.Location = new System.Drawing.Point(20, 150);
            this.lblHoraFin.Name = "lblHoraFin";
            this.lblHoraFin.Size = new System.Drawing.Size(171, 19);
            this.lblHoraFin.TabIndex = 2;
            this.lblHoraFin.Text = "Nueva hora de fin (24h):";
            // 
            // mtbHoraFin
            // 
            this.mtbHoraFin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mtbHoraFin.Location = new System.Drawing.Point(20, 180);
            this.mtbHoraFin.Mask = "00:00";
            this.mtbHoraFin.Name = "mtbHoraFin";
            this.mtbHoraFin.Size = new System.Drawing.Size(100, 29);
            this.mtbHoraFin.TabIndex = 3;
            this.mtbHoraFin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblEjemplo
            // 
            this.lblEjemplo.AutoSize = true;
            this.lblEjemplo.Location = new System.Drawing.Point(130, 186);
            this.lblEjemplo.Name = "lblEjemplo";
            this.lblEjemplo.Size = new System.Drawing.Size(263, 19);
            this.lblEjemplo.TabIndex = 4;
            this.lblEjemplo.Text = "Ejemplo: 18:30 (6:30 PM) o 23:45 (11:45 PM)";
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
            this.btn_Guardar.Location = new System.Drawing.Point(142, 250);
            this.btn_Guardar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Guardar.Name = "btn_Guardar";
            this.btn_Guardar.Radius = 0;
            this.btn_Guardar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.Size = new System.Drawing.Size(100, 35);
            this.btn_Guardar.TabIndex = 26;
            this.btn_Guardar.Text = "Guardar";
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
            this.btn_Cancelar.Location = new System.Drawing.Point(248, 250);
            this.btn_Cancelar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Radius = 0;
            this.btn_Cancelar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.Size = new System.Drawing.Size(100, 35);
            this.btn_Cancelar.TabIndex = 28;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // FormEditarHorario
            // 
            this.ClientSize = new System.Drawing.Size(450, 320);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Guardar);
            this.Controls.Add(this.lblEjemplo);
            this.Controls.Add(this.mtbHoraFin);
            this.Controls.Add(this.lblHoraFin);
            this.Controls.Add(this.lblInfoJornada);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEditarHorario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Editar Horario";
            this.Load += new System.EventHandler(this.FormEditarHorario_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Guardar;
        private Sunny.UI.UIButton btn_Cancelar;
    }
}