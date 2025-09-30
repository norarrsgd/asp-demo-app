# Configurations

DemoApp uses a layered configuration approach with environment-specific settings, JWT authentication, and secure connection management.

## 🔧 Configuration Structure

### Base Configuration Files
Each feature maintains its own configuration:
- `appsettings.json` - Base settings
- `appsettings.Development.json` - Development overrides
- `appsettings-basis.json` - Template/reference settings

## 🔐 Authentication Configuration

### JWT Settings
JWT authentication is configured in both Auth and User APIs:

```json
{
  "JwtSettings": {
    "SecretKey": "your-key-here",
    "Issuer": "TaskManagerApi",
    "Audience": "TaskManagerClients",
    "ExpirationMinutes": 30,
    "RefreshTokenExpirationMinutes": 60
  }
}
```

**Configuration Model:**
```csharp
public record JwtSettings
{
    public string SecretKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpirationMinutes { get; init; }
    public int RefreshTokenExpirationMinutes { get; init; }
}
```

### Client Credentials
OAuth2 client credentials configuration:

```json
{
  "ClientCredentials": {
    "ValidClients": [
      {
        "ClientId": "your-client-id-here",
        "ClientSecret": "your-client-secret-here",
        "Name": "Demo Client"
      }
    ]
  }
}
```

## 🗄️ Database Configuration

### Connection Strings
Environment-specific database connections:

```json
{
  "ConnectionStrings": {
    "Development": "your-connection-string-here",
    "Production": "your-connection-string-here",
    "Testing": "your-connection-string-here"
  }
}
```

**Usage Pattern:**
```csharp
// Dynamic connection string selection based on environment
string environment = builder.Environment.EnvironmentName;
builder.Services.AddScoped<IDbConnection>(_ =>
    new NpgsqlConnection(builder.Configuration.GetConnectionString(environment)));
```

### Database Provider
- **Primary Database**: PostgreSQL
- **ORM**: Dapper for lightweight data access
- **Connection Management**: Scoped `IDbConnection` instances

## 📝 Logging Configuration

### Structured Logging
JSON-based logging configuration:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**Key Features:**
- Structured logging with correlation IDs
- Environment-specific log levels
- Performance and error tracking

## 🛡️ Security Configuration

### HTTPS and CORS
```json
{
  "AllowedHosts": "*"
}
```

**Security Features:**
- HTTPS redirection enforced
- JWT bearer token validation
- Rate limiting for API protection
- Secure headers and CORS policies

### Rate Limiting
Dynamic rate limiting configuration in User API:

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("PerUserPolicy", httpContext =>
        RateLimitPartition.CreateFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new()
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }
        )
    );
});
```

## ⚙️ Service Registration

### Authentication Services (Auth API)
```csharp
// JWT Configuration
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<ClientCredentialsSettings>(builder.Configuration.GetSection("ClientCredentials"));

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            ClockSkew = TimeSpan.Zero
        };
    });
```

### Data Access Services
```csharp
// Database connection
builder.Services.AddScoped<IDbConnection>(_ =>
    new NpgsqlConnection(builder.Configuration.GetConnectionString(environment)));

// Repository and service registration
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
```

## 🔄 Configuration Patterns

### Options Pattern
Strongly-typed configuration using the Options pattern:

```csharp
// Configuration binding
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// Dependency injection
public class AuthenticationService(IOptions<JwtSettings> jwtSettings) : IAuthenticationService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;
}
```

### Environment-Specific Overrides
Configuration hierarchy:
1. `appsettings.json` (base settings)
2. `appsettings.{Environment}.json` (environment overrides)
3. Environment variables (runtime overrides)
4. Command-line arguments (highest precedence)

## 🚀 Deployment Configuration

### Environment Variables
For production deployment, sensitive settings should be configured via environment variables:

```bash
# JWT Configuration
JWT_SETTINGS__SECRET_KEY=your-production-secret-key-here
JWT_SETTINGS__ISSUER=your-production-issuer-here

# Database Configuration  
CONNECTION_STRINGS__PRODUCTION=your-production-db-connection-here

# Client Credentials
CLIENT_CREDENTIALS__VALID_CLIENTS__0__CLIENT_ID=your-production-client-id-here
CLIENT_CREDENTIALS__VALID_CLIENTS__0__CLIENT_SECRET=your-production-client-secret-here
```

### Azure Configuration
For Azure deployments:
- Use Azure Key Vault for secrets management
- Configure Azure App Configuration for feature flags
- Leverage Azure Database for PostgreSQL managed service

## 📋 Configuration Checklist

### Development Setup
- [ ] Update JWT `SecretKey` with development key
- [ ] Configure local PostgreSQL connection string
- [ ] Set up client credentials for testing
- [ ] Verify logging levels for debugging

### Production Setup
- [ ] Generate secure JWT secret key (minimum 256 bits)
- [ ] Configure production database connection
- [ ] Set up production client credentials
- [ ] Enable appropriate logging levels
- [ ] Configure HTTPS certificates
- [ ] Set up monitoring and health checks

---

*Ensure all sensitive configuration values are properly secured and never committed to source control.*