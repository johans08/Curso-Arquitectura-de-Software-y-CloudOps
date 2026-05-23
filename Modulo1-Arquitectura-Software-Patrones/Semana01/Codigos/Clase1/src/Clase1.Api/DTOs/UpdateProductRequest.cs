namespace Clase1.Api.DTOs;

// DTO de entrada: representa el JSON que el cliente envia para actualizar un producto.
public record UpdateProductRequest(string Name, decimal Price, int Stock);
