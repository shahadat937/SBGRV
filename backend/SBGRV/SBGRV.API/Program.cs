using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Newtonsoft.Json.Converters;
using SBGRV.API.Extensions;
using SBGRV.Application;
using SBGRV.Identity;
using SBGRV.Infrastructure;
using SBGRV.Infrastructure.SignalRHub;
using SBGRV.Persistence;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configure log4net
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net();

var logFilePath = builder.Configuration["Log4Net:LogFilePath"];
if (string.IsNullOrEmpty(logFilePath))
    throw new Exception("LogFilePath is not defined in appsettings.json");

var logDirectory = Path.GetDirectoryName(logFilePath);
if (!Directory.Exists(logDirectory))
    Directory.CreateDirectory(logDirectory);

log4net.GlobalContext.Properties["LogFilePath"] = logFilePath;

var logRepository = LogManager.GetRepository(System.Reflection.Assembly.GetEntryAssembly());
var logConfigPath = Path.Combine(AppContext.BaseDirectory, "log4net.config");
XmlConfigurator.Configure(logRepository, new FileInfo(logConfigPath));

// 🔹 Service registration
builder.Services.AddHttpContextAccessor();
builder.Services.ConfigureApplicationServices();
builder.Services.ConfigurePersistenceServices(builder.Configuration);
builder.Services.ConfigureIdentityServices(builder.Configuration);
builder.Services.ConfigureInfrastructureService(builder.Configuration);

builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        options.SerializerSettings.Converters.Add(new StringEnumConverter());
    });

// 🔹 API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = new HeaderApiVersionReader("x-api-version");

    //options.ApiVersionReader = ApiVersionReader.Combine(
    //    new QueryStringApiVersionReader("v"),
    //    new HeaderApiVersionReader("x-api-version")
    //);

    // Only use header or query string; remove the 'v' query string
    options.ApiVersionReader = ApiVersionReader.Combine(
        new HeaderApiVersionReader("x-api-version")
        //new QueryStringApiVersionReader("api-version")
    );
});

// 🔹 API Explorer for Swagger
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// 🔹 Swagger setup
//var supportedVersions = new[] { "1.0", "2.0" };
builder.Services.AddSwaggerDocumentation(); // your extension method

// 🔹 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin", policy => policy
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

var app = builder.Build();

// 🔹 Middleware pipeline
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();

var apiVersionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
app.UseSwaggerDocumentation(apiVersionProvider); // pass provider for multi-version Swagger

app.UseCors("AllowOrigin");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Optional: SignalR hub
// app.MapHub<NotificationHub>("/notification");

await app.RunAsync();
