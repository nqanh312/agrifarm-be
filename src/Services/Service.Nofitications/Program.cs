using SharedApplication;
using SharedApplication.Middleware;
using SharedApplication.CORS;
using SharedApplication.Authorize;
using SharedApplication.Versioning;
using Services.Nofitications.Hubs;
using EventBus;

using EventBus.Defaults;
using Service.Nofitications.Consumers;
using Service.Nofitications.Utils.Mail;
using Service.Nofitications.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var cors = "default";
builder.Services.AddSharedApplication<Program>();
builder.Services.AddDomainCors(cors);
builder.Services.AddControllers();
builder.Services.AddJWTAuthorization();
builder.Services.AddGlobalErrorMiddleware();
builder.Services.AddDefaultVersioning();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
builder.Services.AddTransient<IMailService, MailService>();
builder.Services.AddDefaultEventBusExtension<Program>(
    builder.Configuration,
    (config, context) =>
    {
        config.AddReceiveEndpoint<NofifyEventConsumer>(EventQueue.NotifyQueue, context);
        config.AddReceiveEndpoint<SendWelcomeEmailEventConsumer>(EventQueue.WelcomeMail , context);
        config.AddReceiveEndpoint<SendResetEmailEventConsumer>(EventQueue.VerifyToken, context);
        

    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSignalR();


var app = builder.Build();

app.UseGlobalErrorMiddleware();
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(cors);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotifyHub>("noti");

app.Run();
