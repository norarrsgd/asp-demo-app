# Project Structure

DemoApp follows a **feature-first architecture** where code is organized by business capabilities rather than technical layers. This approach improves maintainability and reduces cross-file navigation.

## 📁 Root Structure

```
demo-app/
├── .specify/                    # Development workflow and templates
├── common/                      # Shared utilities and constants
├── features/                    # Feature-specific microservices
│   ├── auth/                   # Authentication service
│   ├── user/                   # User management service
│   ├── logging/                # Logging infrastructure (planned)
│   └── middleware/             # Shared middleware (planned)
├── models/                      # Domain entities and DTOs
├── repository/                  # Data access layer
├── docs/                       # Project documentation
├── DemoApp.slnx               # Solution file
└── DemoApp.sln.DotSettings.user # IDE settings
```

## 🎯 Feature-First Organization

Each feature under `/features` is a self-contained microservice with its own:

### Auth Feature (`/features/auth/`)
```
auth/
├── Auth.Api.csproj            # Project file
├── Program.cs                 # Application entry point
├── GlobalUsings.cs            # Global using statements
├── appsettings*.json          # Configuration files
├── Endpoints/                 # HTTP endpoints
│   └── AuthEndpoints.cs       # Token and validation endpoints
├── Models/                    # Auth-specific DTOs
│   ├── ClientCredential.cs    # Client authentication model
│   ├── TokenRequest.cs        # Token request DTO
│   ├── TokenResponse.cs       # Token response DTO
│   └── UserCredential.cs      # User authentication model
└── Services/                  # Business logic
    ├── AuthenticationService.cs # Main auth service
    └── Interface/             # Service contracts
```

### User Feature (`/features/user/`)
```
user/
├── User.Api.csproj           # Project file
├── Program.cs                # Application entry point
├── GlobalUsings.cs           # Global using statements
├── appsettings*.json         # Configuration files
├── Endpoints/                # HTTP endpoints
│   └── UserEndpoints.cs      # User CRUD endpoints
├── Properties/               # Assembly properties
└── Services/                 # Business logic
    └── UserService.cs        # User management service
```

## 📦 Shared Components

### Common Library (`/common/`)
Contains shared utilities used across features:
- `Constants.cs` - Application-wide constants
- `JwtSettings.cs` - JWT configuration model
- `ServiceResponse.cs` - Standardized API response wrapper

### Models Library (`/models/`)
Domain entities and shared DTOs:
- `BaseEntity.cs` - Base class for all entities
- `User/` - User-related domain models

### Repository Library (`/repository/`)
Data access layer with repository pattern:
- Abstract data access from business logic
- PostgreSQL with Dapper ORM integration
- Interface-based design for testability

## 🏛️ Architectural Principles

### 1. Feature Boundaries
- Each feature is independently deployable
- Features communicate via well-defined APIs
- Minimal cross-feature dependencies

### 2. Dependency Direction
```
Features → Common ← Models ← Repository
     ↓
  Services → Repository → Models
```

### 3. Project References
Each feature API project references:
- `Common.csproj` - Shared utilities
- `Models.csproj` - Domain entities
- `Repository.csproj` - Data access

### 4. Configuration Isolation
- Each feature has its own `appsettings.json`
- Environment-specific configurations
- Shared settings in common library

## 🔧 Development Workflow

The `.specify/` folder contains development tools and templates:
- Scripts for feature creation and management
- Template files for consistent structure
- Documentation templates
- Project constitution and guidelines

## 📝 Naming Conventions

- **Projects**: `[Feature].Api.csproj` (e.g., `Auth.Api.csproj`)
- **Namespaces**: `[Feature].Api.[Layer]` (e.g., `Auth.Api.Services`)
- **Endpoints**: `[Entity]Endpoints.cs` (e.g., `UserEndpoints.cs`)
- **Services**: `[Entity]Service.cs` (e.g., `AuthenticationService.cs`)
- **Models**: Descriptive names with clear purpose (e.g., `TokenRequest.cs`)

## 🎯 Benefits of This Structure

1. **Maintainability** - Related code is co-located
2. **Scalability** - Easy to add new features
3. **Team Productivity** - Clear ownership boundaries
4. **Testing** - Each feature can be tested independently
5. **Deployment** - Features can be deployed separately

---

*This structure aligns with the project constitution's Feature-First principle for optimal code organization.*