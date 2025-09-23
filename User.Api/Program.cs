using Repository.User;
using Repository.User.Interface;
using User.Api.Endpoints;
using User.Api.Services;
using User.Api.Services.Interface;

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

builder.Services.AddAuthorization();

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

string environment = builder.Environment.EnvironmentName;
builder.Services.AddScoped<IDbConnection>(_ =>
	new NpgsqlConnection(builder.Configuration.GetConnectionString(environment)));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

WebApplication app = builder.Build();

app.UseHttpsRedirection();
app.UseRateLimiter();

// Use Authentication and Authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapUserEndpoints();

app.Run();