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
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(20, 60);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(200, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Consulta de Etiquetas";
            // 
            // lblFolio
            // 
            this.lblFolio.AutoSize = true;
            this.lblFolio.Location = new System.Drawing.Point(20, 110);
            this.lblFolio.Name = "lblFolio";
            this.lblFolio.Size = new System.Drawing.Size(40, 19);
            this.lblFolio.TabIndex = 1;
            this.lblFolio.Text = "Folio:";
            // 
            // txtFiltroFolio
            // 
            this.txtFiltroFolio.Location = new System.Drawing.Point(70, 110);
            this.txtFiltroFolio.Name = "txtFiltroFolio";
            this.txtFiltroFolio.Size = new System.Drawing.Size(150, 23);
            this.txtFiltroFolio.TabIndex = 2;
            // 
            // lblLote
            // 
            this.lblLote.AutoSize = true;
            this.lblLote.Location = new System.Drawing.Point(240, 110);
            this.lblLote.Name = "lblLote";
            this.lblLote.Size = new System.Drawing.Size(40, 19);
            this.lblLote.TabIndex = 3;
            this.lblLote.Text = "Lote:";
            // 
            // txtFiltroLote
            // 
            this.txtFiltroLote.Location = new System.Drawing.Point(290, 110);
            this.txtFiltroLote.Name = "txtFiltroLote";
            this.txtFiltroLote.Size = new System.Drawing.Size(150, 23);
            this.txtFiltroLote.TabIndex = 4;
            // 
            // lblOp
            // 
            this.lblOp.AutoSize = true;
            this.lblOp.Location = new System.Drawing.Point(460, 110);
            this.lblOp.Name = "lblOp";
            this.lblOp.Size = new System.Drawing.Size(30, 19);
            this.lblOp.TabIndex = 5;
            this.lblOp.Text = "OP:";
            // 
            // txtFiltroOP
            // 
            this.txtFiltroOP.Location = new System.Drawing.Point(500, 110);
            this.txtFiltroOP.Name = "txtFiltroOP";
            this.txtFiltroOP.Size = new System.Drawing.Size(150, 23);
            this.txtFiltroOP.TabIndex = 6;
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
            this.gridEtiquetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEtiquetas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridEtiquetas.Location = new System.Drawing.Point(20, 150);
            this.gridEtiquetas.Name = "gridEtiquetas";
            this.gridEtiquetas.ReadOnly = true;
            this.gridEtiquetas.RowHeadersVisible = false;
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
            this.Text = "EtiquetaPro - Consulta";
            this.Load += new System.EventHandler(this.FormConsultaEtiquetas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridEtiquetas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}