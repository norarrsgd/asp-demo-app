# Coding Conventions

DemoApp follows modern C# 12 conventions with .NET 9, emphasizing explicit types, readability, and contemporary language features. These conventions are **non-negotiable** as per the project constitution.

## 🎯 Core Principles

### 1. Explicit Types & Readability (NON-NEGOTIABLE)
- Use explicit type declarations for public APIs and method signatures
- Favor descriptive variable names over short, cryptic ones
- All public interfaces must be fully typed and documented

```csharp
// ✅ Good - Explicit types
public ServiceResponse<TokenResponse?> Authenticate(TokenRequest request)
{
    ClientCredential? clientCredential = ValidateClientCredentials(request.ClientId, request.ClientSecret);
    return new ServiceResponse<TokenResponse?> { Data = response };
}

// ❌ Avoid - Unclear types
var result = DoSomething();
```

## 🔧 Modern C# Features Usage

### Primary Constructors
Extensively used for dependency injection in services and repositories:

```csharp
// Services with primary constructors
public class AuthenticationService(
    IOptions<JwtSettings> jwtSettings, 
    IOptions<ClientCredentialsSettings> clientSettings, 
    IUserRepository userRepo) : IAuthenticationService

// Repositories with primary constructors  
public class UserRepository(IDbConnection db) : IUserRepository
```

### Record Types
Used for DTOs and configuration models:

```csharp
// Configuration records
public record JwtSettings
{
    public string SecretKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public int ExpirationMinutes { get; init; }
}

// DTO records
public record ClientCredential
{
    public string ClientId { get; init; } = string.Empty;
    public string ClientSecret { get; init; } = string.Empty;
}
```

### Collection Expressions
Modern collection initialization syntax:

```csharp
// Collection expressions for lists
public List<string> Roles { get; set; } = [];

// Dictionary initialization
private readonly Dictionary<string, string> _claims = [];
```

### Target-Typed New Expressions
Concise object creation when type is obvious:

```csharp
// Target-typed new
return new()
{
    Data = new()
    {
        AccessToken = token,
        TokenType = Constants.AuthType,
        ExpiresIn = _jwtSettings.ExpirationMinutes
    }
};

// Token validation parameters
options.TokenValidationParameters = new()
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true
};
```

### Switch Expressions
Pattern matching for cleaner conditional logic:

```csharp
// Switch expressions for authentication
async Task<ServiceResponse<TokenResponse?>> IAuthenticationService.Authenticate(TokenRequest request)
    => request.GrantType switch
    {
        Constants.GrantTypes.ClientCredentials => _AuthenticateClientCredentials(request),
        Constants.GrantTypes.Password => await _AuthenticateUserCredentials(request),
        Constants.GrantTypes.RefreshToken => await _AuthenticateRefreshToken(request),
        _ => new() { Http = HttpStatusCode.BadRequest }
    };
```

### Expression Bodies
Single-line methods and properties:

```csharp
// Expression-bodied members
public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    => endpoints.MapPost("api/auth/token", GetToken);

// Expression-bodied properties in records
public record BaseEntity
{
    public string Id { get; init; } = string.Empty;
    public DateTime? Created { get; init; }
}
```

## 📁 File Organization

### Global Using Statements
Each feature has organized global usings:

```csharp
// features/auth/GlobalUsings.cs
// System namespaces
global using System.IdentityModel.Tokens.Jwt;
global using System.Security.Claims;
global using System.Text;

// Microsoft namespaces
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.Tokens;

// Project namespaces
global using Common;
```

### Namespace Conventions
- Feature-based namespaces: `Auth.Api.Services`, `User.Api.Endpoints`
- Shared libraries: `Common`, `Models.User`, `Repository.User`
- Interface folders: `Services.Interface`, `Repository.User.Interface`

## 🔒 Nullability and Safety

### Nullable Reference Types
Enabled project-wide with `<Nullable>enable</Nullable>`:

```csharp
// Explicit nullable annotations
public string? RefreshToken { get; init; }
public ClientCredential? ValidateClientCredentials(string clientId, string clientSecret)

// Non-nullable with defaults
public string Username { get; set; } = string.Empty;
public List<string> Roles { get; set; } = [];
```

### Null Checks and Validation
```csharp
// Defensive programming
if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    return new() { Http = HttpStatusCode.BadRequest };

// Null conditional operators
context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"
```

## 🎨 Code Style

### Method Naming
- Public methods: PascalCase (`Authenticate`, `ValidateToken`)
- Private methods: _PascalCase with underscore (`_AuthenticateClientCredentials`)
- Extension methods: PascalCase (`MapAuthEndpoints`, `MapUserEndpoints`)

### Constants and Structures
```csharp
public struct Constants
{
    public const string AuthType = "Bearer";
    
    public struct GrantTypes
    {
        public const string ClientCredentials = "client_credentials";
        public const string Password = "password";
    }
}
```

### Error Handling
Structured error responses with appropriate HTTP status codes:

```csharp
return Results.BadRequest(new
{
    error = "invalid_request",
    error_description = "Client ID and Client Secret are required"
});
```

## ⚙️ Project Configuration

### Build Properties
All projects use strict compilation settings:

```xml
<PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
</PropertyGroup>
```

### Code Analysis
- Roslyn analyzers enabled
- EditorConfig for consistent formatting
- Warnings treated as errors for code quality

## 📋 Best Practices Checklist

- ✅ Use explicit types for public APIs
- ✅ Leverage primary constructors for DI
- ✅ Use record types for DTOs and configuration
- ✅ Employ collection expressions for modern syntax
- ✅ Apply target-typed new when type is clear
- ✅ Use switch expressions for pattern matching
- ✅ Implement expression bodies for simple methods
- ✅ Organize global usings by category
- ✅ Enable nullable reference types
- ✅ Follow consistent naming conventions

---

*These conventions ensure code readability, maintainability, and leverage the full power of modern C# features.*