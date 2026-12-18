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
        private MetroFramework.Controls.MetroGrid gridEtiquetas;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormConsultaEtiquetas));
            this.txtFiltroFolio = new MetroFramework.Controls.MetroTextBox();
            this.lblFolio = new MetroFramework.Controls.MetroLabel();
            this.lblLote = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroLote = new MetroFramework.Controls.MetroTextBox();
            this.lblOp = new MetroFramework.Controls.MetroLabel();
            this.txtFiltroOP = new MetroFramework.Controls.MetroTextBox();
            this.gridEtiquetas = new MetroFramework.Controls.MetroGrid();
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.btn_Reimprimir = new Sunny.UI.UIButton();
            this.btn_Limpiar = new Sunny.UI.UIButton();
            this.btn_Buscar = new Sunny.UI.UIButton();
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
            this.gridEtiquetas.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gridEtiquetas_CellFormatting);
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
            // btn_Reimprimir
            // 
            this.btn_Reimprimir.BackColor = System.Drawing.Color.White;
            this.btn_Reimprimir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Reimprimir.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Reimprimir.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Reimprimir.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Reimprimir.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Reimprimir.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Reimprimir.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Reimprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Reimprimir.Location = new System.Drawing.Point(750, 45);
            this.btn_Reimprimir.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Reimprimir.Name = "btn_Reimprimir";
            this.btn_Reimprimir.Radius = 0;
            this.btn_Reimprimir.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Reimprimir.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Reimprimir.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Reimprimir.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Reimprimir.Size = new System.Drawing.Size(120, 40);
            this.btn_Reimprimir.TabIndex = 26;
            this.btn_Reimprimir.Text = "Reimprimir";
            this.btn_Reimprimir.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Reimprimir.Click += new System.EventHandler(this.btn_Reimprimir_Click);
            // 
            // btn_Limpiar
            // 
            this.btn_Limpiar.BackColor = System.Drawing.Color.White;
            this.btn_Limpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Limpiar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Limpiar.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(125)))), ((int)(((byte)(140)))));
            this.btn_Limpiar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(105)))), ((int)(((byte)(120)))));
            this.btn_Limpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Limpiar.Location = new System.Drawing.Point(790, 105);
            this.btn_Limpiar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Limpiar.Name = "btn_Limpiar";
            this.btn_Limpiar.Radius = 0;
            this.btn_Limpiar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(85)))), ((int)(((byte)(100)))));
            this.btn_Limpiar.Size = new System.Drawing.Size(80, 30);
            this.btn_Limpiar.TabIndex = 27;
            this.btn_Limpiar.Text = "Limpiar";
            this.btn_Limpiar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Limpiar.Click += new System.EventHandler(this.btn_Limpiar_Click);
            // 
            // btn_Buscar
            // 
            this.btn_Buscar.BackColor = System.Drawing.Color.White;
            this.btn_Buscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Buscar.FillColor = System.Drawing.Color.DarkOrange;
            this.btn_Buscar.FillColor2 = System.Drawing.Color.DarkOrange;
            this.btn_Buscar.FillDisableColor = System.Drawing.Color.Gainsboro;
            this.btn_Buscar.FillHoverColor = System.Drawing.Color.Orange;
            this.btn_Buscar.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(120)))), ((int)(((byte)(0)))));
            this.btn_Buscar.FillSelectedColor = System.Drawing.Color.DarkOrange;
            this.btn_Buscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Buscar.Location = new System.Drawing.Point(684, 105);
            this.btn_Buscar.MinimumSize = new System.Drawing.Size(1, 1);
            this.btn_Buscar.Name = "btn_Buscar";
            this.btn_Buscar.Radius = 0;
            this.btn_Buscar.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(100)))), ((int)(((byte)(0)))));
            this.btn_Buscar.Size = new System.Drawing.Size(100, 30);
            this.btn_Buscar.TabIndex = 28;
            this.btn_Buscar.Text = "Buscar";
            this.btn_Buscar.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btn_Buscar.Click += new System.EventHandler(this.btn_Buscar_Click);
            // 
            // FormConsultaEtiquetas
            // 
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.btn_Buscar);
            this.Controls.Add(this.btn_Limpiar);
            this.Controls.Add(this.btn_Reimprimir);
            this.Controls.Add(this.gridEtiquetas);
            this.Controls.Add(this.txtFiltroOP);
            this.Controls.Add(this.lblOp);
            this.Controls.Add(this.txtFiltroLote);
            this.Controls.Add(this.lblLote);
            this.Controls.Add(this.txtFiltroFolio);
            this.Controls.Add(this.lblFolio);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormConsultaEtiquetas";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "EtiquetaPro - Consulta";
            this.Load += new System.EventHandler(this.FormConsultaEtiquetas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridEtiquetas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Sunny.UI.UIButton btn_Reimprimir;
        private Sunny.UI.UIButton btn_Limpiar;
        private Sunny.UI.UIButton btn_Buscar;
    }
}