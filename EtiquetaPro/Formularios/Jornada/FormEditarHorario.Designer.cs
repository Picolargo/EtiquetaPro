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
        private MetroFramework.Controls.MetroButton btnGuardar;
        private MetroFramework.Controls.MetroButton btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblInfoJornada = new MetroFramework.Controls.MetroLabel();
            this.lblHoraFin = new MetroFramework.Controls.MetroLabel();
            this.mtbHoraFin = new System.Windows.Forms.MaskedTextBox();
            this.lblEjemplo = new MetroFramework.Controls.MetroLabel();
            this.btnGuardar = new MetroFramework.Controls.MetroButton();
            this.btnCancelar = new MetroFramework.Controls.MetroButton();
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
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(130, 250);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 35);
            this.btnGuardar.TabIndex = 5;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseSelectable = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Location = new System.Drawing.Point(250, 250);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(100, 35);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseSelectable = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FormEditarHorario
            // 
            this.ClientSize = new System.Drawing.Size(450, 320);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lblEjemplo);
            this.Controls.Add(this.mtbHoraFin);
            this.Controls.Add(this.lblHoraFin);
            this.Controls.Add(this.lblInfoJornada);
            this.Controls.Add(this.lblTitulo);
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
    }
}