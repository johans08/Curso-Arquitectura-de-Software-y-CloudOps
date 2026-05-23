namespace Clase1.Api.DTOs;

// DTO de entrada: representa el JSON que el cliente envia para crear un producto.
public record CreateProductRequest(string Name, decimal Price, int Stock);
