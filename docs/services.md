# Services

DemoApp implements a service layer that encapsulates business logic and orchestrates operations between controllers/endpoints and data repositories. Services provide a clean abstraction for complex business operations while maintaining separation of concerns.

## 🏗️ Service Architecture

### Service Layer Purpose
The service layer provides:
- **Business Logic Encapsulation** - Core domain rules and operations
- **Transaction Coordination** - Multi-repository operations
- **Validation** - Business rule enforcement
- **Response Standardization** - Consistent API responses
- **Cross-Cutting Concerns** - Logging, caching, security

### Location and Organization
Services are organized within each feature's folder structure:

```
features/
├── auth/
│   └── Services/
│       ├── AuthenticationService.cs    # JWT token operations
│       └── Interface/
│           └── IAuthenticationService.cs
├── user/
│   └── Services/
│       ├── UserService.cs              # User management operations  
│       └── Interface/
│           └── IUserService.cs
└── [future-features]/
    └── Services/                       # Additional business services
```

## 🔧 Service Implementation Patterns

### Interface-First Design
All services implement explicit interfaces for testability:

```csharp
// Interface definition
public interface IAuthenticationService
{
    Task<ServiceResponse<TokenResponse?>> Authenticate(TokenRequest request);
    Task<ServiceResponse<bool>> ValidateToken(string token);
}

// Implementation with primary constructor
public class AuthenticationService(
    IOptions<JwtSettings> jwtSettings,
    IOptions<ClientCredentialsSettings> clientSettings,
    IUserRepository userRepo) : IAuthenticationService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;
    // Implementation details...
}
```

### Dependency Injection Registration
Services are registered as scoped dependencies:

```csharp
// Service registration in Program.cs
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserService, UserService>();
```

## 🎯 Service Responsibilities

### Core Business Logic
Services handle:
- ✅ **Business rule validation** - Domain-specific constraints
- ✅ **Workflow orchestration** - Multi-step operations  
- ✅ **Data transformation** - DTO mapping and processing
- ✅ **Security enforcement** - Authorization checks
- ✅ **Transaction management** - Multi-repository coordination

### External Dependencies
Services coordinate with:
- ✅ **Repositories** - Data persistence operations
- ✅ **Configuration** - Application settings
- ✅ **External APIs** - Third-party integrations
- ✅ **Caching** - Performance optimization
- ✅ **Logging** - Operational observability



## 📊 Response Standardization

### ServiceResponse Pattern
All services return standardized responses:

```csharp
public class ServiceResponse<T>
{
    public T? Data { get; set; }
    public HttpStatusCode Http { get; set; } = HttpStatusCode.OK;
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = [];
    public bool IsSuccess => (int)Http >= 200 && (int)Http < 300;
}
```

### Usage Pattern
Consistent response handling across all services:

```csharp
public async Task<ServiceResponse<UserProfile?>> GetUserByIdAsync(string id)
{
    if (string.IsNullOrWhiteSpace(id))
        return new() { Http = HttpStatusCode.BadRequest, Message = "User ID is required" };

    UserProfile? user = await repo.GetByIdAsync(id);
    
    if (user == null)
        return new() { Http = HttpStatusCode.NotFound, Message = "User not found" };
        
    return new() { Data = user };
}
```

## 🔄 Service Coordination

### Endpoint Integration
Services are consumed by minimal API endpoints:

```csharp
public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/users/{id}", GetUserById)
                 .RequireAuthorization();
    }

    private static async Task<IResult> GetUserById(string id, IUserService userService)
    {
        ServiceResponse<UserProfile?> response = await userService.GetUserByIdAsync(id);
        
        return response.IsSuccess 
            ? Results.Ok(response.Data)
            : Results.StatusCode((int)response.Http);
    }
}
```

### Cross-Service Communication
Future pattern for service-to-service calls:

```csharp
public class UserService(IUserRepository repo, IAuthenticationService authService) : IUserService
{
    public async Task<ServiceResponse<UserProfile?>> GetAuthenticatedUserAsync(string token)
    {
        // Validate token through auth service
        var tokenValidation = await authService.ValidateToken(token);
        if (!tokenValidation.IsSuccess)
            return new() { Http = HttpStatusCode.Unauthorized };
            
        // Proceed with user operations
        // ...
    }
}
```

## 🧪 Testing Strategy

### Service Testing Approach
Comprehensive testing at the service layer:

```csharp
[TestFixture]
public class UserServiceTests
{
    private Mock<IUserRepository> _mockRepo;
    private UserService _userService;

    [SetUp]
    public void SetUp()
    {
        _mockRepo = new Mock<IUserRepository>();
        _userService = new UserService(_mockRepo.Object);
    }

    [Test]
    public async Task GetUserById_ValidId_ReturnsUser()
    {
        // Arrange
        var expectedUser = new UserProfile { Id = "123", Email = "test@example.com" };
        _mockRepo.Setup(r => r.GetByIdAsync("123")).ReturnsAsync(expectedUser);

        // Act
        var result = await _userService.GetUserByIdAsync("123");

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data.Email, Is.EqualTo("test@example.com"));
    }
}
```

### Testing Patterns
- **Unit Tests** - Business logic validation
- **Integration Tests** - End-to-end service operations
- **Mock Dependencies** - Repository and external service mocking
- **Behavior Verification** - Service contract compliance

## 🚀 Performance and Scalability

### Async Operations
All service methods use async/await patterns:
- **Non-blocking I/O** - Database and external API calls
- **Scalable concurrency** - Thread pool optimization
- **Cancellation support** - Request timeout handling

### Caching Strategy
Future caching implementation:
- **Memory caching** - Frequently accessed data
- **Distributed caching** - Redis for multi-instance scenarios
- **Cache invalidation** - Event-driven cache updates
- **Cache-aside pattern** - Service-managed caching

## 📈 Future Service Enhancements

### Advanced Patterns
Planned service layer improvements:
- **Command/Query Separation** - CQRS implementation
- **Event-Driven Architecture** - Domain event publishing
- **Saga Pattern** - Distributed transaction management
- **Circuit Breaker** - Resilience for external dependencies

### Cross-Cutting Concerns
Service middleware and aspects:
- **Audit Logging** - Operation tracking
- **Performance Monitoring** - Response time metrics
- **Security Policies** - Role-based access control
- **Rate Limiting** - Service-level throttling

---

*The service layer provides a robust foundation for business logic while maintaining clean architecture principles and comprehensive testability.*