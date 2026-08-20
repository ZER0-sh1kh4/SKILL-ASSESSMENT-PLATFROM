using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot(builder.Configuration);

// Configure CORS so frontend clients can call through the gateway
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

var app = builder.Build();

app.UseCors("RestrictedCors");

// Configure Swagger UI on Gateway with dropdown for both microservices
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/identity-swagger/v1/swagger.json", "Identity Service API");
    c.SwaggerEndpoint("/assessment-swagger/v1/swagger.json", "Assessment Service API");
    c.RoutePrefix = "swagger";
});

await app.UseOcelot();

app.Run();
