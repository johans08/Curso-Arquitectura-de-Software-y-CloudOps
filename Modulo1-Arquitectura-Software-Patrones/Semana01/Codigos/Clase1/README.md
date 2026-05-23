# Clase 1 - Web API basica con .NET 8

Este proyecto es una Web API sencilla para explicar fundamentos de programacion, programacion orientada a objetos, principios SOLID y Clean Code aplicados a un entorno web.

La API administra productos de un catalogo. No usa base de datos real; los datos viven en una lista en memoria para que la clase se concentre en el diseno del codigo y no en infraestructura.

## Objetivo didactico

El objetivo no es construir una arquitectura empresarial completa. El objetivo es que el estudiante pueda ver, en un ejemplo pequeno, como una API web puede organizarse con:

- Endpoints HTTP.
- DTOs para entrada y salida.
- Entidades de dominio.
- Servicios con reglas de negocio.
- Repositorios para acceso a datos.
- Inyeccion de dependencias.
- Interfaces como abstracciones.

## Estructura del proyecto

```text
Clase1/
├── README.md
├── Clase1.csproj
├── Clase1.sln
├── src/
│   └── Clase1.Api/
│       ├── Program.cs
│       ├── Clase1.Api.csproj
│       ├── Models/
│       │   ├── CatalogItem.cs
│       │   └── Product.cs
│       ├── DTOs/
│       │   ├── CreateProductRequest.cs
│       │   ├── UpdateProductRequest.cs
│       │   └── ProductResponse.cs
│       ├── Repositories/
│       │   ├── IProductRepository.cs
│       │   └── InMemoryProductRepository.cs
│       └── Services/
│           ├── IProductService.cs
│           └── ProductService.cs
├── diagrams/
│   └── diagrama-mermaid.md
└── evidencias/
    └── requests.http
```

## Como ejecutar el proyecto

Desde la carpeta raiz:

```bash
dotnet run --project Clase1.csproj --launch-profile Clase1
```

Tambien puedes ejecutar el proyecto interno:

```bash
cd src/Clase1.Api
dotnet run --launch-profile Clase1.Api
```

La API queda disponible en:

- `https://localhost:5001`
- `http://localhost:5000`
- Swagger: `https://localhost:5001/swagger`

## Endpoints disponibles

| Metodo | Ruta | Descripcion |
| --- | --- | --- |
| GET | `/` | Mensaje de bienvenida |
| GET | `/api/products` | Obtiene todos los productos |
| GET | `/api/products/{id}` | Obtiene un producto por id |
| POST | `/api/products` | Crea un producto |
| PUT | `/api/products/{id}` | Actualiza un producto |
| DELETE | `/api/products/{id}` | Elimina un producto |

## Ejemplo para crear producto

```json
{
  "name": "Monitor 27 pulgadas",
  "price": 145000,
  "stock": 8
}
```

## Donde se aplican las bases de programacion

| Concepto | Donde verlo | Explicacion |
| --- | --- | --- |
| Variables | `Program.cs`, `ProductService.cs`, `InMemoryProductRepository.cs` | Ejemplos: `product`, `products`, `id`, `index`, `productWasDeleted`. Guardan valores temporales para tomar decisiones o devolver resultados. |
| Metodos | `Product.cs`, `ProductService.cs` | Ejemplos: `Update()`, `HasStock()`, `CreateAsync()`, `ValidateProductData()`. Agrupan instrucciones con un nombre claro. |
| Clases | `Product`, `ProductService`, `InMemoryProductRepository` | Representan piezas del sistema con datos y comportamiento. |
| Objetos | `new Product(...)` | Cada producto en memoria es un objeto con identidad, nombre, precio y stock. |
| Listas | `_products` en `InMemoryProductRepository.cs` | Guarda varios productos sin usar base de datos. |
| Condicionales | `if` en endpoints y servicios | Permiten responder distinto cuando un producto no existe o una validacion falla. |
| Parametros | Endpoints y metodos de servicio | Ejemplos: `Guid id`, `CreateProductRequest request`, `IProductService productService`. |
| Retornos | Endpoints y metodos del servicio | La API retorna `Ok`, `Created`, `BadRequest`, `NotFound`, `NoContent`, DTOs o booleanos. |

## Donde se aplican los 4 pilares de POO

### 1. Abstraccion

Archivos:

- `Repositories/IProductRepository.cs`
- `Services/IProductService.cs`

Las interfaces describen que operaciones existen sin decir como se implementan. Por ejemplo, `IProductRepository` dice que se pueden obtener, agregar, actualizar y eliminar productos, pero no dice si los datos vienen de una lista, SQL Server o una API externa.

### 2. Encapsulamiento

Archivo:

- `Models/Product.cs`

`Product` expone propiedades con `private set`. Eso significa que otros objetos pueden leer `Price` y `Stock`, pero no pueden cambiarlos directamente. Para modificar un producto se usa el metodo `Update()`.

Esto evita cambios desordenados como:

