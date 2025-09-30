# Repositories

DemoApp implements the Repository pattern to abstract data access and provide a clean separation between business logic and data persistence. All repositories use PostgreSQL with Dapper ORM for lightweight, performant data operations.

## 🏗️ Repository Architecture

### Core Pattern
The repository pattern provides:
- **Abstraction** - Business logic independent of data storage
- **Testability** - Easy mocking for unit tests  
- **Consistency** - Standardized data access patterns
- **Flexibility** - Easy database provider switching

### Structure Overview
```
repository/
├── Repository.csproj           # Shared repository project
├── User/                       # User domain repositories
│   ├── UserRepository.cs       # User data access implementation
│   └── Interface/              # Repository contracts
│       └── IUserRepository.cs  # User repository interface
└── [Future]/                   # Additional domain repositories
    ├── AuthRepository.cs       # Authentication data access
    └── Interface/              # Additional interfaces
```

## 🔧 Implementation Pattern

### Repository Base Structure
All repositories follow a consistent pattern:

```csharp
// Interface definition
public interface IUserRepository
{
    Task<UserProfile?> GetByIdAsync(string id);
    Task<UserProfile?> GetByEmailAsync(string email);
    Task<string> CreateAsync(UserProfile user);
    // Additional methods...
}

// Implementation with primary constructor
public class UserRepository(IDbConnection db) : IUserRepository
{
    // Dapper-based data access methods
}
```

### Dependency Injection
Repositories are registered as scoped services:

```csharp
// Service registration
builder.Services.AddScoped<IDbConnection>(_ =>
    new NpgsqlConnection(builder.Configuration.GetConnectionString(environment)));

builder.Services.AddScoped<IUserRepository, UserRepository>();
```

## 🗄️ Data Access Technology

### Dapper ORM
Chosen for its:
- **Performance** - Minimal overhead over raw SQL
- **Simplicity** - Direct SQL control with object mapping
- **Flexibility** - Complex queries and stored procedures support
- **Type Safety** - Compile-time query validation

### PostgreSQL Integration
- **Connection Management** - Scoped `IDbConnection` instances
- **Environment-Specific** - Dynamic connection string selection
- **Transaction Support** - Built-in transaction handling
- **Modern Features** - JSON columns, advanced indexing

## 🎯 Repository Responsibilities

### Data Access Only
Repositories handle:
- ✅ CRUD operations
- ✅ Query execution  
- ✅ Data mapping
- ✅ Connection management
- ✅ Basic data validation

### Business Logic Exclusion
Repositories do NOT handle:
- ❌ Business rules validation
- ❌ Authentication/authorization
- ❌ Caching strategies
- ❌ Cross-domain operations
- ❌ External service calls

## 🔄 Usage Patterns

### Service Layer Integration
Services consume repositories through dependency injection:

```csharp
public class UserService(IUserRepository repo) : IUserService
{
    public async Task<ServiceResponse<UserProfile?>> GetUserByIdAsync(string id)
    {
        // Business logic here
        UserProfile? user = await repo.GetByIdAsync(id);
        
        if (user == null)
            return new() { Http = HttpStatusCode.NotFound };
            
        return new() { Data = user };
    }
}
```

### Error Handling
Repositories use defensive programming:
- **Null checks** for parameters
- **Exception handling** for database operations
- **Connection disposal** managed by DI container
- **Transaction rollback** for complex operations

## 📊 Query Patterns

### Simple Queries
Direct Dapper mapping for straightforward operations:

```csharp
public async Task<UserProfile?> GetByIdAsync(string id)
{
    const string sql = "SELECT * FROM user_profiles WHERE id = @Id AND is_deleted = false";
    return await db.QueryFirstOrDefaultAsync<UserProfile>(sql, new { Id = id });
}
```

### Complex Queries  
Multi-table joins and aggregations:

```csharp
public async Task<UserWithAccount?> GetUserWithAccountAsync(string id)
{
    const string sql = @"
        SELECT up.*, ua.* 
        FROM user_profiles up
        INNER JOIN user_accounts ua ON up.user_account_id = ua.id
        WHERE up.id = @Id AND up.is_deleted = false";
        
    return await db.QueryAsync<UserProfile, UserAccount, UserWithAccount>(
        sql, 
        (profile, account) => new UserWithAccount(profile, account),
        new { Id = id },
        splitOn: "id"
    ).FirstOrDefaultAsync();
}
```

## 🧪 Testing Strategy

### Repository Testing
Each repository has corresponding tests:
- **Unit tests** with in-memory databases
- **Integration tests** with test PostgreSQL instances  
- **Contract tests** validating interface compliance
- **Performance tests** for query optimization

### Mocking in Services
Service tests mock repository interfaces:

```csharp
[Test]
public async Task GetUserById_UserExists_ReturnsUser()
{
    // Arrange
    var mockRepo = new Mock<IUserRepository>();
    mockRepo.Setup(r => r.GetByIdAsync("123"))
           .ReturnsAsync(new UserProfile { Id = "123" });
    
    var service = new UserService(mockRepo.Object);
    
    // Act & Assert
    var result = await service.GetUserByIdAsync("123");
    Assert.That(result.Data, Is.Not.Null);
}
```

## 🚀 Performance Considerations

### Connection Management
- **Scoped lifetime** - One connection per request
- **Connection pooling** - Built-in PostgreSQL pooling
- **Async operations** - Non-blocking database calls
- **Proper disposal** - Managed by DI container

### Query Optimization
- **Explicit SQL** - No hidden ORM queries
- **Parameterized queries** - SQL injection prevention
- **Index utilization** - Database-optimized queries
- **Result streaming** - Memory-efficient data retrieval

## 📈 Future Enhancements

### Planned Repository Features
- **Generic repository base** - Common CRUD operations
- **Specification pattern** - Complex query building
- **Caching layer** - Redis-backed query caching
- **Audit logging** - Change tracking for entities
- **Bulk operations** - Efficient batch processing

### Multi-Database Support
Future consideration for:
- **Read replicas** - Query performance scaling
- **Sharding strategies** - Data partitioning
- **NoSQL integration** - Document storage for specific domains
- **Event sourcing** - Audit trail and replay capabilities

---

*The repository pattern provides a solid foundation for data access while maintaining clean architecture principles and testability.*