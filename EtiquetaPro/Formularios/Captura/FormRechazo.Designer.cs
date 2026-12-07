namespace EtiquetaPro.Formularios.Captura
{
    partial class FormRechazo
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblRazonRechazo;
        private System.Windows.Forms.TextBox txtRazonRechazo;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.TextBox txtUbicacion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRechazo));
            this.lblRazonRechazo = new System.Windows.Forms.Label();
            this.txtRazonRechazo = new System.Windows.Forms.TextBox();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.txtUbicacion = new System.Windows.Forms.TextBox();
            this.btn_Aceptar = new Sunny.UI.UIButton();
            this.btn_Cancelar = new Sunny.UI.UIButton();
            this.SuspendLayout();
            // 
            // lblRazonRechazo
            // 
            this.lblRazonRechazo.AutoSize = true;
            this.lblRazonRechazo.Location = new System.Drawing.Point(22, 20);
            this.lblRazonRechazo.Name = "lblRazonRechazo";
            this.lblRazonRechazo.Size = new System.Drawing.Size(116, 19);
            this.lblRazonRechazo.TabIndex = 0;
            this.lblRazonRechazo.Text = "Razón de rechazo";
            // 
            // txtRazonRechazo
            // 
            this.txtRazonRechazo.AcceptsReturn = true;
            this.txtRazonRechazo.Location = new System.Drawing.Point(26, 47);
            this.txtRazonRechazo.MaxLength = 10000;
            this.txtRazonRechazo.Multiline = true;
            this.txtRazonRechazo.Name = "txtRazonRechazo";
            this.txtRazonRechazo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRazonRechazo.Size = new System.Drawing.Size(512, 110);
            this.txtRazonRechazo.TabIndex = 1;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location = new System.Drawing.Point(22, 178);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(68, 19);
            this.lblUbicacion.TabIndex = 2;
            this.lblUbicacion.Text = "Ubicación";
            // 
            // txtUbicacion
            // 
            this.txtUbicacion.Location = new System.Drawing.Point(26, 205);
            this.txtUbicacion.MaxLength = 200;
            this.txtUbicacion.Name = "txtUbicacion";
            this.txtUbicacion.Size = new System.Drawing.Size(512, 25);
            this.txtUbicacion.TabIndex = 3;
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
            this.btn_Aceptar.Location = new System.Drawing.Point(272, 262);
            this.btn_Aceptar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Aceptar.Name = "btn_Aceptar";
            this.btn_Aceptar.Radius = 0;
            this.btn_Aceptar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Aceptar.Size = new System.Drawing.Size(130, 35);
            this.btn_Aceptar.TabIndex = 26;
            this.btn_Aceptar.Text = "Continuar";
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
            this.btn_Cancelar.Location = new System.Drawing.Point(408, 262);
            this.btn_Cancelar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Cancelar.Name = "btn_Cancelar";
            this.btn_Cancelar.Radius = 0;
            this.btn_Cancelar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(35)))), ((int)(((byte)(25)))));
            this.btn_Cancelar.Size = new System.Drawing.Size(130, 35);
            this.btn_Cancelar.TabIndex = 27;
            this.btn_Cancelar.Text = "Cancelar";
            this.btn_Cancelar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Cancelar.Click += new System.EventHandler(this.btn_Cancelar_Click);
            // 
            // FormRechazo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(564, 320);
            this.Controls.Add(this.btn_Cancelar);
            this.Controls.Add(this.btn_Aceptar);
            this.Controls.Add(this.lblRazonRechazo);
            this.Controls.Add(this.txtRazonRechazo);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.txtUbicacion);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormRechazo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Información del rechazo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Aceptar;
        private Sunny.UI.UIButton btn_Cancelar;
    }
}