using System;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    public partial class FormPago : Form
    {
        public decimal MontoPagado { get; private set; }
        private decimal total;

        public FormPago(decimal totalVenta)
        {
            InitializeComponent();
            total = totalVenta;

            lblTotal.Text = $"Total a pagar: ${total:0.00}";

            // Placeholder en txtPago
            txtPago.Text = "Con cuánto paga";
            txtPago.ForeColor = Color.Gray;

            txtPago.Enter += (s, e) =>
            {
                if (txtPago.Text == "Con cuánto paga")
                {
                    txtPago.Text = "";
                    txtPago.ForeColor = Color.Black;
                }
            };

            txtPago.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPago.Text))
                {
                    txtPago.Text = "Con cuánto paga";
                    txtPago.ForeColor = Color.Gray;
                }
            };

            btnAceptar.Click += BtnAceptar_Click;
        }

        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPago.Text, out decimal pago) && pago >= total)
            {
                MontoPagado = pago;
                decimal cambio = pago - total;
                MessageBox.Show($"Cambio a devolver: ${cambio:0.00}", "Cambio");
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Monto insuficiente o inválido.");
            }
        }

        private void FormPago_Load(object sender, EventArgs e)
        {
        }
    }
}