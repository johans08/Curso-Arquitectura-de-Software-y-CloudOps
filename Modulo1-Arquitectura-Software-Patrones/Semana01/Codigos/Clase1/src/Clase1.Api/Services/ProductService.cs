using Clase1.Api.DTOs;
using Clase1.Api.Models;
using Clase1.Api.Repositories;

namespace Clase1.Api.Services;

// Servicio de aplicacion: contiene reglas de negocio y coordina el repositorio.
// No sabe nada de HTTP; eso mantiene separadas las responsabilidades.
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        // DIP: recibimos una abstraccion. La implementacion concreta se configura en Program.cs.
        _productRepository = productRepository;
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync()
    {
        IReadOnlyList<Product> products = await _productRepository.GetAllAsync();

        return products.Select(MapToResponse).ToList();
    }

    public async Task<ProductResponse?> GetByIdAsync(Guid id)
    {
        Product? product = await _productRepository.GetByIdAsync(id);

        // Condicional basico: si no existe el producto, el servicio devuelve null.
        // El endpoint decide convertir ese null en HTTP 404.
        if (product is null)
        {
            return null;
        }

        return MapToResponse(product);
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        // Las validaciones se centralizan para no repetir reglas en cada endpoint.
        ValidateProductData(request.Name, request.Price, request.Stock);

        var product = new Product(
            Guid.NewGuid(),
            request.Name.Trim(),
            request.Price,
            request.Stock);

        await _productRepository.AddAsync(product);

        return MapToResponse(product);
    }

    public async Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        ValidateProductData(request.Name, request.Price, request.Stock);

        Product? product = await _productRepository.GetByIdAsync(id);

        // Si el producto no existe, no se puede actualizar.
        if (product is null)
        {
            return null;
        }

        product.Update(
            request.Name.Trim(),
            request.Price,
            request.Stock);

        await _productRepository.UpdateAsync(product);

        return MapToResponse(product);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        Product? product = await _productRepository.GetByIdAsync(id);

        // El booleano permite que el endpoint responda 404 o 204 segun el resultado.
        if (product is null)
        {
            return false;
        }

        await _productRepository.DeleteAsync(id);

        return true;
    }

    private static void ValidateProductData(string name, decimal price, int stock)
    {
        // Validaciones explicitas: faciles de leer y faciles de explicar.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El nombre del producto no puede estar vacio.");
        }

        if (price <= 0)
        {
            throw new ArgumentException("El precio del producto debe ser mayor que cero.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("El stock del producto no puede ser negativo.");
        }
    }

    private static ProductResponse MapToResponse(Product product)
    {
        // Mapeo de entidad a DTO: evita exponer directamente el modelo interno.
        return new ProductResponse(
            product.Id,
            product.Name,
            product.Price,
            product.Stock,
            product.HasStock());
    }
}
