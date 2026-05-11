using Amazon.S3;
using Services.Media.Utils;

using SharedApplication;
using SharedApplication.Middleware;
using SharedApplication.Persistence;
using SharedApplication.CORS;
using SharedApplication.Authorize;
using SharedApplication.Serializer;
using SharedApplication.Versioning;
using Amazon.Extensions.NETCore.Setup;
using Amazon.Runtime;

var builder = WebApplication.CreateBuilder(args);



var cors = "default";
builder.Services.AddDomainCors(cors);

builder.Services.AddSharedApplication<Program>();
// Add services to the container.
builder.Services.AddScoped<IS3Service, S3Service>();
builder.Services.AddControllers();
builder.Services.AddJWTAuthorization();
builder.Services.AddGlobalErrorMiddleware();
builder.Services.AddDefaultVersioning();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

AWSOptions awsOptions = new AWSOptions
{
    Credentials = new BasicAWSCredentials(builder.Configuration["S3_ID"], builder.Configuration["S3_KEY"]),
    
    Region = Amazon.RegionEndpoint.APSouth1
};

builder.Services.AddDefaultAWSOptions(
    //builder.Configuration.GetAWSOptions()
    awsOptions
    );
builder.Services.AddAWSService<IAmazonS3>()
                ;

var app = builder.Build();

app.UseGlobalErrorMiddleware();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseCors(cors);
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();