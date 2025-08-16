using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PuntoDeVenta.Models;

namespace PuntoDeVenta
{
    public partial class FormVender : Form
    {
        public List<(string Nombre, int Cantidad)> ProductosVendidos { get; private set; } = new();
        public object NombreProducto { get; internal set; }
        public int Cantidad { get; internal set; }

        private Dictionary<string, decimal> precios = new();

        public FormVender(List<Producto> inventario)
        {
            InitializeComponent();

            // Cargar productos en el ComboBox y registrar precios
            var comboColumn = (DataGridViewComboBoxColumn)dgvProductos.Columns["Producto"];
            foreach (var p in inventario)
            {
                comboColumn.Items.Add(p.Nombre);
                precios[p.Nombre] = p.Precio; // Asumiendo que Producto tiene propiedad Precio
            }

            // Eventos
            btnAgregar.Click += (s, e) => dgvProductos.Rows.Add();
            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            dgvProductos.CellClick += DgvProductos_CellClick;
            dgvProductos.CellValueChanged += (s, e) => ActualizarTotal();
            dgvProductos.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvProductos.IsCurrentCellDirty)
                    dgvProductos.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
        }

        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProductos.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                dgvProductos.Rows.RemoveAt(e.RowIndex);
                ActualizarTotal();
            }
        }

        private void ActualizarTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                var nombre = row.Cells["Producto"].Value?.ToString();
                var cantidadStr = row.Cells["Cantidad"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(nombre) || !int.TryParse(cantidadStr, out int cantidad))
                    continue;

                if (precios.TryGetValue(nombre, out decimal precio))
                    total += precio * cantidad;
            }

            lblTotal.Text = $"Total: ${total:0.00}";
        }

        private void BtnOk_Click(object? sender, EventArgs e)
        {
            ProductosVendidos.Clear();
            bool hayError = false;
            decimal total = 0;

            foreach (DataGridViewRow row in dgvProductos.Rows)
            {
                row.ErrorText = "";

                var producto = row.Cells["Producto"].Value?.ToString();
                var cantidadStr = row.Cells["Cantidad"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(producto))
                {
                    row.ErrorText = "Seleccione un producto.";
                    hayError = true;
                    continue;
                }

                if (!int.TryParse(cantidadStr, out int cantidad) || cantidad < 1)
                {
                    row.ErrorText = "Cantidad inválida.";
                    hayError = true;
                    continue;
                }

                ProductosVendidos.Add((producto, cantidad));

                if (precios.TryGetValue(producto, out decimal precio))
                    total += precio * cantidad;
            }

            if (hayError)
                return;

            var pagoForm = new FormPago(total);
            if (pagoForm.ShowDialog() == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void FormVender_Load(object sender, EventArgs e)
        {

        }
    }
}