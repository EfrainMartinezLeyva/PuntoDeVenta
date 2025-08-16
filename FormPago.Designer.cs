using System.Drawing;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    partial class FormPago
    {
        private Label lblTotal;
        private TextBox txtPago;
        private Button btnAceptar;

        private void InitializeComponent()
        {
            lblTotal = new Label();
            txtPago = new TextBox();
            btnAceptar = new Button();

            SuspendLayout();

            // lblTotal
            lblTotal.Location = new Point(10, 10);
            lblTotal.Size = new Size(210, 25);
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "Total a pagar: $0.00";

            // txtPago
            txtPago.Location = new Point(10, 45);
            txtPago.Size = new Size(210, 25);
            txtPago.Name = "txtPago";

            // btnAceptar
            btnAceptar.Text = "Aceptar";
            btnAceptar.Location = new Point(10, 80);
            btnAceptar.Size = new Size(210, 30);
            btnAceptar.Name = "btnAceptar";

            // FormPago
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(230, 130);
            Controls.Add(lblTotal);
            Controls.Add(txtPago);
            Controls.Add(btnAceptar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pago";
            Load += FormPago_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}