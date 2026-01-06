using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi.Models;
using PeppolSMP.Api.Authentication;
using PeppolSMP.Core.Storage;
using PeppolSMP.Core.Storage.InMemory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Peppol SMP API",
        Version = "v1",
        Description = "A .NET 8 implementation of the Peppol Service Metadata Publisher (SMP) API",
        Contact = new OpenApiContact
        {
            Name = "Peppol SMP",
            Url = new Uri("https://peppol.eu")
        }
    });

    // Add Basic Auth to Swagger
    c.AddSecurityDefinition("Basic", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "basic",
        Description = "Basic Authentication. Use admin/admin for default credentials."
    });

    // Add Bearer Token to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Bearer Token Authentication. Token format: Base64(username:password)"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Basic"
                }
            },
            Array.Empty<string>()
        },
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

// Register storage services (singleton for in-memory storage)
builder.Services.AddSingleton<InMemorySmpServiceGroupManager>();
builder.Services.AddSingleton<ISmpServiceGroupManager>(sp => sp.GetRequiredService<InMemorySmpServiceGroupManager>());

builder.Services.AddSingleton<InMemorySmpServiceInformationManager>();
builder.Services.AddSingleton<ISmpServiceInformationManager>(sp => sp.GetRequiredService<InMemorySmpServiceInformationManager>());

builder.Services.AddSingleton<InMemorySmpBusinessCardManager>();
builder.Services.AddSingleton<ISmpBusinessCardManager>(sp => sp.GetRequiredService<InMemorySmpBusinessCardManager>());

builder.Services.AddSingleton<InMemorySmpUserManager>();
builder.Services.AddSingleton<ISmpUserManager>(sp => sp.GetRequiredService<InMemorySmpUserManager>());

// Configure authentication
builder.Services.AddAuthentication("SmpAuth")
    .AddScheme<AuthenticationSchemeOptions, SmpAuthenticationHandler>("SmpAuth", null);

builder.Services.AddAuthorization();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Peppol SMP API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Add a simple root endpoint
app.MapGet("/", () => Results.Redirect("/swagger"));

Console.WriteLine("Peppol SMP API is starting...");
Console.WriteLine("Default credentials: admin / admin");
Console.WriteLine("Swagger UI: http://localhost:5000/swagger");

app.Run();
