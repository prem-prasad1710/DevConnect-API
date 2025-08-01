# DevConnect - Comprehensive .NET Core Social Media Platform

A complete social media platform API built with .NET Core, demonstrating industry best practices and comprehensive programming concepts.

## 🚀 Overview

DevConnect is a full-featured social media platform API that showcases:

- **Clean Architecture** with proper separation of concerns
- **Domain-Driven Design** principles
- **Repository Pattern** for data access
- **Service Layer** for business logic
- **Entity Framework Core** with Code-First approach
- **RESTful API** design with comprehensive endpoints
- **Unit Testing** with xUnit and Moq
- **Comprehensive Documentation** and code comments

## 🏗️ Architecture

The project follows Clean Architecture principles with the following layers:

```
DevConnect/
├── DevConnect.API/              # Presentation Layer (Controllers, Program.cs)
├── DevConnect.Application/      # Application Layer (Services, DTOs, Validators)
├── DevConnect.Domain/          # Domain Layer (Entities, Enums)
├── DevConnect.Infrastructure/  # Infrastructure Layer (Repositories)
├── DevConnect.Persistence/     # Persistence Layer (DbContext, Configurations)
├── DevConnect.Shared/         # Shared Layer (Constants, Helpers)
└── DevConnect.Tests/          # Test Layer (Unit Tests, Integration Tests)
```

## 🔧 Technology Stack

- **.NET 6+** - Framework
- **ASP.NET Core** - Web API framework
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **xUnit** - Testing framework
- **Moq** - Mocking framework
- **Swagger/OpenAPI** - API documentation

## 📦 Key Features

### Domain Entities
- **User Management** - Complete user lifecycle with roles
- **Post System** - Social media posts with likes and tags
- **Role-Based Access** - Admin, Moderator, User roles

### API Endpoints
- **User CRUD Operations** - Create, read, update, delete users
- **Post Management** - Full post lifecycle management
- **Search & Filtering** - Advanced search capabilities
- **Pagination** - Efficient data retrieval
- **Role Management** - Administrative functions

### Development Features
- **Comprehensive Validation** - Input validation and business rules
- **Error Handling** - Standardized error responses
- **Logging** - Structured logging throughout
- **Health Checks** - Application monitoring
- **CORS Support** - Cross-origin resource sharing

## 🚀 Getting Started

### Prerequisites
- .NET 6 SDK or later
- SQL Server (LocalDB for development)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd DevConnect
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string** (if needed)
   Edit `appsettings.json` in DevConnect.API project

4. **Create database**
   ```bash
   cd DevConnect.API
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the API**
   - API: `https://localhost:5001`
   - Swagger UI: `https://localhost:5001/swagger`

## 📖 Learning Concepts

This project demonstrates numerous C# and .NET concepts:

### Object-Oriented Programming
- **Encapsulation** - Private setters, controlled access
- **Inheritance** - Base classes and derived types
- **Polymorphism** - Interface implementations
- **Abstraction** - Interface definitions

### C# Language Features
- **Properties** - Auto-properties, private setters
- **Constructors** - Parameter validation, initialization
- **Methods** - Instance and static methods
- **Generics** - Generic classes and methods
- **LINQ** - Query expressions and method syntax
- **Async/Await** - Asynchronous programming
- **Attributes** - Data annotations, validation
- **Enums** - Type-safe constants
- **Collections** - Lists, dictionaries, IEnumerable

### .NET Core Concepts
- **Dependency Injection** - Service registration and injection
- **Configuration** - appsettings.json, environment-specific config
- **Middleware** - Request pipeline configuration
- **Controllers** - MVC pattern, action methods
- **Model Binding** - Request data binding
- **Validation** - Model validation, custom validators
- **Routing** - Attribute routing, route templates

### Entity Framework Core
- **Code-First** - Model-driven database creation
- **DbContext** - Database context configuration
- **Entity Configuration** - Fluent API, data annotations
- **Relationships** - One-to-many, foreign keys
- **Migrations** - Database schema versioning
- **Querying** - LINQ to Entities
- **Change Tracking** - Entity state management

### Testing
- **Unit Testing** - xUnit framework
- **Mocking** - Moq framework for dependencies
- **Test Organization** - Arrange-Act-Assert pattern
- **Integration Testing** - In-memory database testing
- **Parameterized Tests** - Theory and InlineData

### Design Patterns
- **Repository Pattern** - Data access abstraction
- **Service Layer Pattern** - Business logic separation
- **DTO Pattern** - Data transfer objects
- **Factory Pattern** - Object creation
- **Builder Pattern** - Complex object construction

## 📁 Project Structure Details

### DevConnect.Domain
Contains core business entities and enums:
- `User` - User entity with validation and business logic
- `Post` - Post entity with content management
- `UserRole` - Enum for role-based access control

### DevConnect.Application
Contains application services and DTOs:
- `UserService` - Business logic for user operations
- `UserDto` - Data transfer objects for API
- `UserValidator` - Custom validation logic

### DevConnect.Infrastructure
Contains data access implementations:
- `UserRepository` - Data access for users
- `PostRepository` - Data access for posts

### DevConnect.Persistence
Contains database context and configuration:
- `AppDbContext` - Entity Framework context
- `UserConfiguration` - Entity configuration

### DevConnect.API
Contains controllers and startup configuration:
- `UserController` - User API endpoints
- `PostController` - Post API endpoints
- `Program.cs` - Application startup

### DevConnect.Shared
Contains shared utilities:
- `ResponseHelper` - Standardized API responses
- `Roles` - Role constants

### DevConnect.Tests
Contains unit and integration tests:
- `UserServiceTests` - Service layer testing
- `PostServiceTests` - Entity and repository testing

## 🔍 Key Learning Points

1. **Clean Architecture** - How to structure large applications
2. **Separation of Concerns** - Each layer has a specific responsibility
3. **Dependency Injection** - Loose coupling between components
4. **Entity Framework** - Modern data access patterns
5. **RESTful APIs** - Proper HTTP verb usage and status codes
6. **Validation** - Multiple layers of validation
7. **Error Handling** - Consistent error responses
8. **Testing** - Comprehensive testing strategies
9. **Documentation** - Self-documenting code with XML comments
10. **Best Practices** - Industry-standard patterns and practices

## 🧪 Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test class
dotnet test --filter "ClassName=UserServiceTests"
```

## 📝 API Documentation

After running the application, visit `/swagger` to see the interactive API documentation with:
- All available endpoints
- Request/response schemas
- Try-it-out functionality
- Example payloads

## 🤝 Contributing

This is an educational project demonstrating .NET Core concepts. Feel free to:
- Extend functionality
- Add new features
- Improve existing code
- Add more tests
- Enhance documentation

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)
- [Clean Architecture Guide](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [RESTful API Design](https://restfulapi.net/)

## 📄 License

This project is for educational purposes. Feel free to use it as a learning resource.# DevConnect-API
