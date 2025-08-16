     

namespace PuntoDeVenta.Models
{
    // Clase que representa un grafo de categorías, donde cada categoría contiene una lista de productos.
    public class GrafoCategorias
    {
        // Diccionario que almacena las categorías como claves y sus productos como listas de valores.
        public Dictionary<string, List<Producto>> Categorias { get; set; } = new Dictionary<string, List<Producto>>();

        // Método para agregar un producto a su categoría correspondiente dentro del grafo.
        public void AgregarProducto(Producto producto)
        {
            // Si la categoría del producto no existe en el diccionario, se crea una nueva entrada con una lista vacía.
            if (!Categorias.ContainsKey(producto.Categoria))
                Categorias[producto.Categoria] = new List<Producto>();

            // Se agrega el producto a la lista de su categoría.
            Categorias[producto.Categoria].Add(producto);
        }

        // Método para remover un producto de su categoría correspondiente.
        public void RemoverProducto(Producto producto)
        {
            // Verifica si la categoría del producto existe en el diccionario.
            if (Categorias.ContainsKey(producto.Categoria))
            {
                // Elimina el producto de la lista de su categoría.
                Categorias[producto.Categoria].Remove(producto);

                // Si la lista de productos queda vacía después de la eliminación, se elimina la categoría del diccionario.
                if (Categorias[producto.Categoria].Count == 0)
                    Categorias.Remove(producto.Categoria);
            }
        }
    }
}