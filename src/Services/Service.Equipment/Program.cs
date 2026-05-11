using SharedApplication;
using SharedApplication.Middleware;
using SharedApplication.Persistence;
using SharedApplication.CORS;
using SharedApplication.Authorize;
using EventBus;
using MassTransit;

using Infrastructure.Equipment;
using Infrastructure.Equipment.Contexts;
using SharedApplication.Versioning;
using SharedApplication.Serializer;
using EventBus.Defaults;

// Entry point for Equipment microservice
var builder = WebApplication.CreateBuilder(args);

// Configure CORS policy
var cors = "default";
builder.Services.AddDomainCors(cors);

// Register infrastructure, shared logic, authentication, error handling, and API versioning
builder.Services.AddInfras(builder.Configuration);
builder.Services.AddSharedApplication<Program>();
builder.Services.AddJWTAuthorization();
builder.Services.AddGlobalErrorMiddleware();
builder.Services.AddDefaultVersioning();

// Register event bus for asynchronous messaging
builder.Services.AddDefaultEventBusExtension<Program>(
    builder.Configuration,
    (config, context) =>
    {

    });



// Add controllers and configure JSON serialization
builder.Services.AddControllers()
                .AddDefaultJson();
// Enable Swagger/OpenAPI for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure database is initialized
app.EnsureDataInit<FarmEquipmentContext>().Wait();
// Add global error handler and seed initial data
app.UseGlobalErrorMiddleware();
app.SeedData();

// Enable Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Enable CORS
//app.UseHttpsRedirection();
app.UseCors(cors);

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

app.Run();
