using System.Text;
using Identity.Application.Interfaces;
using Identity.Application.Services;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Infrastructure.Auth;
using Identity.Infrastructure.Persistence;
using Identity.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Common;
using Common.Exceptions;
using Common.Middleware;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Configure CORS
builder.Services.AddCors(options =>
{
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
    options.AddPolicy("RestrictedCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Database Context (Database-per-service for Identity)
var identityConnString = builder.Configuration.GetConnectionString("IdentityDb");
builder.Services.AddDbContext<IdentityDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(identityConnString))
    {
        options.UseSqlServer(identityConnString);
    }
    else if (builder.Environment.IsDevelopment())
    {
        options.UseInMemoryDatabase("IdentityDb");
    }
    else
    {
        throw new InvalidOperationException("ConnectionStrings:IdentityDb must be configured outside Development.");
    }
});

// Dependency Injection
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<AuthService>();

// JWT Authentication Setup
// This tells ASP.NET Core to validate every incoming request's Authorization header
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];
if (secretKey == null)
{
    throw new InvalidOperationException("JwtSettings:SecretKey must be configured through secure configuration.");
}

builder.Services.AddAuthentication(options =>
{
    // Tell ASP.NET to use JWT Bearer as the default way to authenticate users
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Allow HTTP in development (set true in production)
    options.SaveToken = true;             // Keep the token accessible after validation

    // These rules tell ASP.NET HOW to validate an incoming token:
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,  // Make sure the token was signed with our secret key
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),

        ValidateIssuer = true,            // Make sure the token was issued by us
        ValidIssuer = jwtSettings["Issuer"] ?? "Identity.API",

        ValidateAudience = true,          // Make sure the token is intended for our app
        ValidAudience = jwtSettings["Audience"] ?? "TheInterviewClient",

        ClockSkew = TimeSpan.Zero         // No extra grace time — token expires exactly when it says
    };
});


// Swagger Generator Configuration
// Swagger is the auto-generated interactive API docs available at /swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Identity Service API", Version = "v1" });

    // Tell Swagger that our API uses Bearer token authentication
    // This adds an "Authorize" button in the Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",          // The HTTP header name
        Type = SecuritySchemeType.Http,  // It's an HTTP auth type
        Scheme = "bearer",               // The scheme name (must be lowercase)
        BearerFormat = "JWT",            // The token format
        In = ParameterLocation.Header,  // Sent in the request header
        Description = "Enter JWT token in the format **Bearer <token>**"
    });

    // Apply the Bearer security requirement to all endpoints in Swagger UI
    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", doc),
            new List<string>() // empty list = applies to all scopes
        }
    });
});

var app = builder.Build();

app.UseCors("RestrictedCors");

// Enable Swagger UI for all environments
app.UseSwagger();
app.UseSwaggerUI();

// Set up the database when the app starts
// We need a "scope" here because DbContext is a scoped service and can't be used directly at startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    if (dbContext.Database.IsRelational())
    {
        // Real database (SQL Server): run any pending migrations automatically
        dbContext.Database.Migrate();
    }
    else
    {
        // In-memory database (used in Development): just create the schema
        dbContext.Database.EnsureCreated();
    }

    // Only seed test users in Development mode if the setting is enabled and no users exist yet
    if (app.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("SeedTestUsers") && !dbContext.Users.Any())
    {
        dbContext.Users.AddRange(
            new User
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@interview.com",
                PasswordHash = hasher.HashPassword("AdminPass123!"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "candidate1",
                Email = "candidate1@interview.com",
                PasswordHash = hasher.HashPassword("CandidatePass123!"),
                Role = UserRole.Candidate,
                CreatedAt = DateTime.UtcNow
            }
        );
        dbContext.SaveChanges();
    }
}

// Global Exception Handler Middleware
app.UseCustomExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
