using System.Data;
using Auth.Api.Endpoints;
using Auth.Api.Models;
using Auth.Api.Services;
using Auth.Api.Services.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Npgsql;
using Repository.User;
using Repository.User.Interface;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Configure authentication settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<ClientCredentialsSettings>(builder.Configuration.GetSection("ClientCredentials"));

// Configure JWT Authentication
JwtSettings? jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
if (jwtSettings != null)
{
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
}

// Configure Authorization
builder.Services.AddAuthorization();

string environment = builder.Environment.EnvironmentName;
builder.Services.AddScoped<IDbConnection>(_ =>
	new NpgsqlConnection(builder.Configuration.GetConnectionString("Development")));

// Register authentication service
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

WebApplication app = builder.Build();

app.UseHttpsRedirection();

// Use Authentication and Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();

app.Run();