```csharp
product.Stock = -100;
```

En una version mas avanzada, las validaciones tambien podrian vivir dentro de la entidad.

### 3. Herencia

Archivos:

- `Models/CatalogItem.cs`
- `Models/Product.cs`

`CatalogItem` es una clase abstracta con propiedades comunes de un elemento de catalogo: `Id` y `Name`.

`Product` hereda de `CatalogItem`, por eso no necesita declarar nuevamente esas propiedades. Este ejemplo muestra herencia de forma simple y facil de explicar.

### 4. Polimorfismo

Archivos:

- `Services/ProductService.cs`
- `Repositories/IProductRepository.cs`
- `Repositories/InMemoryProductRepository.cs`

`ProductService` depende de `IProductRepository`, no de `InMemoryProductRepository`.

Eso permite reemplazar el repositorio en memoria por otro repositorio, por ejemplo `SqlServerProductRepository`, sin modificar las reglas de negocio del servicio.

## Donde se aplica SOLID

### S - Single Responsibility Principle

Cada pieza tiene una responsabilidad:

- `Program.cs`: define endpoints HTTP y configuracion basica.
- `ProductService.cs`: contiene reglas de negocio y validaciones.
- `InMemoryProductRepository.cs`: administra la lista en memoria.
- `Product.cs`: representa el producto como entidad de dominio.
- `DTOs`: definen los datos que entran y salen de la API.

### O - Open/Closed Principle

`ProductService` esta cerrado a cambios innecesarios, pero abierto a extension. Si manana se necesita guardar en SQL Server, se crea una nueva clase que implemente `IProductRepository`.

No seria necesario cambiar el codigo central de `ProductService`.

### L - Liskov Substitution Principle

Cualquier clase que implemente `IProductRepository` deberia poder sustituir a `InMemoryProductRepository`.

El servicio no deberia notar la diferencia si el contrato se respeta.

### I - Interface Segregation Principle

Las interfaces son pequenas:

- `IProductRepository` solo define operaciones de persistencia de productos.
- `IProductService` solo define casos de uso de productos.

No hay metodos innecesarios obligando a las clases a implementar cosas que no usan.

### D - Dependency Inversion Principle

Archivo:

- `Program.cs`

La inyeccion de dependencias registra:

```csharp
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
```

El codigo de alto nivel (`ProductService`) depende de una abstraccion (`IProductRepository`). La implementacion concreta se decide en la configuracion.

## Donde se aplica Clean Code

| Practica | Donde verla | Explicacion |
| --- | --- | --- |
| Nombres claros | Todo el proyecto | `CreateProductRequest`, `ProductResponse`, `ValidateProductData` explican su intencion. |
| Metodos pequenos | `ProductService.cs` | Cada metodo hace una accion principal. |
| Validaciones explicitas | `ValidateProductData()` | Las reglas se leen en condiciones simples. |
| Separacion por carpetas | `Models`, `DTOs`, `Services`, `Repositories` | Ayuda a ubicar responsabilidades. |
| DTOs separados de entidades | `DTOs/` y `Models/` | La API no expone directamente la entidad interna. |
| Comentarios utiles | Archivos principales | Los comentarios explican conceptos, no repiten cada linea. |

## Flujo de una solicitud

Ejemplo: `POST /api/products`

1. El cliente HTTP envia JSON.
2. `Program.cs` recibe el request en el endpoint.
3. El endpoint llama a `IProductService`.
4. `ProductService` valida nombre, precio y stock.
5. `ProductService` crea un objeto `Product`.
6. `ProductService` llama a `IProductRepository`.
7. `InMemoryProductRepository` guarda el producto en la lista `_products`.
8. El servicio retorna un `ProductResponse`.
9. El endpoint responde `201 Created`.

## Por que se usan DTOs

Los DTOs separan el contrato HTTP del modelo interno.

- `CreateProductRequest`: datos que el cliente envia al crear.
- `UpdateProductRequest`: datos que el cliente envia al actualizar.
- `ProductResponse`: datos que la API devuelve.

Esto ayuda a proteger la entidad y facilita cambiar el dominio sin romper directamente el contrato de la API.

## Por que no se usa base de datos

Para una primera clase, una base de datos agregaria temas extra:

- conexiones,
- migraciones,
- cadenas de conexion,
- Entity Framework,
- SQL,
- errores de infraestructura.

La lista en memoria permite explicar CRUD, capas, interfaces e inyeccion de dependencias con menos ruido.

## Que podria mejorarse en una version profesional

- Persistencia real con SQL Server, PostgreSQL o MySQL.
- Entity Framework Core o Dapper.
- Pruebas unitarias para `ProductService`.
- Pruebas de integracion para endpoints.
- Manejo centralizado de errores.
- Validaciones con FluentValidation.
- Logs estructurados.
- Autenticacion y autorizacion.
- Paginacion, filtros y busqueda.
- Versionado de API.
- Separar la solucion en proyectos por capas cuando el dominio crezca.
