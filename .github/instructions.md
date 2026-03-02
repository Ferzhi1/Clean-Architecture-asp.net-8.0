# Clean Architecture Project 

## Project Overview

Este es un proyecto de **Clean Architecture** implementado con **C# / .NET 8.0**. La arquitectura está dividida en cuatro capas principales:

1. **Domain** - Entidades, interfaces y objetos de valor
2. **Application** - Lógica de aplicación, CQRS, DTOs, excepciones
3. **Infrastructure** - Acceso a datos, Entity Framework, inyección de dependencias
4. **Presentation** - API REST con ASP.NET Core 8.0

## Project Structure

```
src/
├── Domain/                              # Capa de Dominio
│   ├── Entities/BaseEntity.cs          # Clase base para entidades
│   ├── Interfaces/                     # IRepository<T>, IUnitOfWork
│   └── ValueObjects/ValueObject.cs     # Clase base para Value Objects
│
├── Application/                         # Capa de Aplicación
│   ├── CQRS/
│   │   ├── Commands/                   # Comandos CQRS
│   │   ├── Queries/                    # Queries CQRS
│   │   └── Handlers/                   # Handlers MediatR
│   ├── DTOs/                           # Objetos de transferencia
│   ├── Exceptions/                     # Excepciones personalizadas
│   ├── Validators/                     # Validaciones FluentValidation
│   └── Mappings/                       # AutoMapper profiles
│
├── Infrastructure/                      # Capa de Infraestructura
│   ├── Data/
│   │   ├── Contexts/ApplicationDbContext.cs
│   │   └── Contexts/UnitOfWork.cs
│   ├── Repositories/GenericRepository.cs
│   └── DependencyInjection/ServiceCollectionExtensions.cs
│
└── Presentation/                        # Capa de Presentación (API)
    ├── Controllers/BaseController.cs
    ├── Middlewares/ExceptionHandlingMiddleware.cs
    ├── Extensions/ServiceCollectionExtensions.cs
    ├── Program.cs                      # Punto de entrada
    └── appsettings.json               # Configuración

tests/
├── Domain.Tests/                        # Tests del dominio
└── Application.Tests/                   # Tests de la aplicación
```

## Key Technologies

- **ASP.NET Core 8.0** - Framework web
- **Entity Framework Core 8.0** - ORM
- **MediatR 12.1.1** - CQRS mediator
- **FluentValidation 11.8.1** - Validación
- **AutoMapper 13.0.1** - Mapeo de objetos
- **xUnit 2.6.6** - Testing framework

## Setup Initial

### 1. Restaurar paquetes
```bash
dotnet restore
```

### 2. Configurar conexión a BD
En `src/Presentation/appsettings.json`, modificar:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=CleanArchitectureDb;Trusted_Connection=true;Encrypt=false;"
}
```

### 3. Crear Base de Datos
```bash
cd src/Presentation
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Ejecutar la aplicación
```bash
cd src/Presentation
dotnet run
```

API estará disponible en: `https://localhost:7214`

Swagger UI: `https://localhost:7214/swagger`

## Architecture Guidelines

### Domain Layer
- NO tiene dependencias externas
- Contiene entidades con lógica de negocio
- Define interfaces que implementa Infrastructure

### Application Layer
- NO tiene referencias a UI real (Controllers)
- Implementa CQRS con Commands y Queries
- Maneja validación y excepciones
- Usa DTOs para transferencia de datos

### Infrastructure Layer
- Implementa interfaces de Domain
- Maneja Entity Framework, repositorios
- Configura Dependency Injection
- NO tiene referencias a Controllers

### Presentation Layer
- Solo contiene ASP.NET Core Controllers API
- Delega lógica a handlers MediatR
- Maneja requests/responses HTTP
- Middleware de excepción global

## Patterns Used

✓ **CQRS** - Separación Command/Query  
✓ **Repository Pattern** - Abstracción de datos  
✓ **Unit of Work** - Transacciones  
✓ **Dependency Injection** - IoC container  
✓ **Value Objects** - Entidades de valor  
✓ **MediatR Handler Chain** - Mediator pattern  

## Adding New Features

### 1. Crear entidad (Domain/Entities/)
```csharp
public class Product : BaseEntity
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

### 2. Crear interfaz de repositorio (Domain/Interfaces/)
```csharp
public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByNameAsync(string name);
}
```

### 3. Implementar repositorio (Infrastructure/Repositories/)
```csharp
public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }
    
    public async Task<Product?> GetByNameAsync(string name)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Name == name);
    }
}
```

### 4. Crear Command/Query (Application/CQRS/)
```csharp
public class CreateProductCommand : Command<ProductDto>
{
    public string Name { get; set; }
    public decimal Price { get; set; }
}
```

### 5. Crear Handler (Application/CQRS/Handlers/)
```csharp
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IRepository<Product> _repository;
    
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product { Name = request.Name, Price = request.Price };
        await _repository.AddAsync(product, cancellationToken);
        return _mapper.Map<ProductDto>(product);
    }
}
```

### 6. Crear Endpoint (Presentation/Controllers/)
```csharp
[HttpPost]
public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductCommand command)
{
    return await _mediator.Send(command);
}
```

## Common Tasks

### Crear migration
```bash
cd src/Presentation
dotnet ef migrations add MigrationName
```

### Actualizar base de datos
```bash
cd src/Presentation
dotnet ef database update
```

### Ejecutar tests
```bash
dotnet test
```

### Ejecutar tests con cobertura
```bash
dotnet test /p:CollectCoverage=true
```

## Best Practices

1. **Domain** debe ser completamente independiente  
2. Usar **DTOs** para transferencia entre capas  
3. **Excepciones personalizadas** en Application  
4. **Validación FluentValidation** en Application  
5. **AutoMapper profiles** centralizados  
6. **Repository pattern** para acceso a datos  
7. **Usar MediatR** para handlers  
8. **Unit tests** para lógica de negocio  
9. **Keep it simple** - No over-engineer  

## Troubleshooting

**Error: Connection string not found**
- Revisar `appsettings.json` en Presentation  
- Asegurar que "DefaultConnection" está configurado

**Error: Migration pending**
- Ejecutar `dotnet ef database update`

**Tests no corren**
- Asegurar referencias correctas entre proyectos  
- Restaurar paquetes: `dotnet restore`

## References

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS - Martin Fowler](https://martinfowler.com/bliki/CQRS.html)
- [MediatR Docs](https://github.com/jbogard/MediatR)
- [EF Core Docs](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core 8.0](https://learn.microsoft.com/en-us/aspnet/core/)

---

**Última actualización**: Marzo 2026

## Building and Running

- **Build**: `dotnet build`
- **Run tests**: `dotnet test`
- **Run app**: `cd src/Presentation && dotnet run`
- **Clean**: `dotnet clean`
