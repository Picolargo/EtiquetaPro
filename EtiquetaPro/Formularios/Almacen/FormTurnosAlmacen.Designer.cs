namespace EtiquetaPro.Formularios.Almacen
{
    partial class FormTurnosAlmacen
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblInfo;
        private MetroFramework.Controls.MetroGrid gridJornadas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTurnosAlmacen));
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.lblInfo = new MetroFramework.Controls.MetroLabel();
            this.gridJornadas = new MetroFramework.Controls.MetroGrid();
            this.btn_Revisar = new Sunny.UI.UIButton();
            this.btn_Actualizar = new Sunny.UI.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.gridJornadas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(275, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Revisión de Almacén — Turnos";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(20, 95);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(77, 19);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Cargando...";
            // 
            // gridJornadas
            // 
            this.gridJornadas.AllowUserToAddRows = false;
            this.gridJornadas.AllowUserToDeleteRows = false;
            this.gridJornadas.AllowUserToResizeRows = false;
            this.gridJornadas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridJornadas.BackgroundColor = System.Drawing.Color.White;
            this.gridJornadas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridJornadas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridJornadas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridJornadas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridJornadas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridJornadas.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridJornadas.EnableHeadersVisualStyles = false;
            this.gridJornadas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridJornadas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridJornadas.Location = new System.Drawing.Point(20, 130);
            this.gridJornadas.Name = "gridJornadas";
            this.gridJornadas.ReadOnly = true;
            this.gridJornadas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridJornadas.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridJornadas.RowHeadersVisible = false;
            this.gridJornadas.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridJornadas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridJornadas.Size = new System.Drawing.Size(860, 400);
            this.gridJornadas.TabIndex = 2;
            // 
            // btn_Revisar
            // 
            this.btn_Revisar.BackColor = System.Drawing.Color.White;
            this.btn_Revisar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Revisar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Revisar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Revisar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Revisar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Revisar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Revisar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Revisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Revisar.Location = new System.Drawing.Point(20, 542);
            this.btn_Revisar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Revisar.Name = "btn_Revisar";
            this.btn_Revisar.Radius = 0;
            this.btn_Revisar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Revisar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Revisar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Revisar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Revisar.Size = new System.Drawing.Size(165, 35);
            this.btn_Revisar.TabIndex = 10;
            this.btn_Revisar.Text = "Revisar jornada";
            this.btn_Revisar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Revisar.Click += new System.EventHandler(this.btn_Revisar_Click);
            // 
            // btn_Actualizar
            // 
            this.btn_Actualizar.BackColor = System.Drawing.Color.White;
            this.btn_Actualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Actualizar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Actualizar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Actualizar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Actualizar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Actualizar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Actualizar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Actualizar.Location = new System.Drawing.Point(191, 542);
            this.btn_Actualizar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Actualizar.Name = "btn_Actualizar";
            this.btn_Actualizar.Radius = 0;
            this.btn_Actualizar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Actualizar.Size = new System.Drawing.Size(165, 35);
            this.btn_Actualizar.TabIndex = 11;
            this.btn_Actualizar.Text = "Actualizar";
            this.btn_Actualizar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Actualizar.Click += new System.EventHandler(this.btn_Actualizar_Click);
            // 
            // FormTurnosAlmacen
            // 
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btn_Actualizar);
            this.Controls.Add(this.btn_Revisar);
            this.Controls.Add(this.gridJornadas);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormTurnosAlmacen";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Almacén";
            this.Load += new System.EventHandler(this.FormTurnosAlmacen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridJornadas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Revisar;
        private Sunny.UI.UIButton btn_Actualizar;
    }
}