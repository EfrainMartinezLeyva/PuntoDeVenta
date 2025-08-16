using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using PuntoDeVenta.Models;

namespace PuntoDeVenta
{
    public partial class Form1 : Form
    {
        private List<Producto> inventario = new();
        private GrafoCategorias grafo = new();
        private readonly string dataFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Inventario.json");

        public Form1()
        {
            InitializeComponent();

            btnAgregar.Click += BtnAgregar_Click;
            btnVender.Click += BtnVender_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnRefrescar.Click += (s, e) => RefrescarGrid();
            btnEliminar.Click += BtnEliminar_Click;
            btnEditarCantidad.Click += BtnEditarCantidad_Click;
            cmbCategorias.SelectedIndexChanged += (s, e) => RefrescarGrid();

            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CargarInventario();
            ReconstruirGrafo();
            RefrescarCategorias();
            RefrescarGrid();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            GuardarInventario();
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            var form = new FormAgregar();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var nuevo = form.Producto!;
                var existente = inventario.FirstOrDefault(p =>
                    p.Nombre.Equals(nuevo.Nombre, StringComparison.OrdinalIgnoreCase) &&
                    p.Categoria.Equals(nuevo.Categoria, StringComparison.OrdinalIgnoreCase));

                if (existente != null)
                {
                    existente.Cantidad += nuevo.Cantidad;
                    MessageBox.Show($"Se agregó {nuevo.Cantidad} unidades a '{existente.Nombre}'. Total: {existente.Cantidad}");
                }
                else
                {
                    inventario.Add(nuevo);
                    grafo.AgregarProducto(nuevo);
                    MessageBox.Show($"Producto '{nuevo.Nombre}' agregado al inventario.");
                }

                RefrescarCategorias();
                RefrescarGrid();
            }
        }

        private void BtnVender_Click(object? sender, EventArgs e)
        {
            var form = new FormVender(inventario);
            if (form.ShowDialog() == DialogResult.OK)
            {
                foreach (var venta in form.ProductosVendidos)
                {
                    var producto = inventario.FirstOrDefault(x =>
                        x.Nombre.Equals(venta.Nombre, StringComparison.OrdinalIgnoreCase));

                    if (producto == null)
                    {
                        MessageBox.Show($"Producto '{venta.Nombre}' no encontrado.");
                        continue;
                    }

                    if (venta.Cantidad <= 0)
                    {
                        MessageBox.Show($"Cantidad inválida para '{venta.Nombre}'.");
                        continue;
                    }

                    if (producto.Cantidad < venta.Cantidad)
                    {
                        MessageBox.Show($"No hay suficiente inventario de '{venta.Nombre}'. Disponible: {producto.Cantidad}");
                        continue;
                    }

                    producto.Cantidad -= venta.Cantidad;
                }

                RefrescarGrid();
            }
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            GuardarInventario();
            MessageBox.Show("Inventario guardado.");
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            string nombre = dgv.CurrentRow.Cells["Nombre"].Value.ToString();
            var prod = inventario.FirstOrDefault(p => p.Nombre == nombre);
            if (prod == null) return;

            if (MessageBox.Show($"¿Eliminar '{nombre}'?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                inventario.Remove(prod);
                grafo.RemoverProducto(prod);
                RefrescarCategorias();
                RefrescarGrid();
            }
        }

        private void BtnEditarCantidad_Click(object? sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            string nombre = dgv.CurrentRow.Cells["Nombre"].Value.ToString();
            var prod = inventario.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
            if (prod == null)
            {
                MessageBox.Show("Producto no encontrado en el inventario.");
                return;
            }

            var input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Cantidad actual: {prod.Cantidad}\nIngrese unidades a agregar:",
                "Aumentar cantidad",
                "0");

            if (int.TryParse(input, out var cantidadAgregar) && cantidadAgregar > 0)
            {
                prod.Cantidad += cantidadAgregar;
                MessageBox.Show($"Cantidad actualizada. Nuevo total: {prod.Cantidad}");
                RefrescarGrid();
            }
            else
            {
                MessageBox.Show("Cantidad inválida. Debe ser un número mayor a cero.");
            }
        }

        private void RefrescarGrid()
        {
            var selectedCat = cmbCategorias.SelectedItem?.ToString();
            List<Producto> listaMostrar = string.IsNullOrEmpty(selectedCat) || selectedCat == "-- Todas las categorías --"
                ? inventario.ToList()
                : inventario.Where(p => p.Categoria == selectedCat).ToList();

            dgv.DataSource = null;
            dgv.DataSource = listaMostrar.Select(p => new { p.Nombre, p.Precio, p.Cantidad, p.Unidad, p.Categoria }).ToList();
        }

        private void RefrescarCategorias()
        {
            cmbCategorias.SelectedIndexChanged -= (s, e) => RefrescarGrid();
            cmbCategorias.Items.Clear();
            cmbCategorias.Items.Add("-- Todas las categorías --");
            foreach (var key in grafo.Categorias.Keys)
                cmbCategorias.Items.Add(key);
            cmbCategorias.SelectedIndex = 0;
            cmbCategorias.SelectedIndexChanged += (s, e) => RefrescarGrid();
        }

        private void ReconstruirGrafo()
        {
            grafo = new GrafoCategorias();
            foreach (var p in inventario)
                grafo.AgregarProducto(p);
        }

        private void CargarInventario()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    var json = File.ReadAllText(dataFile);
                    var list = JsonSerializer.Deserialize<List<Producto>>(json);
                    if (list != null)
                        inventario = list;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventario: " + ex.Message);
            }
        }

        private void GuardarInventario()
        {
            try
            {
                var json = JsonSerializer.Serialize(inventario, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar inventario: " + ex.Message);
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Este método está vacío, puedes eliminarlo si no lo usas
        }
    }
}