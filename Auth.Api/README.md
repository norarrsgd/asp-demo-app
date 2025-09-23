# Task Manager Authentication API

This API provides JWT token authentication using the Client Credentials OAuth 2.0 flow. The API is built using ASP.NET Core minimal APIs for a lightweight, high-performance authentication service.

## Architecture

This service uses:
- **Minimal APIs** for lightweight, high-performance endpoints
- **JWT tokens** for secure authentication
- **Client Credentials OAuth 2.0 flow** for machine-to-machine authentication
- **Dependency injection** for service management

## Configuration

### JWT Settings
Configure the following settings in `appsettings.json`:

```json
{
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-that-should-be-at-least-32-characters-long",
    "Issuer": "TaskManagerApi",
    "Audience": "TaskManagerClients",
    "ExpirationMinutes": 60
  }
}
```

### Client Credentials
Define valid clients in the configuration:

```json
{
  "ClientCredentials": {
    "ValidClients": [
      {
        "ClientId": "task-manager-client",
        "ClientSecret": "your-client-secret-here",
        "Name": "Default Task Manager Client"
      }
    ]
  }
}
```

## API Endpoints

### POST `/api/auth/token`

Authenticates a client and returns a JWT access token.

**Request Body:**
```json
{
  "clientId": "task-manager-client",
  "clientSecret": "your-client-secret-here",
  "grantType": "client_credentials"
}
```

**Example Request:**
```bash
curl -X POST "http://localhost:5283/api/auth/token" \
  -H "Content-Type: application/json" \
  -d '{
    "clientId": "task-manager-client",
    "clientSecret": "your-client-secret-here",
    "grantType": "client_credentials"
  }'
```

**Success Response (200 OK):**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 3600,
  "scope": "api"
}
```

## Authentication Flow

### Step 1: Obtain Access Token

Make a POST request to the token endpoint with your client credentials as shown above.

### Step 2: Use Access Token

Include the access token in the Authorization header for protected endpoints:

```bash
curl -X GET "http://localhost:5283/api/protected-endpoint" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

## Error Responses

### Invalid Client Credentials (401 Unauthorized)
```json
{
  "error": "invalid_client",
  "error_description": "Invalid client credentials"
}
```

### Missing Credentials (400 Bad Request)
```json
{
  "error": "invalid_request",
  "error_description": "Client ID and Client Secret are required"
}
```

### Unauthorized Access (401 Unauthorized)
When accessing protected endpoints without a valid token, you'll receive a 401 Unauthorized response.

## Development

### Running the Application

1. Clone the repository
2. Configure your `appsettings.json` with appropriate values
3. Run the application:
   ```bash
   dotnet run
   ```

### Testing the API

The API includes OpenAPI/Swagger documentation available at `/openapi/v1.json` when running in development mode.

## Security Notes

1. **Secret Key**: Use a strong, random secret key of at least 32 characters in production
2. **Client Secrets**: Store client secrets securely and rotate them regularly
3. **HTTPS**: Always use HTTPS in production environments
4. **Token Expiration**: Configure appropriate token expiration times based on your security requirements
5. **Environment Variables**: Consider using environment variables for sensitive configuration values
6. **Rate Limiting**: Consider implementing rate limiting for the token endpoint in production

## Dependencies

- ASP.NET Core 9.0
- Microsoft.AspNetCore.Authentication.JwtBearer
- Microsoft.AspNetCore.OpenApi
- System.IdentityModel.Tokens.Jwt
