using Clase1.Api.Models;

namespace Clase1.Api.Repositories;

// Implementacion simple para clase: guarda los productos en una lista en memoria.
// Cuando la aplicacion se detiene, los datos nuevos se pierden.
public class InMemoryProductRepository : IProductRepository
{
    // Lista en memoria: permite explicar colecciones sin introducir una base de datos.
    private readonly List<Product> _products =
    [
        new Product(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "Laptop para desarrollo",
            850000,
            5),
        new Product(
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "Mouse ergonomico",
            18500,
            20),
        new Product(
            Guid.Parse("33333333-3333-3333-3333-333333333333"),
            "Teclado mecanico",
            42500,
            0)
    ];

    public Task<IReadOnlyList<Product>> GetAllAsync()
    {
        // Se retorna como IReadOnlyList para que quien consume no modifique la lista directamente.
        return Task.FromResult<IReadOnlyList<Product>>(_products);
    }

    public Task<Product?> GetByIdAsync(Guid id)
    {
        // FirstOrDefault devuelve null si no encuentra un producto con ese Id.
        Product? product = _products.FirstOrDefault(product => product.Id == id);

        return Task.FromResult(product);
    }

    public Task AddAsync(Product product)
    {
        _products.Add(product);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product)
    {
        // Buscamos la posicion del producto para reemplazarlo si existe.
        int index = _products.FindIndex(currentProduct => currentProduct.Id == product.Id);

        if (index >= 0)
        {
            _products[index] = product;
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        // Primero buscamos el objeto y luego lo eliminamos de la lista.
        Product? product = _products.FirstOrDefault(product => product.Id == id);

        if (product is not null)
        {
            _products.Remove(product);
        }

        return Task.CompletedTask;
    }
}
