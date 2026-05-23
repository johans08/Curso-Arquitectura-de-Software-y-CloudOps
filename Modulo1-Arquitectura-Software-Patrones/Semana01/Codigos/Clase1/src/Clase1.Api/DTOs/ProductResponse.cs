namespace Clase1.Api.DTOs;

// DTO de salida: representa la informacion que la API devuelve al cliente.
// HasStock es un dato calculado a partir del comportamiento de Product.
public record ProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    int Stock,
    bool HasStock);
