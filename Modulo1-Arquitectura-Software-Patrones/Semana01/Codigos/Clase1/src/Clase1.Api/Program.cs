using Clase1.Api.DTOs;
using Clase1.Api.Repositories;
using Clase1.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Swagger ayuda a probar la API desde el navegador durante la clase.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Inyeccion de dependencias:
// cuando alguien pida IProductRepository, .NET entregara InMemoryProductRepository.
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

// ProductService se crea por solicitud HTTP. Depende de IProductRepository.
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Swagger solo se muestra en Development para evitar exponerlo por accidente en produccion.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () =>
{
    return Results.Ok("Clase 1 - Web API basica con Minimal API, POO, SOLID y Clean Code.");
})
.WithName("GetHome");

// Endpoint GET: obtiene todos los productos.
// El endpoint no conoce la lista en memoria; solo conversa con el servicio.
app.MapGet("/api/products", async (IProductService productService) =>
{
    IReadOnlyList<ProductResponse> products = await productService.GetAllAsync();

    return Results.Ok(products);
})
.WithName("GetProducts");

// Endpoint GET por Id: usa un parametro de ruta y valida si el producto existe.
app.MapGet("/api/products/{id:guid}", async (Guid id, IProductService productService) =>
{
    ProductResponse? product = await productService.GetByIdAsync(id);

    if (product is null)
    {
        return Results.NotFound("Producto no encontrado.");
    }

    return Results.Ok(product);
})
.WithName("GetProductById");

// Endpoint POST: recibe un DTO desde el body y crea un nuevo producto.
app.MapPost("/api/products", async (CreateProductRequest request, IProductService productService) =>
{
    try
    {
        ProductResponse product = await productService.CreateAsync(request);

        return Results.Created($"/api/products/{product.Id}", product);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(exception.Message);
    }
})
.WithName("CreateProduct");

// Endpoint PUT: recibe el Id por ruta y los datos nuevos por body.
app.MapPut("/api/products/{id:guid}", async (
    Guid id,
    UpdateProductRequest request,
    IProductService productService) =>
{
    try
    {
        ProductResponse? product = await productService.UpdateAsync(id, request);

        if (product is null)
        {
            return Results.NotFound("Producto no encontrado.");
        }

        return Results.Ok(product);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(exception.Message);
    }
})
.WithName("UpdateProduct");

// Endpoint DELETE: elimina un producto y responde 204 cuando la operacion fue exitosa.
app.MapDelete("/api/products/{id:guid}", async (Guid id, IProductService productService) =>
{
    bool productWasDeleted = await productService.DeleteAsync(id);

    if (!productWasDeleted)
    {
        return Results.NotFound("Producto no encontrado.");
    }

    return Results.NoContent();
})
.WithName("DeleteProduct");

app.Run();
