using System.Drawing;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    public partial class FormAgregar
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtNombre, txtPrecio, txtCantidad, txtCategoria;
        private ComboBox cmbUnidad;
        private Button btnOk, btnCancel;
        private Label lblNombre, lblPrecio, lblCantidad, lblCategoria, lblUnidad;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Agregar producto";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(400, 300);
            this.MinimumSize = new Size(400, 300);

            lblNombre = new Label { Text = "Nombre:", AutoSize = true };
            lblPrecio = new Label { Text = "Precio:", AutoSize = true };
            lblCantidad = new Label { Text = "Cantidad:", AutoSize = true };
            lblCategoria = new Label { Text = "Categoría:", AutoSize = true };
            lblUnidad = new Label { Text = "Unidad:", AutoSize = true };

            txtNombre = new TextBox { Width = 200 };
            txtPrecio = new TextBox { Width = 200 };
            txtCantidad = new TextBox { Width = 200 };
            txtCategoria = new TextBox { Width = 200 };
            cmbUnidad = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbUnidad.Items.AddRange(new[] { "Piezas", "Kilogramos", "Litros" });

            btnOk = new Button { Text = "Agregar", Width = 100 };
            btnCancel = new Button { Text = "Cancelar", Width = 100 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += BtnCancel_Click;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                Padding = new Padding(10),
                AutoSize = true
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

            layout.Controls.Add(lblNombre, 0, 0);
            layout.Controls.Add(txtNombre, 1, 0);
            layout.Controls.Add(lblPrecio, 0, 1);
            layout.Controls.Add(txtPrecio, 1, 1);
            layout.Controls.Add(lblCantidad, 0, 2);
            layout.Controls.Add(txtCantidad, 1, 2);
            layout.Controls.Add(lblCategoria, 0, 3);
            layout.Controls.Add(txtCategoria, 1, 3);
            layout.Controls.Add(lblUnidad, 0, 4);
            layout.Controls.Add(cmbUnidad, 1, 4);

            var panelBotones = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(10)
            };

            panelBotones.Controls.Add(btnOk);
            panelBotones.Controls.Add(btnCancel);

            this.Controls.Add(layout);
            this.Controls.Add(panelBotones);
        }
    }
}