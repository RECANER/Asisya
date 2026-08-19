using Asisya.ProviderOptimizer.Application.Commands;
using Asisya.ProviderOptimizer.Application.Interfaces;
using Asisya.ProviderOptimizer.Application.Validators;
using Asisya.ProviderOptimizer.Domain.Services;
using Asisya.ProviderOptimizer.Infrastructure.Persistence;
using Asisya.ProviderOptimizer.Infrastructure.Persistence.Repositories;
using Asisya.ProviderOptimizer.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Npgsql;
using Serilog;
using StackExchange.Redis;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog Structured Logging
builder.Host.UseSerilog((ctx, lc) => lc
    .WriteTo.Console()
    .Enrich.FromLogContext());

// Determine Database Provider (PostgreSQL vs In-Memory with auto-probing)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");

string? dbProbeError = null;

if (!useInMemory && !string.IsNullOrEmpty(connectionString) && !connectionString.Contains("InMemory"))
{
    try
    {
        var builderConn = new NpgsqlConnectionStringBuilder(connectionString)
        {
            Timeout = 3
        };
        using var testConn = new NpgsqlConnection(builderConn.ConnectionString);
        testConn.Open();
        testConn.Close();
        Log.Information("✅ ¡CONEXIÓN EXITOSA A POSTGRESQL! Usando la base de datos real 'asisya_providers_db'.");
    }
    catch (Exception ex)
    {
        dbProbeError = ex.Message;
        Log.Error("❌ ERROR AL CONECTAR CON POSTGRESQL REAL: {ErrorMessage}", ex.Message);
        Log.Warning("⚠️ Conmutando a In-Memory DB por fallo de conexión a PostgreSQL.");
        useInMemory = true;
    }
}
else
{
    useInMemory = true;
}

if (!useInMemory)
{
    builder.Services.AddDbContext<ProviderDbContext>(options =>
        options.UseNpgsql(connectionString));
}
else
{
    Log.Warning("⚠️ USANDO BASE DE DATOS EN MEMORIA (In-Memory). Los cambios de pgAdmin NO se verán aquí.");
    builder.Services.AddDbContext<ProviderDbContext>(options =>
        options.UseInMemoryDatabase("AsisyaProvidersDb"));
}

// Add Redis Connection with probing
var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrEmpty(redisConnectionString) && !useInMemory)
{
    try
    {
        var redisMultiplexer = ConnectionMultiplexer.Connect(redisConnectionString);
        builder.Services.AddSingleton<IConnectionMultiplexer>(redisMultiplexer);
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Could not connect to Redis at {RedisUrl}. Running in fallback mode.", redisConnectionString);
        builder.Services.AddSingleton<IConnectionMultiplexer>(_ => null!);
    }
}
else
{
    builder.Services.AddSingleton<IConnectionMultiplexer>(_ => null!);
}

// Configure JWT Bearer Authentication
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? "ASISYA_SUPER_SECRET_JWT_KEY_2026_PRODUCTION_SECURE_123456789!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "AsisyaAuthServer";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "AsisyaClients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey))
    };
});

// Register Application & Domain Services
builder.Services.AddScoped<IProviderOptimizationEngine, ProviderOptimizationEngine>();
builder.Services.AddScoped<IProviderRepository, ProviderRepository>();
builder.Services.AddScoped<IAssistanceCaseRepository, AssistanceCaseRepository>();
builder.Services.AddScoped<IProviderNotificationService, ProviderNotificationService>();
builder.Services.AddScoped<IRedisLockService, RedisLockService>();

// Register MediatR & FluentValidation
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(OptimizeProviderCommand).Assembly));
builder.Services.AddValidatorsFromAssemblyContaining<OptimizeProviderRequestValidator>();

// Controllers & CORS
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Swagger / OpenAPI with JWT Bearer "Authorize 🔒" button
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ASISYA Provider Optimizer API",
        Version = "v1",
        Description = "Microservicio crítico de Selección Inteligente, Notificación y Gestión de Casos de Asistencia."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el JWT Token en el formato: Bearer {tu_token}"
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

// Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ProviderDbContext>("database_liveness");

var app = builder.Build();

// Enable Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ASISYA Provider Optimizer API v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");

// Authentication & Authorization Middlewares
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health Check Endpoints
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

// Automatic DB Initialization & Table Auto-Creation on Startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<ProviderDbContext>();

        if (db.Database.IsRelational())
        {
            db.Database.Migrate();
            
            // Auto-create assistance_cases and case_status_logs if not present in PostgreSQL
            db.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS assistance_cases (
                    ""Id"" UUID NOT NULL,
                    ""CaseNumber"" VARCHAR(50) NOT NULL,
                    ""AssistanceRequestId"" VARCHAR(100) NOT NULL,
                    ""ProviderId"" UUID NOT NULL,
                    ""ServiceType"" VARCHAR(50) NOT NULL,
                    ""ClientLatitude"" DOUBLE PRECISION NOT NULL,
                    ""ClientLongitude"" DOUBLE PRECISION NOT NULL,
                    ""DistanceKm"" DOUBLE PRECISION NOT NULL,
                    ""EstimatedEtaMinutes"" INT NOT NULL,
                    ""Status"" VARCHAR(50) NOT NULL DEFAULT 'Assigned',
                    ""NotificationSent"" BOOLEAN NOT NULL DEFAULT TRUE,
                    ""NotificationSentAt"" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    ""CreatedAt"" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    ""UpdatedAt"" TIMESTAMP WITH TIME ZONE NULL,
                    ""CompletedAt"" TIMESTAMP WITH TIME ZONE NULL,
                    CONSTRAINT ""PK_assistance_cases"" PRIMARY KEY (""Id"")
                );

                CREATE TABLE IF NOT EXISTS case_status_logs (
                    ""Id"" UUID NOT NULL,
                    ""CaseId"" UUID NOT NULL,
                    ""Status"" VARCHAR(50) NOT NULL,
                    ""Notes"" VARCHAR(255) NULL,
                    ""Timestamp"" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    CONSTRAINT ""PK_case_status_logs"" PRIMARY KEY (""Id"")
                );
            ");

            var repo = services.GetRequiredService<IProviderRepository>();
            repo.SeedInitialDataAsync().GetAwaiter().GetResult();
        }
        else
        {
            db.Database.EnsureCreated();
            var repo = services.GetRequiredService<IProviderRepository>();
            repo.SeedInitialDataAsync().GetAwaiter().GetResult();
        }
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while initializing or seeding the database.");
    }
}

Log.Information("ASISYA Provider Optimizer Service starting up...");
app.Run();

public partial class Program { }
