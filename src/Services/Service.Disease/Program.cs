using SharedApplication;
using SharedApplication.Middleware;

using SharedApplication.CORS;
using SharedApplication.Authorize;

using Infrastructure.Disease;
using SharedApplication.Persistence;
using Infrastructure.Disease.Context;
using SharedApplication.Versioning;

// Entry point for Disease Service microservice
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configure CORS policy
var cors = "default";
builder.Services.AddDomainCors(cors);

// Register infrastructure, shared logic, authentication, error handling, and API versioning
builder.Services.AddInfras(builder.Configuration);
builder.Services.AddSharedApplication<Program>();
builder.Services.AddJWTAuthorization();
builder.Services.AddGlobalErrorMiddleware();
builder.Services.AddDefaultVersioning();

builder.Services.AddControllers();
// Enable Swagger/OpenAPI for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// Ensure database is initialized
app.EnsureDataInit<DiseaseContext>().Wait();

// Add global error handler and Swagger UI
app.UseGlobalErrorMiddleware();
app.UseSwagger();
app.UseSwaggerUI();


//app.UseHttpsRedirection();

// Enable CORS
app.UseCors(cors);

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

app.Run();
