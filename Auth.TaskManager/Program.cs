using Api.TaskManager.Endpoints;
using Api.TaskManager.Interface;
using Api.TaskManager.Models;
using Api.TaskManager.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Configure authentication settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<ClientCredentialsSettings>(builder.Configuration.GetSection("ClientCredentials"));

// Register authentication service
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

WebApplication app = builder.Build();

app.UseHttpsRedirection();

app.MapAuthEndpoints();

app.Run();