namespace EtiquetaPro.Formularios.Consulta
{
    partial class FormConsultaEtiquetas
    {
        private System.ComponentModel.IContainer components = null;
        private MetroFramework.Controls.MetroTextBox txtFiltroFolio;
        private MetroFramework.Controls.MetroLabel lblFolio;
        private MetroFramework.Controls.MetroLabel lblLote;
        private MetroFramework.Controls.MetroTextBox txtFiltroLote;
        private MetroFramework.Controls.MetroLabel lblOp;
        private MetroFramework.Controls.MetroTextBox txtFiltroOP;
        private MetroFramework.Controls.MetroButton btnBuscar;
        private MetroFramework.Controls.MetroButton btnLimpiar;
        private MetroFramework.Controls.MetroGrid gridEtiquetas;
        private MetroFramework.Controls.MetroButton btnReimprimir;
        private MetroFramework.Controls.MetroLabel lblTitulo;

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
            this.txtFiltroFolio = new MetroFramework.Controls.MetroTextBox();
            this.lblFolio = new MetroFramework.Controls.MetroLabel();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroLote = new MetroFramework.Controls.MetroTextBox();
            this.lblOp = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroOP = new MetroFramework.Controls.MetroTextBox();
            this.btnBuscar = new MetroFramework.Controls.MetroButton();
            this.btnLimpiar = new MetroFramework.Controls.MetroButton();
            this.gridEtiquetas = new MetroFramework.Controls.MetroGrid();
            this.btnReimprimir = new MetroFramework.Controls.MetroButton();
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            ((System.ComponentModel.ISupportInitialize)(this.gridEtiquetas)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFiltroFolio
            // 
            // 
            // 
            // 
            this.txtFiltroFolio.CustomButton.Image = null;
            this.txtFiltroFolio.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtFiltroFolio.CustomButton.Name = "";
            this.txtFiltroFolio.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFiltroFolio.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroFolio.CustomButton.TabIndex = 1;
            this.txtFiltroFolio.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroFolio.CustomButton.UseSelectable = true;
            this.txtFiltroFolio.CustomButton.Visible = false;
            this.txtFiltroFolio.Lines = new string[0];
            this.txtFiltroFolio.Location = new System.Drawing.Point(70, 110);
            this.txtFiltroFolio.MaxLength = 32767;
            this.txtFiltroFolio.Name = "txtFiltroFolio";
            this.txtFiltroFolio.PasswordChar = '\0';
            this.txtFiltroFolio.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroFolio.SelectedText = "";
            this.txtFiltroFolio.SelectionLength = 0;
            this.txtFiltroFolio.SelectionStart = 0;
            this.txtFiltroFolio.ShortcutsEnabled = true;
            this.txtFiltroFolio.Size = new System.Drawing.Size(150, 23);
            this.txtFiltroFolio.TabIndex = 2;
            this.txtFiltroFolio.UseSelectable = true;
            this.txtFiltroFolio.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroFolio.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblFolio
            // 
            this.lblFolio.AutoSize = true;
            this.lblFolio.Location = new System.Drawing.Point(20, 110);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(41, 19);
            this.lblFolio.TabIndex = 1;
            this.lblFolio.Text = "Folio:";
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(240, 110);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(37, 19);
            this.lblLote.TabIndex = 3;
            this.lblLote.Text = "Lote:";
            // 
            // txtFiltroLote
            // 
            // 
            // 
            // 
            this.txtFiltroLote.CustomButton.Image = null;
            this.txtFiltroLote.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtFiltroLote.CustomButton.Name = "";
            this.txtFiltroLote.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFiltroLote.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroLote.CustomButton.TabIndex = 1;
            this.txtFiltroLote.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroLote.CustomButton.UseSelectable = true;
            this.txtFiltroLote.CustomButton.Visible = false;
            this.txtFiltroLote.Lines = new string[0];
            this.txtFiltroLote.Location = new System.Drawing.Point(290, 110);
            this.txtFiltroLote.MaxLength = 32767;
            this.txtFiltroLote.Name = "txtFiltroLote";
            this.txtFiltroLote.PasswordChar = '\0';
            this.txtFiltroLote.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroLote.SelectedText = "";
            this.txtFiltroLote.SelectionLength = 0;
            this.txtFiltroLote.SelectionStart = 0;
            this.txtFiltroLote.ShortcutsEnabled = true;
            this.txtFiltroLote.Size = new System.Drawing.Size(150, 23);
            this.txtFiltroLote.TabIndex = 4;
            this.txtFiltroLote.UseSelectable = true;
            this.txtFiltroLote.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroLote.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // lblOp
            // 
            this.lblOp.AutoSize = true;
            this.lblOp.Location = new System.Drawing.Point(460, 110);
            this.lblOp.Name = "lblOp";
            this.lblOp.Size = new System.Drawing.Size(31, 19);
            this.lblOp.TabIndex = 5;
            this.lblOp.Text = "OP:";
            // 
            // txtFiltroOP
            // 
            // 
            // 
            // 
            this.txtFiltroOP.CustomButton.Image = null;
            this.txtFiltroOP.CustomButton.Location = new System.Drawing.Point(128, 1);
            this.txtFiltroOP.CustomButton.Name = "";
            this.txtFiltroOP.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtFiltroOP.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtFiltroOP.CustomButton.TabIndex = 1;
            this.txtFiltroOP.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtFiltroOP.CustomButton.UseSelectable = true;
            this.txtFiltroOP.CustomButton.Visible = false;
            this.txtFiltroOP.Lines = new string[0];
            this.txtFiltroOP.Location = new System.Drawing.Point(500, 110);
            this.txtFiltroOP.MaxLength = 32767;
            this.txtFiltroOP.Name = "txtFiltroOP";
            this.txtFiltroOP.PasswordChar = '\0';
            this.txtFiltroOP.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtFiltroOP.SelectedText = "";
            this.txtFiltroOP.SelectionLength = 0;
            this.txtFiltroOP.SelectionStart = 0;
            this.txtFiltroOP.ShortcutsEnabled = true;
            this.txtFiltroOP.Size = new System.Drawing.Size(150, 23);
            this.txtFiltroOP.TabIndex = 6;
            this.txtFiltroOP.UseSelectable = true;
            this.txtFiltroOP.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtFiltroOP.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(680, 105);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 30);
            this.btnBuscar.TabIndex = 7;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseSelectable = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(790, 105);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(80, 30);
            this.btnLimpiar.TabIndex = 8;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseSelectable = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // gridEtiquetas
            // 
            this.gridEtiquetas.AllowUserToAddRows = false;
            this.gridEtiquetas.AllowUserToDeleteRows = false;
            this.gridEtiquetas.AllowUserToResizeRows = false;
            this.gridEtiquetas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEtiquetas.BackgroundColor = System.Drawing.Color.White;
            this.gridEtiquetas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEtiquetas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridEtiquetas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEtiquetas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridEtiquetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridEtiquetas.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridEtiquetas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridEtiquetas.EnableHeadersVisualStyles = false;
            this.gridEtiquetas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridEtiquetas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridEtiquetas.Location = new System.Drawing.Point(20, 150);
            this.gridEtiquetas.Name = "gridEtiquetas";
            this.gridEtiquetas.ReadOnly = true;
            this.gridEtiquetas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridEtiquetas.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridEtiquetas.RowHeadersVisible = false;
            this.gridEtiquetas.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridEtiquetas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEtiquetas.Size = new System.Drawing.Size(860, 430);
            this.gridEtiquetas.TabIndex = 9;
            // 
            // btnReimprimir
            // 
            this.btnReimprimir.FontSize = MetroFramework.MetroButtonSize.Medium;
            this.btnReimprimir.Location = new System.Drawing.Point(750, 50);
            this.btnReimprimir.Name = "btnReimprimir";
            this.btnReimprimir.Size = new System.Drawing.Size(120, 40);
            this.btnReimprimir.TabIndex = 10;
            this.btnReimprimir.Text = "Reimprimir";
            this.btnReimprimir.UseSelectable = true;
            this.btnReimprimir.Click += new System.EventHandler(this.btnReimprimir_Click);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(196, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Consulta de Etiquetas";
            // 
            // FormConsultaEtiquetas
            // 
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btnReimprimir);
            this.Controls.Add(this.gridEtiquetas);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtFiltroOP);
            this.Controls.Add(this.lblOp);
            this.Controls.Add(this.txtFiltroLote);
            this.Controls.Add(this.lblLote);
            this.Controls.Add(this.txtFiltroFolio);
            this.Controls.Add(this.lblFolio);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormConsultaEtiquetas";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Consulta";
            this.Load += new System.EventHandler(this.FormConsultaEtiquetas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridEtiquetas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}