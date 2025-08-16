using System;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    public partial class FormAgregar : Form
    {
        public FormAgregar()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            // Aquí puedes agregar la lógica para guardar el producto
            MessageBox.Show("Producto agregado correctamente.");
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}