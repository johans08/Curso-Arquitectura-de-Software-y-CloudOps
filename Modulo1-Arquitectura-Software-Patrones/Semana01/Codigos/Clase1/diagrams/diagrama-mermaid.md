# Diagrama de flujo

```mermaid
flowchart LR
    Cliente["Cliente HTTP"] --> Endpoints["Endpoints Minimal API"]
    Endpoints --> ServiceContract["IProductService"]
    ServiceContract --> Service["ProductService"]
    Service --> RepositoryContract["IProductRepository"]
    RepositoryContract --> Repository["InMemoryProductRepository"]
    Repository --> Product["Product"]
```
