using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text.Json.Serialization;
using System.Text;
using Asp.Versioning;
using WellnessSpa.API.Controllers.Middleware;
using WellnessSpa.API.Controllers.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/wellness-spa-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        // Allow special characters in JSON strings (fixes password with ! character)
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        // Add property name policy to handle case sensitivity
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Temporarily disable automatic model validation for troubleshooting
        options.SuppressModelStateInvalidFilter = true;
    });

// API Versioning
builder.Services.AddApiVersioning(opt =>
{
    opt.DefaultApiVersion = new ApiVersion(1, 0);
    opt.AssumeDefaultVersionWhenUnspecified = true;
    opt.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("version"),
        new HeaderApiVersionReader("X-Version"),
        new UrlSegmentApiVersionReader()
    );
}).AddApiExplorer(setup =>
{
    setup.GroupNameFormat = "'v'VVV";
    setup.SubstituteApiVersionInUrl = true;
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"])),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Wellness Spa Management API", 
        Version = "v1",
        Description = "REST API for Wellness Spa Management System"
    });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Database Infrastructure
builder.Services.AddScoped<WellnessSpa.Data.Repositories.Infrastructure.IDbConnectionFactory, WellnessSpa.Data.Repositories.Infrastructure.DbConnectionFactory>();
builder.Services.AddScoped<DatabaseInitializationService>();

// Repository Services
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IBookingRepository, WellnessSpa.Data.Repositories.BookingRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IClientRepository, WellnessSpa.Data.Repositories.ClientRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IPaymentRepository, WellnessSpa.Data.Repositories.PaymentRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IStaffRepository, WellnessSpa.Data.Repositories.StaffRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IServiceRepository, WellnessSpa.Data.Repositories.ServiceRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IServiceCategoryRepository, WellnessSpa.Data.Repositories.ServiceCategoryRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IServiceTypeRepository, WellnessSpa.Data.Repositories.ServiceTypeRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IInventoryRepository, WellnessSpa.Data.Repositories.InventoryRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IPackageRepository, WellnessSpa.Data.Repositories.PackageRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IVisitRepository, WellnessSpa.Data.Repositories.VisitRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IQuickSaleRepository, WellnessSpa.Data.Repositories.QuickSaleRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IResourceRepository, WellnessSpa.Data.Repositories.ResourceRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.IUserRepository, WellnessSpa.Data.Repositories.UserRepository>();
builder.Services.AddScoped<WellnessSpa.Data.Interfaces.ITenantRepository, WellnessSpa.Data.Repositories.TenantRepository>();

// Tenant Context Services
builder.Services.AddScoped<WellnessSpa.API.Controllers.Services.ITenantContext, WellnessSpa.API.Controllers.Services.TenantContext>();

// Business Services
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IBookingService, WellnessSpa.Business.Services.BookingService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IClientService, WellnessSpa.Business.Services.ClientService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IPaymentService, WellnessSpa.Business.Services.PaymentService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IStaffService, WellnessSpa.Business.Services.StaffService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IInventoryService, WellnessSpa.Business.Services.InventoryService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IPackageService, WellnessSpa.Business.Services.PackageService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IVisitService, WellnessSpa.Business.Services.VisitService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IQuickSaleService, WellnessSpa.Business.Services.SalesService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IResourceService, WellnessSpa.Business.Services.ResourceService>();
builder.Services.AddScoped<WellnessSpa.Core.Interfaces.Business.IServiceChangeService, WellnessSpa.Business.Services.ServiceChangeService>();

var app = builder.Build();

// Initialize the database (non-blocking)
try
{
    using (var scope = app.Services.CreateScope())
    {
        var dbInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializationService>();
        await dbInitializer.InitializeAsync();
    }
}
catch (Exception ex)
{
    // Log the error but don't stop the application
    Log.Warning(ex, "Database initialization failed - API will start but database operations may fail");
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Wellness Spa API V1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Add tenant resolution middleware (before authentication)
app.UseMiddleware<WellnessSpa.API.Controllers.Middleware.TenantResolutionMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }))
   .WithName("HealthCheck")
   .WithOpenApi();

try
{
    Log.Information("Starting Wellness Spa Management API");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
