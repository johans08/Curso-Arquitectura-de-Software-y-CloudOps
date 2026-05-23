using Clase1.Api.Models;

namespace Clase1.Api.Repositories;

// Abstraccion del acceso a datos.
// El servicio no necesita saber si los productos vienen de memoria, SQL Server o un archivo.
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
}
