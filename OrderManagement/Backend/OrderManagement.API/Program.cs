using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OrderManagement.API.Data;
using OrderManagement.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Serilog structured logging
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console(formatProvider: System.Globalization.CultureInfo.InvariantCulture)
    .CreateLogger();
builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Order Management API",
        Version = "v1",
        Description = "AX 2012 R3 Compatible Order Management System with Trade Agreement Pricing"
    });
});

// Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<OrderManagementDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register Pricing Engine
builder.Services.AddScoped<PricingEngine>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<PricingTraceService>();
builder.Services.AddScoped<TraceV2Service>();
builder.Services.AddScoped<AgreementAnalysisService>();
builder.Services.AddScoped<CampaignService>();
builder.Services.AddScoped<PriceListService>();
builder.Services.AddScoped<TraceAuditService>();
builder.Services.AddScoped<SandboxService>();
builder.Services.AddScoped<RecommendationsService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<OrderManagement.API.Cache.ICache, OrderManagement.API.Cache.MemoryCacheService>();

// CORS for React Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// JWT Authentication (optional - uncomment when needed)
/*
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyHere-ChangeInProduction-MinimumLength32Characters!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "OrderManagementAPI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "OrderManagementClient";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
*/

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Order Management API V1");
        options.RoutePrefix = string.Empty; // Swagger at root
    });
}

app.UseMiddleware<OrderManagement.API.Middleware.ErrorHandlingMiddleware>();
app.UseMiddleware<OrderManagement.API.Middleware.CorrelationIdMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowReactApp");

// app.UseAuthentication(); // Uncomment when JWT is enabled
// app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapGet("/api/health", () => new
{
    status = "healthy",
    timestamp = DateTime.Now,
    database = "connected" // TODO: Check actual DB connection
})
.WithName("HealthCheck")
.WithTags("System");

// Database health check
app.MapGet("/api/health/db", async (OrderManagementDbContext db) =>
{
    try
    {
        var canConnect = await db.Database.CanConnectAsync();
        return Results.Ok(new
        {
            status = canConnect ? "healthy" : "unreachable",
            timestamp = DateTime.Now
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(title: "Database connection failed", detail: ex.Message, statusCode: 500);
    }
})
.WithName("DatabaseHealthCheck")
.WithTags("System");

app.Run();
