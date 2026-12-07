namespace EtiquetaPro.Formularios.Administracion
{
    partial class FormMotivoDialog
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblCodigo;
        private MetroFramework.Controls.MetroTextBox txtCodigo;
        private MetroFramework.Controls.MetroLabel lblNombre;
        private MetroFramework.Controls.MetroTextBox txtNombre;
        private MetroFramework.Controls.MetroCheckBox chkRequiereDetalle;
        private MetroFramework.Controls.MetroCheckBox chkEsDefault;
        private MetroFramework.Controls.MetroCheckBox chkActivo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMotivoDialog));
            this.lblCodigo = new MetroFramework.Controls.MetroLabel();
            this.txtCodigo = new MetroFramework.Controls.MetroTextBox();
            this.lblNombre = new MetroFramework.Controls.MetroLabel();
            this.txtNombre = new MetroFramework.Controls.MetroTextBox();
            this.chkRequiereDetalle = new MetroFramework.Controls.MetroCheckBox();
            this.chkEsDefault = new MetroFramework.Controls.MetroCheckBox();
            this.chkActivo = new MetroFramework.Controls.MetroCheckBox();
            this.btn_Cancelar = new Sunny.UI.UIButton();
            this.btn_Guardar = new Sunny.UI.UIButton();
            this.SuspendLayout();
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(20, 60);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(56, 19);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            // 
            // 
            // 
            this.txtCodigo.CustomButton.Image = null;
            this.txtCodigo.CustomButton.Location = new System.Drawing.Point(228, 1);
            this.txtCodigo.CustomButton.Name = "";
            this.txtCodigo.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtCodigo.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtCodigo.CustomButton.TabIndex = 1;
            this.txtCodigo.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtCodigo.CustomButton.UseSelectable = true;
            this.txtCodigo.CustomButton.Visible = false;
            this.txtCodigo.Lines = new string[0];
            this.txtCodigo.Location = new System.Drawing.Point(100, 60);
            this.txtCodigo.MaxLength = 32767;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.PasswordChar = '\0';
            this.txtCodigo.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtCodigo.SelectedText = "";
            this.txtCodigo.SelectionLength = 0;
            this.txtCodigo.SelectionStart = 0;
            this.txtCodigo.ShortcutsEnabled = true;
            this.txtCodigo.Size = new System.Drawing.Size(250, 23);
            this.txtCodigo.TabIndex = 1;
            this.txtCodigo.UseSelectable = true;
            this.txtCodigo.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtCodigo.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(20, 100);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(62, 19);
            this.lblNombre.TabIndex = 2;
            this.lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            // 
            // 
            // 
            this.txtNombre.CustomButton.Image = null;
            this.txtNombre.CustomButton.Location = new System.Drawing.Point(228, 1);
            this.txtNombre.CustomButton.Name = "";
            this.txtNombre.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtNombre.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtNombre.CustomButton.TabIndex = 1;
            this.txtNombre.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtNombre.CustomButton.UseSelectable = true;
            this.txtNombre.CustomButton.Visible = false;
            this.txtNombre.Lines = new string[0];
            this.txtNombre.Location = new System.Drawing.Point(100, 100);
            this.txtNombre.MaxLength = 32767;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.PasswordChar = '\0';
            this.txtNombre.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtNombre.SelectedText = "";
            this.txtNombre.SelectionLength = 0;
            this.txtNombre.SelectionStart = 0;
            this.txtNombre.ShortcutsEnabled = true;
            this.txtNombre.Size = new System.Drawing.Size(250, 23);
            this.txtNombre.TabIndex = 3;
            this.txtNombre.UseSelectable = true;
            this.txtNombre.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtNombre.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // chkRequiereDetalle
            // 
            this.chkRequiereDetalle.AutoSize = true;
            this.chkRequiereDetalle.Location = new System.Drawing.Point(100, 140);
            this.chkRequiereDetalle.Name = "chkRequiereDetalle";
            this.chkRequiereDetalle.Size = new System.Drawing.Size(108, 15);
            this.chkRequiereDetalle.TabIndex = 4;
            this.chkRequiereDetalle.Text = "Requiere Detalle";
            this.chkRequiereDetalle.UseSelectable = true;
            // 
            // chkEsDefault
            // 
            this.chkEsDefault.AutoSize = true;
            this.chkEsDefault.Location = new System.Drawing.Point(100, 170);
            this.chkEsDefault.Name = "chkEsDefault";
            this.chkEsDefault.Size = new System.Drawing.Size(140, 15);
            this.chkEsDefault.TabIndex = 5;
            this.chkEsDefault.Text = "Es Motivo por Defecto";
            this.chkEsDefault.UseSelectable = true;
            // 
            // chkActivo
            // 
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Location = new System.Drawing.Point(100, 200);
            this.chkActivo.Name = "chkActivo";
            this.chkActivo.Size = new System.Drawing.Size(57, 15);
            this.chkActivo.TabIndex = 6;
            this.chkActivo.Text = "Activo";
            this.chkActivo.UseSelectable = true;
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
            this.btn_Cancelar.Location = new System.Drawing.Point(260, 240);
            this.btn_Cancelar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Radius = 0;
            this.btn_Cancelar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.Size = new System.Drawing.Size(90, 35);
            this.btn_Cancelar.TabIndex = 12;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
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
            this.btn_Guardar.Location = new System.Drawing.Point(100, 240);
            this.btn_Guardar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Guardar.Name = "btn_Guardar";
            this.btn_Guardar.Radius = 0;
            this.btn_Guardar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Guardar.Size = new System.Drawing.Size(90, 35);
            this.btn_Guardar.TabIndex = 11;
            this.btn_Guardar.Text = "Guardar";
            this.btn_Guardar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Guardar.Click += new System.EventHandler(this.btn_Guardar_Click);
            // 
            // FormMotivoDialog
            // 
            this.ClientSize = new System.Drawing.Size(380, 300);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Guardar);
            this.Controls.Add(this.chkActivo);
            this.Controls.Add(this.chkEsDefault);
            this.Controls.Add(this.chkRequiereDetalle);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblCodigo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMotivoDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Cancelar;
        private Sunny.UI.UIButton btn_Guardar;
    }
}