using Ocelot.DependencyInjection;
using Ocelot.Cache.CacheManager;
using Ocelot.Middleware;
using SharedApplication.CORS;


// Entry point for Ocelot API Gateway
var builder = WebApplication.CreateBuilder(args);

// Configure CORS policy for gateway
var cors = "default";
builder.Services.AddDomainCors(cors);

// Add Ocelot gateway configuration and services
builder.Configuration.AddJsonFile($"ocelot.{builder.Environment.EnvironmentName}.json", optional: false, reloadOnChange: true);
builder.Services.AddSignalR();
builder.Services.AddOcelot(builder.Configuration)
        .AddCacheManager(x =>
        {
            x.WithDictionaryHandle();
        });
// Enable OpenAPI endpoints for gateway
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();


// Enable CORS for all requests
app.UseCors(cors);
// Example middleware for logging (can be removed in production)
app.Use(async (context, next) =>
{
    Console.WriteLine("Hello there!");
    await next.Invoke();
});

// Start Ocelot gateway middleware
app.UseOcelot().Wait();

app.Run();


