using System.Data;
using System.Text;
using System.Threading.RateLimiting;
using Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using User.TaskManager.Endpoints;
using User.TaskManager.Repository;
using User.TaskManager.Repository.Interface;
using User.TaskManager.Services;
using User.TaskManager.Services.Interface;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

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

builder.Services.AddOpenApi();

// Rate limiting: per-client IP fixed window (100 requests / 1 minute)
builder.Services.AddRateLimiter(options =>
{
	options.AddPolicy("PerIp100PerMinute", httpContext =>
		RateLimitPartition.GetFixedWindowLimiter(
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

	options.OnRejected = async (context, ct) =>
	{
		context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
		context.HttpContext.Response.Headers.RetryAfter = "60";
		await context.HttpContext.Response.WriteAsync("Too Many Requests", ct);
	};
});

builder.Services.AddScoped<IDbConnection>(sp =>
	new NpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();

app.MapUserEndpoints();

app.Run();