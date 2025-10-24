namespace Grupo1_T2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox G1_txtNombre;
        private System.Windows.Forms.TextBox G1_txtCategoria;
        private System.Windows.Forms.TextBox G1_txtPrecio;
        private System.Windows.Forms.TextBox G1_txtCantidad;
        private System.Windows.Forms.Button G1_btnAgregar;

        private System.Windows.Forms.TextBox G1_txtBuscar;
        private System.Windows.Forms.Button G1_btnBuscar;
        private System.Windows.Forms.Button G1_btnOrdenAsc;
        private System.Windows.Forms.Button G1_btnOrdenDesc;
        private System.Windows.Forms.Button G1_btnMostrarTodo;

        private System.Windows.Forms.ListBox G1_lstProductos;

        private System.Windows.Forms.TextBox G1_txtCategoriaStock;
        private System.Windows.Forms.Button G1_btnStock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.G1_txtNombre = new System.Windows.Forms.TextBox();
            this.G1_txtCategoria = new System.Windows.Forms.TextBox();
            this.G1_txtPrecio = new System.Windows.Forms.TextBox();
            this.G1_txtCantidad = new System.Windows.Forms.TextBox();
            this.G1_btnAgregar = new System.Windows.Forms.Button();
            this.G1_txtBuscar = new System.Windows.Forms.TextBox();
            this.G1_btnBuscar = new System.Windows.Forms.Button();
            this.G1_btnOrdenAsc = new System.Windows.Forms.Button();
            this.G1_btnOrdenDesc = new System.Windows.Forms.Button();
            this.G1_btnMostrarTodo = new System.Windows.Forms.Button();
            this.G1_lstProductos = new System.Windows.Forms.ListBox();
            this.G1_txtCategoriaStock = new System.Windows.Forms.TextBox();
            this.G1_btnStock = new System.Windows.Forms.Button();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(180, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(276, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Inventario Electrónicos - Grupo 1 (G1)";
            // 
            // G1_txtNombre
            // 
            this.G1_txtNombre.Location = new System.Drawing.Point(20, 40);
            this.G1_txtNombre.Name = "G1_txtNombre";
            this.G1_txtNombre.Size = new System.Drawing.Size(140, 20);
            this.G1_txtNombre.TabIndex = 1;
            // 
            // G1_txtCategoria
            // 
            this.G1_txtCategoria.Location = new System.Drawing.Point(170, 40);
            this.G1_txtCategoria.Name = "G1_txtCategoria";
            this.G1_txtCategoria.Size = new System.Drawing.Size(120, 20);
            this.G1_txtCategoria.TabIndex = 2;
            // 
            // G1_txtPrecio
            // 
            this.G1_txtPrecio.Location = new System.Drawing.Point(300, 40);
            this.G1_txtPrecio.Name = "G1_txtPrecio";
            this.G1_txtPrecio.Size = new System.Drawing.Size(80, 20);
            this.G1_txtPrecio.TabIndex = 3;
            // 
            // G1_txtCantidad
            // 
            this.G1_txtCantidad.Location = new System.Drawing.Point(390, 40);
            this.G1_txtCantidad.Name = "G1_txtCantidad";
            this.G1_txtCantidad.Size = new System.Drawing.Size(80, 20);
            this.G1_txtCantidad.TabIndex = 4;
            // 
            // G1_btnAgregar
            // 
            this.G1_btnAgregar.Location = new System.Drawing.Point(490, 38);
            this.G1_btnAgregar.Name = "G1_btnAgregar";
            this.G1_btnAgregar.Size = new System.Drawing.Size(100, 26);
            this.G1_btnAgregar.TabIndex = 5;
            this.G1_btnAgregar.Text = "Agregar";
            this.G1_btnAgregar.UseVisualStyleBackColor = true;
            this.G1_btnAgregar.Click += new System.EventHandler(this.G1_btnAgregar_Click);
            // 
            // G1_txtBuscar
            // 
            this.G1_txtBuscar.Location = new System.Drawing.Point(20, 80);
            this.G1_txtBuscar.Name = "G1_txtBuscar";
            this.G1_txtBuscar.Size = new System.Drawing.Size(200, 20);
            this.G1_txtBuscar.TabIndex = 6;
            // 
            // G1_btnBuscar
            // 
            this.G1_btnBuscar.Location = new System.Drawing.Point(230, 78);
            this.G1_btnBuscar.Name = "G1_btnBuscar";
            this.G1_btnBuscar.Size = new System.Drawing.Size(80, 26);
            this.G1_btnBuscar.TabIndex = 7;
            this.G1_btnBuscar.Text = "Buscar";
            this.G1_btnBuscar.UseVisualStyleBackColor = true;
            this.G1_btnBuscar.Click += new System.EventHandler(this.G1_btnBuscar_Click);
            // 
            // G1_btnOrdenAsc
            // 
            this.G1_btnOrdenAsc.Location = new System.Drawing.Point(320, 78);
            this.G1_btnOrdenAsc.Name = "G1_btnOrdenAsc";
            this.G1_btnOrdenAsc.Size = new System.Drawing.Size(80, 26);
            this.G1_btnOrdenAsc.TabIndex = 8;
            this.G1_btnOrdenAsc.Text = "Precio ↑";
            this.G1_btnOrdenAsc.UseVisualStyleBackColor = true;
            this.G1_btnOrdenAsc.Click += new System.EventHandler(this.G1_btnOrdenAsc_Click);
            // 
            // G1_btnOrdenDesc
            // 
            this.G1_btnOrdenDesc.Location = new System.Drawing.Point(410, 78);
            this.G1_btnOrdenDesc.Name = "G1_btnOrdenDesc";
            this.G1_btnOrdenDesc.Size = new System.Drawing.Size(80, 26);
            this.G1_btnOrdenDesc.TabIndex = 9;
            this.G1_btnOrdenDesc.Text = "Precio ↓";
            this.G1_btnOrdenDesc.UseVisualStyleBackColor = true;
            this.G1_btnOrdenDesc.Click += new System.EventHandler(this.G1_btnOrdenDesc_Click);
            // 
            // G1_btnMostrarTodo
            // 
            this.G1_btnMostrarTodo.Location = new System.Drawing.Point(500, 78);
            this.G1_btnMostrarTodo.Name = "G1_btnMostrarTodo";
            this.G1_btnMostrarTodo.Size = new System.Drawing.Size(90, 26);
            this.G1_btnMostrarTodo.TabIndex = 10;
            this.G1_btnMostrarTodo.Text = "Mostrar todo";
            this.G1_btnMostrarTodo.UseVisualStyleBackColor = true;
            this.G1_btnMostrarTodo.Click += new System.EventHandler(this.G1_btnMostrarTodo_Click);
            // 
            // G1_lstProductos
            // 
            this.G1_lstProductos.FormattingEnabled = true;
            this.G1_lstProductos.Location = new System.Drawing.Point(20, 120);
            this.G1_lstProductos.Name = "G1_lstProductos";
            this.G1_lstProductos.Size = new System.Drawing.Size(570, 160);
            this.G1_lstProductos.TabIndex = 11;
            // 
            // G1_txtCategoriaStock
            // 
            this.G1_txtCategoriaStock.Location = new System.Drawing.Point(20, 300);
            this.G1_txtCategoriaStock.Name = "G1_txtCategoriaStock";
            this.G1_txtCategoriaStock.Size = new System.Drawing.Size(180, 20);
            this.G1_txtCategoriaStock.TabIndex = 12;
            // 
            // G1_btnStock
            // 
            this.G1_btnStock.Location = new System.Drawing.Point(210, 298);
            this.G1_btnStock.Name = "G1_btnStock";
            this.G1_btnStock.Size = new System.Drawing.Size(120, 26);
            this.G1_btnStock.TabIndex = 13;
            this.G1_btnStock.Text = "Calcular Stock";
            this.G1_btnStock.UseVisualStyleBackColor = true;
            this.G1_btnStock.Click += new System.EventHandler(this.G1_btnStock_Click);
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(17, 24);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(44, 13);
            this.lblNombre.TabIndex = 14;
            this.lblNombre.Text = "Nombre";
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(167, 24);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(54, 13);
            this.lblCategoria.TabIndex = 15;
            this.lblCategoria.Text = "Categoría";
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(297, 24);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(37, 13);
            this.lblPrecio.TabIndex = 16;
            this.lblPrecio.Text = "Precio";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(387, 24);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(49, 13);
            this.lblCantidad.TabIndex = 17;
            this.lblCantidad.Text = "Cantidad";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(17, 64);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(88, 13);
            this.lblBuscar.TabIndex = 18;
            this.lblBuscar.Text = "Buscar producto:";
            // 
            // lblStock
            // 
            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(17, 284);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(187, 13);
            this.lblStock.TabIndex = 19;
            this.lblStock.Text = "Ingrese categoría para calcular stock:";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(620, 350);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.G1_txtNombre);
            this.Controls.Add(this.G1_txtCategoria);
            this.Controls.Add(this.G1_txtPrecio);
            this.Controls.Add(this.G1_txtCantidad);
            this.Controls.Add(this.G1_btnAgregar);
            this.Controls.Add(this.G1_txtBuscar);
            this.Controls.Add(this.G1_btnBuscar);
            this.Controls.Add(this.G1_btnOrdenAsc);
            this.Controls.Add(this.G1_btnOrdenDesc);
            this.Controls.Add(this.G1_btnMostrarTodo);
            this.Controls.Add(this.G1_lstProductos);
            this.Controls.Add(this.G1_txtCategoriaStock);
            this.Controls.Add(this.G1_btnStock);
            this.Name = "Form1";
            this.Text = "Inventario Electrónicos - Grupo 1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Label lblStock;
    }
}

