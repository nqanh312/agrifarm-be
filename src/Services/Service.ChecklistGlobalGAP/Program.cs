using SharedApplication;
using SharedApplication.Middleware;

using SharedApplication.CORS;
using SharedApplication.Authorize;

using Infrastructure.ChecklistGlobalGAP;
using SharedApplication.Persistence;
using Infrastructure.ChecklistGlobalGAP.Context;
using System.Text.Json.Serialization;
using SharedApplication.Versioning;

// Entry point for ChecklistGlobalGAP microservice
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

// Add controllers and configure JSON options
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
// Enable Swagger/OpenAPI for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
// Ensure database is initialized
app.EnsureDataInit<ChecklistGlobalGAPContext>().Wait();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable HTTPS redirection
app.UseHttpsRedirection();

// Enable authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

app.Run();
