using System.Drawing;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    partial class Form1
    {
        private DataGridView dgv;
        private Button btnAgregar, btnVender, btnGuardar, btnRefrescar, btnEliminar, btnEditarCantidad;
        private ComboBox cmbCategorias;
        private FlowLayoutPanel panelTop;

        private void InitializeComponent()
        {
            dgv = new DataGridView();
            btnAgregar = new Button();
            btnVender = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnEditarCantidad = new Button();
            btnRefrescar = new Button();
            cmbCategorias = new ComboBox();
            panelTop = new FlowLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 50;
            panelTop.Padding = new Padding(8);
            panelTop.WrapContents = false;
            panelTop.FlowDirection = FlowDirection.LeftToRight;
            panelTop.AutoSize = true;

            // Botones
            btnAgregar.Text = "Agregar producto";
            btnVender.Text = "Vender producto";
            btnGuardar.Text = "Guardar inventario";
            btnEliminar.Text = "Eliminar producto";
            btnEditarCantidad.Text = "Editar cantidad";
            btnRefrescar.Text = "Ver inventario";

            btnAgregar.AutoSize = true;
            btnVender.AutoSize = true;
            btnGuardar.AutoSize = true;
            btnEliminar.AutoSize = true;
            btnEditarCantidad.AutoSize = true;
            btnRefrescar.AutoSize = true;

            // ComboBox
            cmbCategorias.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategorias.Items.Add("-- Todas las categorías --");
            cmbCategorias.SelectedIndex = 0;
            cmbCategorias.Width = 160;

            // Agregar controles al panel
            panelTop.Controls.Add(btnAgregar);
            panelTop.Controls.Add(btnVender);
            panelTop.Controls.Add(btnRefrescar);
            panelTop.Controls.Add(btnGuardar);
            panelTop.Controls.Add(btnEliminar);
            panelTop.Controls.Add(btnEditarCantidad);
            panelTop.Controls.Add(cmbCategorias);

            // dgv
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            // Form1
            ClientSize = new Size(900, 600);
            Controls.Add(dgv);
            Controls.Add(panelTop);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Punto de Venta - NET 8.0";
            Load += Form1_Load_1;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }
    }
}