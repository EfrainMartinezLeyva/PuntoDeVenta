using System;
namespace PuntoDeVenta.Models
{
    public class Producto
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Unidad { get; set; } = string.Empty;
    }
}
