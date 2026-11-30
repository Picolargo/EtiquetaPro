namespace EtiquetaPro.Formularios.Captura
{
    partial class FormRechazo
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblRazonRechazo;
        private System.Windows.Forms.TextBox txtRazonRechazo;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.TextBox txtUbicacion;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;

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
            this.lblRazonRechazo = new System.Windows.Forms.Label();
            this.txtRazonRechazo = new System.Windows.Forms.TextBox();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.txtUbicacion = new System.Windows.Forms.TextBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblRazonRechazo
            this.lblRazonRechazo.AutoSize = true;
            this.lblRazonRechazo.Location =
                new System.Drawing.Point(22, 20);
            this.lblRazonRechazo.Name = "lblRazonRechazo";
            this.lblRazonRechazo.Size =
                new System.Drawing.Size(120, 19);
            this.lblRazonRechazo.TabIndex = 0;
            this.lblRazonRechazo.Text = "Razón de rechazo";

            // txtRazonRechazo
            this.txtRazonRechazo.AcceptsReturn = true;
            this.txtRazonRechazo.Location =
                new System.Drawing.Point(26, 47);
            this.txtRazonRechazo.MaxLength = 10000;
            this.txtRazonRechazo.Multiline = true;
            this.txtRazonRechazo.Name = "txtRazonRechazo";
            this.txtRazonRechazo.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;
            this.txtRazonRechazo.Size =
                new System.Drawing.Size(512, 110);
            this.txtRazonRechazo.TabIndex = 1;

            // lblUbicacion
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.Location =
                new System.Drawing.Point(22, 178);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size =
                new System.Drawing.Size(70, 19);
            this.lblUbicacion.TabIndex = 2;
            this.lblUbicacion.Text = "Ubicación";

            // txtUbicacion
            this.txtUbicacion.Location =
                new System.Drawing.Point(26, 205);
            this.txtUbicacion.MaxLength = 200;
            this.txtUbicacion.Name = "txtUbicacion";
            this.txtUbicacion.Size =
                new System.Drawing.Size(512, 25);
            this.txtUbicacion.TabIndex = 3;

            // btnAceptar
            this.btnAceptar.Location =
                new System.Drawing.Point(270, 262);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size =
                new System.Drawing.Size(130, 36);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Continuar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click +=
                new System.EventHandler(this.btnAceptar_Click);

            // btnCancelar
            this.btnCancelar.DialogResult =
                System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location =
                new System.Drawing.Point(408, 262);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size =
                new System.Drawing.Size(130, 36);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;

            // FormRechazo
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(564, 320);
            this.Controls.Add(this.lblRazonRechazo);
            this.Controls.Add(this.txtRazonRechazo);
            this.Controls.Add(this.lblUbicacion);
            this.Controls.Add(this.txtUbicacion);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCancelar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormRechazo";
            this.ShowInTaskbar = false;
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Información del rechazo";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}