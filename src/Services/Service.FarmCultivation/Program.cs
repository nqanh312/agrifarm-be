using SharedApplication;
using SharedApplication.Middleware;
using EventBus;

using SharedApplication.CORS;
using SharedApplication.Authorize;
using SharedApplication.Serializer;
using SharedApplication.Versioning;
using Infrastructure.FarmCultivation;
using SharedApplication.Persistence;
using Infrastructure.FarmCultivation.Contexts;
using EventBus.Defaults;
using Service.FarmCultivation.Consumers.Replication;

// Entry point for FarmCultivation microservice
var builder = WebApplication.CreateBuilder(args);

// Configure CORS policy
var cors = "default";
builder.Services.AddDomainCors(cors);

// Register infrastructure, shared logic, authentication, versioning, and error handling
builder.Services.AddInfras(builder.Configuration);
builder.Services.AddSharedApplication<Program>();
builder.Services.AddJWTAuthorization();
builder.Services.AddDefaultVersioning();
builder.Services.AddGlobalErrorMiddleware();

// Register event bus consumers for replication
builder.Services.AddDefaultEventBusExtension<Program>(
    builder.Configuration,
    (config, context) =>
    {
        config.AddReceiveEndpoint<UserReplicatedConsumer>("Schedule" + EventQueue.UserReplicationQueue, context);
        config.AddReceiveEndpoint<PesticideReplicatedConsumer>("Schedule" + EventQueue.PesticideReplicationQueue, context);
        config.AddReceiveEndpoint<FertilizeReplicatedConsumer>("Schedule" + EventQueue.FertilizeReplicationQueue, context);
        config.AddReceiveEndpoint<SeedReplicatedConsumer>("Schedule" + EventQueue.SeedReplicationQueue, context);
        config.AddReceiveEndpoint<LandReplicatedConsumer>("Schedule" + EventQueue.SoilReplicationQueue, context);
        config.AddReceiveEndpoint<WaterReplicatedConsumer>("Schedule" + EventQueue.WaterReplicationQueue, context);
        config.AddReceiveEndpoint<EquipmentReplicatedConsumer>("Schedule" + EventQueue.EquipmentReplicationQueue, context);
    });

// Add controllers and configure JSON serialization
builder.Services.AddControllers()
                .AddDefaultJson();
// Enable Swagger/OpenAPI for API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure database is initialized
app.EnsureDataInit<CultivationContext>().Wait();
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
