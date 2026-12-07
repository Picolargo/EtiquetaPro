namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormDevolucionDialog
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblEtiqueta;
        private MetroFramework.Controls.MetroLabel lblMotivo;
        private MetroFramework.Controls.MetroComboBox cboMotivo;
        private MetroFramework.Controls.MetroLabel lblDetalle;
        private MetroFramework.Controls.MetroLabel lblDetalleRequerido;
        private MetroFramework.Controls.MetroTextBox txtDetalle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDevolucionDialog));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblEtiqueta = new MetroFramework.Controls.MetroLabel();
            this.lblMotivo = new MetroFramework.Controls.MetroLabel();
            this.cboMotivo = new MetroFramework.Controls.MetroComboBox();
            this.lblDetalle = new MetroFramework.Controls.MetroLabel();
            this.lblDetalleRequerido = new MetroFramework.Controls.MetroLabel();
            this.txtDetalle = new MetroFramework.Controls.MetroTextBox();
            this.btn_Aceptar = new Sunny.UI.UIButton();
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
            this.lblTitulo.Size = new System.Drawing.Size(198, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Motivo de devolución";
            // 
            // lblEtiqueta
            // 
            this.lblEtiqueta.AutoSize = true;
            this.lblEtiqueta.Location = new System.Drawing.Point(20, 100);
            this.lblEtiqueta.Name = "lblEtiqueta";
            this.lblEtiqueta.Size = new System.Drawing.Size(81, 19);
            this.lblEtiqueta.TabIndex = 1;
            this.lblEtiqueta.Text = "Etiqueta: ---";
            // 
            // lblMotivo
            // 
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Location = new System.Drawing.Point(20, 140);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(53, 19);
            this.lblMotivo.TabIndex = 2;
            this.lblMotivo.Text = "Motivo:";
            // 
            // cboMotivo
            // 
            this.cboMotivo.FormattingEnabled = true;
            this.cboMotivo.ItemHeight = 23;
            this.cboMotivo.Location = new System.Drawing.Point(20, 165);
            this.cboMotivo.Name = "cboMotivo";
            this.cboMotivo.Size = new System.Drawing.Size(440, 29);
            this.cboMotivo.TabIndex = 3;
            this.cboMotivo.UseSelectable = true;
            this.cboMotivo.SelectedIndexChanged += new System.EventHandler(this.cboMotivo_SelectedIndexChanged);
            // 
            // lblDetalle
            // 
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Location = new System.Drawing.Point(20, 210);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(52, 19);
            this.lblDetalle.TabIndex = 4;
            this.lblDetalle.Text = "Detalle:";
            // 
            // lblDetalleRequerido
            // 
            this.lblDetalleRequerido.AutoSize = true;
            this.lblDetalleRequerido.ForeColor = System.Drawing.Color.Red;
            this.lblDetalleRequerido.Location = new System.Drawing.Point(110, 210);
            this.lblDetalleRequerido.Name = "lblDetalleRequerido";
            this.lblDetalleRequerido.Size = new System.Drawing.Size(75, 19);
            this.lblDetalleRequerido.TabIndex = 5;
            this.lblDetalleRequerido.Text = "(requerido)";
            this.lblDetalleRequerido.Visible = false;
            // 
            // txtDetalle
            // 
            // 
            // 
            // 
            this.txtDetalle.CustomButton.Image = null;
            this.txtDetalle.CustomButton.Location = new System.Drawing.Point(342, 2);
            this.txtDetalle.CustomButton.Name = "";
            this.txtDetalle.CustomButton.Size = new System.Drawing.Size(95, 95);
            this.txtDetalle.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDetalle.CustomButton.TabIndex = 1;
            this.txtDetalle.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDetalle.CustomButton.UseSelectable = true;
            this.txtDetalle.CustomButton.Visible = false;
            this.txtDetalle.Enabled = false;
            this.txtDetalle.Lines = new string[0];
            this.txtDetalle.Location = new System.Drawing.Point(20, 235);
            this.txtDetalle.MaxLength = 32767;
            this.txtDetalle.Multiline = true;
            this.txtDetalle.Name = "txtDetalle";
            this.txtDetalle.PasswordChar = '\0';
            this.txtDetalle.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetalle.SelectedText = "";
            this.txtDetalle.SelectionLength = 0;
            this.txtDetalle.SelectionStart = 0;
            this.txtDetalle.ShortcutsEnabled = true;
            this.txtDetalle.Size = new System.Drawing.Size(440, 100);
            this.txtDetalle.TabIndex = 6;
            this.txtDetalle.UseSelectable = true;
            this.txtDetalle.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDetalle.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btn_Aceptar
            // 
            this.btn_Aceptar.BackColor = System.Drawing.Color.White;
            this.btn_Aceptar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Aceptar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Aceptar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Aceptar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Aceptar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Aceptar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Aceptar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Aceptar.Location = new System.Drawing.Point(20, 355);
            this.btn_Aceptar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Aceptar.Name = "btn_Aceptar";
            this.btn_Aceptar.Radius = 0;
            this.btn_Aceptar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.Size = new System.Drawing.Size(165, 35);
            this.btn_Aceptar.TabIndex = 9;
            this.btn_Aceptar.Text = "Devolver";
            this.btn_Aceptar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Aceptar.Click += new System.EventHandler(this.btn_Aceptar_Click);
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
            this.btn_Cancelar.Location = new System.Drawing.Point(295, 355);
            this.btn_Cancelar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Radius = 0;
            this.btn_Cancelar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.Size = new System.Drawing.Size(165, 35);
            this.btn_Cancelar.TabIndex = 10;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // FormDevolucionDialog
            // 
            this.ClientSize = new System.Drawing.Size(490, 420);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Aceptar);
            this.Controls.Add(this.txtDetalle);
            this.Controls.Add(this.lblDetalleRequerido);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.cboMotivo);
            this.Controls.Add(this.lblMotivo);
            this.Controls.Add(this.lblEtiqueta);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDevolucionDialog";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "Devolución";
            this.Load += new System.EventHandler(this.FormDevolucionDialog_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Aceptar;
        private Sunny.UI.UIButton btn_Cancelar;
    }
}