using System.Drawing;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    partial class FormVender
    {
        private DataGridView dgvProductos;
        private Button btnAgregar;
        private Button btnOk;
        private Button btnCancel;
        private Label lblTotal;

        private DataGridViewComboBoxColumn colProducto;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewButtonColumn colEliminar;

        private void InitializeComponent()
        {
            dgvProductos = new DataGridView();
            btnAgregar = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            lblTotal = new Label();

            colProducto = new DataGridViewComboBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colEliminar = new DataGridViewButtonColumn();

            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();

            // colProducto
            colProducto.Name = "Producto";
            colProducto.HeaderText = "Producto";
            colProducto.Width = 200;

            // colCantidad
            colCantidad.Name = "Cantidad";
            colCantidad.HeaderText = "Cantidad";
            colCantidad.Width = 100;

            // colEliminar
            colEliminar.Name = "Eliminar";
            colEliminar.HeaderText = "Eliminar";
            colEliminar.Text = "X";
            colEliminar.UseColumnTextForButtonValue = true;
            colEliminar.Width = 80;

            // dgvProductos
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { colProducto, colCantidad, colEliminar });
            dgvProductos.Location = new Point(10, 10);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvProductos.Size = new Size(460, 200);
            dgvProductos.TabIndex = 0;

            // btnAgregar
            btnAgregar.Location = new Point(10, 220);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(150, 30);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar producto";

            // btnOk
            btnOk.Location = new Point(170, 220);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 30);
            btnOk.TabIndex = 2;
            btnOk.Text = "Vender";

            // btnCancel
            btnCancel.Location = new Point(280, 220);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancelar";

            // lblTotal
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(10, 260);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(200, 25);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Total: $0.00";

            // FormVender
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 300);
            Controls.Add(dgvProductos);
            Controls.Add(btnAgregar);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Controls.Add(lblTotal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormVender";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Vender productos";
            Load += FormVender_Load;

            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
        }
    }
}