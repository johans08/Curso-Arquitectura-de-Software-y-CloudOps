using Clase1.Api.DTOs;

namespace Clase1.Api.Services;

// Abstraccion de los casos de uso de productos.
// Los endpoints hablan con esta interfaz, no con el repositorio directamente.
public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync();
    Task<ProductResponse?> GetByIdAsync(Guid id);
    Task<ProductResponse> CreateAsync(CreateProductRequest request);
    Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest request);
    Task<bool> DeleteAsync(Guid id);
}
