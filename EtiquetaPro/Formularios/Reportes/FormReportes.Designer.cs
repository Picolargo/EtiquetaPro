namespace EtiquetaPro.Formularios.Reportes
{
    partial class FormReportes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSelector;
        private System.Windows.Forms.Panel pnlReporte;
        private MetroFramework.Controls.MetroLabel lblReporte;
        private System.Windows.Forms.ComboBox cmbReporte;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReportes));
            this.pnlSelector = new System.Windows.Forms.Panel();
            this.lblReporte = new MetroFramework.Controls.MetroLabel();
            this.cmbReporte = new System.Windows.Forms.ComboBox();
            this.pnlReporte = new System.Windows.Forms.Panel();
            this.pnlSelector.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSelector
            // 
            this.pnlSelector.BackColor = System.Drawing.Color.Transparent;
            this.pnlSelector.Controls.Add(this.lblReporte);
            this.pnlSelector.Controls.Add(this.cmbReporte);
            this.pnlSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSelector.Location = new System.Drawing.Point(20, 60);
            this.pnlSelector.Name = "pnlSelector";
            this.pnlSelector.Size = new System.Drawing.Size(1060, 46);
            this.pnlSelector.TabIndex = 0;
            // 
            // lblReporte
            // 
            this.lblReporte.AutoSize = true;
            this.lblReporte.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblReporte.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblReporte.Location = new System.Drawing.Point(0, 10);
            this.lblReporte.Name = "lblReporte";
            this.lblReporte.Size = new System.Drawing.Size(86, 25);
            this.lblReporte.TabIndex = 0;
            this.lblReporte.Text = "Reporte:";
            // 
            // cmbReporte
            // 
            this.cmbReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReporte.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbReporte.Location = new System.Drawing.Point(95, 9);
            this.cmbReporte.Name = "cmbReporte";
            this.cmbReporte.Size = new System.Drawing.Size(420, 28);
            this.cmbReporte.TabIndex = 1;
            // 
            // pnlReporte
            // 
            this.pnlReporte.BackColor = System.Drawing.Color.Transparent;
            this.pnlReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReporte.Location = new System.Drawing.Point(20, 106);
            this.pnlReporte.Name = "pnlReporte";
            this.pnlReporte.Size = new System.Drawing.Size(1060, 524);
            this.pnlReporte.TabIndex = 1;
            // 
            // FormReportes
            // 
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.pnlReporte);
            this.Controls.Add(this.pnlSelector);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "FormReportes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Reportes";
            this.Load += new System.EventHandler(this.FormReportes_Load);
            this.pnlSelector.ResumeLayout(false);
            this.pnlSelector.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
