namespace EtiquetaPro.Formularios.Captura
{
    partial class FormRechazo
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblRazonRechazo;
        private System.Windows.Forms.TextBox txtRazonRechazo;
        private System.Windows.Forms.Label lblTratamiento;
        private System.Windows.Forms.TextBox txtTratamiento;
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
            this.lblTratamiento = new System.Windows.Forms.Label();
            this.txtTratamiento = new System.Windows.Forms.TextBox();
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

            // lblTratamiento
            this.lblTratamiento.AutoSize = true;
            this.lblTratamiento.Location =
                new System.Drawing.Point(22, 178);
            this.lblTratamiento.Name = "lblTratamiento";
            this.lblTratamiento.Size =
                new System.Drawing.Size(85, 19);
            this.lblTratamiento.TabIndex = 2;
            this.lblTratamiento.Text = "Tratamiento";

            // txtTratamiento
            this.txtTratamiento.AcceptsReturn = true;
            this.txtTratamiento.Location =
                new System.Drawing.Point(26, 205);
            this.txtTratamiento.MaxLength = 10000;
            this.txtTratamiento.Multiline = true;
            this.txtTratamiento.Name = "txtTratamiento";
            this.txtTratamiento.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;
            this.txtTratamiento.Size =
                new System.Drawing.Size(512, 110);
            this.txtTratamiento.TabIndex = 3;

            // btnAceptar
            this.btnAceptar.Location =
                new System.Drawing.Point(270, 337);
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
                new System.Drawing.Point(408, 337);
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
            this.ClientSize = new System.Drawing.Size(564, 395);
            this.Controls.Add(this.lblRazonRechazo);
            this.Controls.Add(this.txtRazonRechazo);
            this.Controls.Add(this.lblTratamiento);
            this.Controls.Add(this.txtTratamiento);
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