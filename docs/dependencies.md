# Dependencies

DemoApp leverages modern .NET 9 packages and follows a clean dependency structure across its microservices architecture. This document outlines the project dependencies, package choices, and dependency management strategies.

## 📦 Project Structure Overview

### Solution Dependencies
```
DemoApp Solution
├── Common.csproj              # Shared utilities and constants
├── Models.csproj              # Domain entities and DTOs
├── Repository.csproj          # Data access layer
├── Auth.Api.csproj           # Authentication microservice
└── User.Api.csproj           # User management microservice
```

### Dependency Flow
```
Auth.Api ─┐
          ├─→ Common ←─ User.Api
          ├─→ Models ←─┘
          └─→ Repository ←─┘
```

## 🎯 Framework and Runtime

### Base Platform
- **.NET 9.0** - Latest LTS framework
- **C# 12** - Modern language features
- **ASP.NET Core 9.0** - Web framework with minimal APIs

### Project Configuration
All projects share common build properties:

```xml
<PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
</PropertyGroup>
```

## 🔐 Authentication & Security

### JWT Authentication
**Auth.Api.csproj** and **User.Api.csproj**:

```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="9.0.9" />
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.14.0" />
```

**Key Features:**
- JWT token generation and validation
- Bearer token authentication
- Symmetric key signing
- Claims-based authorization

### Security Dependencies
- **Microsoft.IdentityModel.Tokens** - Token validation and signing
- **System.Security.Claims** - Claims-based identity
- **System.Text** - Encoding utilities for JWT secrets

## 🗄️ Data Access

### Database Connectivity
**Repository.csproj** and consuming APIs:

```xml
<PackageReference Include="Npgsql" Version="9.0.9" />
<PackageReference Include="Dapper" Version="2.1.35" />
```

**Technology Stack:**
- **PostgreSQL** - Primary database engine
- **Npgsql** - .NET PostgreSQL data provider
- **Dapper** - Lightweight ORM for performance
- **System.Data** - Database abstraction interfaces

### Data Access Pattern
- **Connection Management** - Scoped `IDbConnection` instances
- **Async Operations** - Non-blocking database calls
- **Parameter Binding** - SQL injection prevention
- **Transaction Support** - Built-in transaction handling

## 🌐 API and Documentation

### OpenAPI Support
**Auth.Api.csproj** and **User.Api.csproj**:

```xml
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="9.0.9" />
<PackageReference Include="Microsoft.OpenApi" Version="2.3.2" />
```

**Features:**
- Automatic API documentation generation
- Swagger UI integration
- Request/response schema validation
- Interactive API testing

### JSON Serialization
```xml
<PackageReference Include="System.Text.Json" Version="9.0.9" />
```

**Configuration:**
- High-performance JSON serialization
- Customizable naming policies
- Source generation support
- Modern async streaming

## ⚡ Performance and Scalability

### Rate Limiting
**User.Api.csproj**:

```xml
<PackageReference Include="System.Threading.RateLimiting" Version="9.0.9" />
```

**Implementation:**
- Fixed window rate limiting
- Per-IP address throttling
- Configurable limits and windows
- Queue management for burst traffic

### Memory Management
- **Span<T>** and **Memory<T>** - Zero-allocation string operations
- **ArrayPool<T>** - Reusable buffer management
- **ValueTask** - Reduced async allocations
- **IAsyncEnumerable** - Streaming data processing

## 🎛️ Configuration Management

### Options Pattern
Built-in .NET configuration system:

```csharp
// Strongly-typed configuration
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<ClientCredentialsSettings>(builder.Configuration.GetSection("ClientCredentials"));
```

**Features:**
- Environment-specific overrides
- JSON configuration files
- Environment variable support
- Command-line argument binding

### Configuration Sources
- **appsettings.json** - Base configuration
- **appsettings.{Environment}.json** - Environment overrides
- **Environment Variables** - Runtime configuration
- **Azure Key Vault** - Secure secrets management (future)

## 🔍 Development and Quality

### Code Analysis
All projects enable strict analysis:

```xml
<PropertyGroup>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <WarningsAsErrors />
    <NoWarn>CS1591</NoWarn> <!-- Missing XML documentation -->
</PropertyGroup>
```

**Quality Tools:**
- **Roslyn Analyzers** - Static code analysis
- **EditorConfig** - Consistent formatting
- **StyleCop** - Code style enforcement
- **SonarQube** - Code quality metrics (future)

### Testing Framework
Planned testing dependencies:

```xml
<!-- Unit Testing -->
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
<PackageReference Include="NUnit" Version="4.0.1" />
<PackageReference Include="NUnit3TestAdapter" Version="4.5.0" />

<!-- Mocking -->
<PackageReference Include="Moq" Version="4.20.69" />
<PackageReference Include="FluentAssertions" Version="6.12.0" />

<!-- Integration Testing -->
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="9.0.0" />
<PackageReference Include="Testcontainers.PostgreSql" Version="3.6.0" />
```

## 🐳 Containerization

### Docker Support
Future containerization dependencies:

```dockerfile
# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base

# Build environment
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
```

**Container Features:**
- Multi-stage builds for optimization
- Alpine Linux for reduced image size
- Health check endpoints
- Non-root user execution

## 📊 Monitoring and Observability

### Logging Infrastructure
Built-in ASP.NET Core logging:

```csharp
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddJsonConsole();
    config.SetMinimumLevel(LogLevel.Information);
});
```

### Future Observability Stack
Planned monitoring dependencies:

```xml
<!-- Application Performance Monitoring -->
<PackageReference Include="Microsoft.ApplicationInsights.AspNetCore" Version="2.21.0" />

<!-- Structured Logging -->
<PackageReference Include="Serilog.AspNetCore" Version="8.0.0" />
<PackageReference Include="Serilog.Sinks.Console" Version="5.0.1" />

<!-- Metrics -->
<PackageReference Include="OpenTelemetry.Extensions.Hosting" Version="1.6.0" />
<PackageReference Include="OpenTelemetry.Instrumentation.AspNetCore" Version="1.5.1-beta.1" />
```

## 🚀 Deployment Dependencies

### Cloud Platform Support
Azure-specific packages (future):

```xml
<!-- Azure Integration -->
<PackageReference Include="Azure.Extensions.AspNetCore.Configuration.Secrets" Version="1.3.2" />
<PackageReference Include="Azure.Identity" Version="1.10.4" />

<!-- Service Bus -->
<PackageReference Include="Azure.Messaging.ServiceBus" Version="7.17.4" />

<!-- Storage -->
<PackageReference Include="Azure.Storage.Blobs" Version="12.19.1" />
```

## 📋 Dependency Management Strategy

### Version Management
- **Central Package Management** - Directory.Build.props for version consistency
- **Semantic Versioning** - Careful major version updates
- **Security Updates** - Regular security patch application
- **LTS Framework** - Stable .NET platform targeting

### Package Selection Criteria
1. **Microsoft First-Party** - Prefer official Microsoft packages
2. **Community Standards** - Well-established open-source libraries
3. **Performance** - Benchmark-driven package selection
4. **Security** - Regular vulnerability scanning
5. **Maintenance** - Active development and support

### Dependency Audit
Regular dependency health checks:
- **Vulnerability scanning** - Security issue identification
- **License compliance** - Legal requirement verification
- **Performance impact** - Package overhead assessment
- **Update compatibility** - Breaking change analysis

---

*This dependency structure provides a solid foundation for scalable, maintainable, and secure microservices architecture.*