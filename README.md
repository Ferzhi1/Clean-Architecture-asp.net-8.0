# Clean Architecture Project

Estructura de proyecto basada en **Clean Architecture** con ASP.NET Core 8.0 y patrones de diseño modernos.

## Estructura del Proyecto

```
Clean Architecture/
├── src/
│   ├── Domain/                 # Capa de Dominio
│   │   ├── Entities/          # Entidades de dominio
│   │   ├── Interfaces/        # Contratos e interfaces
│   │   ├── ValueObjects/      # Value Objects
│   │
│   ├── Application/            # Capa de Aplicación
│   │   ├── CQRS/              # Patrón CQRS
│   │   │   ├── Commands/
│   │   │   ├── Queries/
│   │   │   └── Handlers/
│   │   ├── DTOs/              # Data Transfer Objects
│   │   ├── Exceptions/        # Excepciones de aplicación
│   │   ├── Validators/        # Validación de datos
│   │   ├── Mappings/          # Mapeo de objetos
│   │   ├── UseCases/          # Casos de uso
│   │
│   ├── Infrastructure/         # Capa de Infraestructura
│   │   ├── Data/
│   │   │   ├── Contexts/      # DbContext
│   │   │   └── Migrations/    # EF Core Migrations
│   │   ├── Repositories/      # Implementación de repositorios
│   │   ├── Services/          # Servicios de infraestructura
│   │   ├── DependencyInjection/ # Registro de servicios
│   │
│   ├── Presentation/           # Capa de Presentación (API)
│   │   ├── Controllers/        # Controladores REST
│   │   ├── Middlewares/        # Middlewares
│   │   ├── Extensions/         # Extensiones de configuración
│   │   ├── Program.cs
│   │   ├── Startup.cs
│   │   ├── appsettings.json
│   │   └── appsettings.Development.json
│
└── tests/
    ├── Application.Tests/      # Tests de Application
    ├── Domain.Tests/           # Tests de Domain
```

## Características Principales

✅ **Clean Architecture** - Separación clara de responsabilidades  
✅ **CQRS** - Command Query Responsibility Segregation  
✅ **Repository Pattern** - Abstracción de acceso a datos  
✅ **Unit of Work** - Gestión de transacciones  
✅ **Dependency Injection** - Inyección de dependencias nativa  
✅ **Entity Framework Core 8.0** - ORM moderno  
✅ **MediatR** - Mediador para CQRS  
✅ **FluentValidation** - Validación de datos  
✅ **AutoMapper** - Mapeo de objetos  
✅ **Swagger/OpenAPI** - Documentación de API  
✅ **Middleware Global** - Manejo de excepciones  
✅ **Unit Tests** - Tests unitarios con xUnit

## Requisitos

- .NET 8.0 SDK o superior
- SQL Server 2019 o superior (o modificar connection string para otra BD)
- Visual Studio 2022 o VS Code

## Configuración Inicial

### 1. Restaurar paquetes NuGet
```bash
dotnet restore
```

### 2. Configurar conexión a Base de Datos

Editar `src/Presentation/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=CleanArchitectureDb;Trusted_Connection=true;"
}
```

### 3. Crear Base de Datos (Entity Framework Migrations)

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

La API estará disponible en: `https://localhost:5001`

Swagger UI: `https://localhost:5001/swagger/index.html`

## Ejecutar Tests

```bash
# Todos los tests
dotnet test

# Tests específicos
dotnet test tests/Domain.Tests
dotnet test tests/Application.Tests
```

## Próximos Pasos

1. **Crear Entidades** - Agregar tus entidades en `Domain/Entities/`
2. **Definir Interfaces** - Especificar contratos en `Domain/Interfaces/`
3. **Implementar CQRS** - Crear Commands/Queries en `Application/CQRS/`
4. **Handlers** - Implementar lógica en handlers MediatR
5. **DTOs y Validators** - Crear DTOs y validadores
6. **Controllers** - Crear endpoints REST basados en handlers
7. **Tests** - Escribir tests para tu lógica de negocio

## Patrones de Diseño

### Domain Layer (Dominio)
- **Entity**: Clase base para entidades con identidad
- **Value Object**: Objetos de valor sin identidad
- **Repository Interface**: Abstracción de datos

### Application Layer (Aplicación)
- **CQRS**: Separación de lectura/escritura
- **Command Handler**: Procesa cambios de estado
- **Query Handler**: Procesa consultas de lectura
- **DTO**: Objetos de transferencia sin lógica

### Infrastructure Layer (Infraestructura)
- **Repository Implementation**: Acceso a datos con Entity Framework
- **Unit of Work**: Gestión de transacciones
- **DbContext**: Contexto de Entity Framework
- **Dependency Injection**: Registro de servicios

### Presentation Layer (Presentación)
- **Controller**: Endpoints REST
- **Exception Handling Middleware**: Manejo global de excepciones
- **API Startup**: Configuración de la aplicación

## Referencia Rápida

### Crear un comando
```csharp
public class CreateUserCommand : Command<UserDto>
{
    public string Name { get; set; }
    public string Email { get; set; }
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IRepository<User> _repository;
    
    public CreateUserCommandHandler(IRepository<User> repository)
    {
        _repository = repository;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Lógica aquí
    }
}
```

### Crear una query
```csharp
public class GetUserQuery : Query<UserDto>
{
    public Guid Id { get; set; }
}

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto>
{
    private readonly IRepository<User> _repository;
    
    public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        // Lógica aquí
    }
}
```

## Recursos y Referencias

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)

## Licencia

Este proyecto está bajo licencia MIT.

---

**Última actualización**: Marzo 2026
