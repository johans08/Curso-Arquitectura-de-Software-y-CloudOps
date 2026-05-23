namespace Clase1.Api.Models;

// Product hereda de CatalogItem. Asi reutiliza Id y Name,
// y agrega datos propios del producto: Price y Stock.
public class Product : CatalogItem
{
    public Product(Guid id, string name, decimal price, int stock)
        : base(id, name)
    {
        Price = price;
        Stock = stock;
    }

    // Encapsulamiento: el precio y el stock se leen desde afuera,
    // pero solo la propia clase puede modificarlos.
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    // Metodo de comportamiento: en vez de cambiar propiedades una por una,
    // se expone una accion clara para actualizar el producto.
    public void Update(string name, decimal price, int stock)
    {
        Rename(name);
        Price = price;
        Stock = stock;
    }

    // Metodo pequeno y expresivo. Es mas claro preguntar product.HasStock()
    // que repetir la condicion product.Stock > 0 en toda la aplicacion.
    public bool HasStock()
    {
        return Stock > 0;
    }
}
