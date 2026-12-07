using ApplicationDI;
using ClientAdmin.Api.Controllers;
using ClientAdmin.Api.Middleware;
using Dapper;
using Entities.Models.AppUser;
using Entities.Models.Services;
using InfrastructureDI;
using Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Repositories;
using Serilog;
using Serilog.Events;
using SerilogConfig.Extensions;
using Services;
using System.Text;
using ComponentSpace.Saml2.Configuration.Resolver;
 using Services.Filters;


var builder = WebApplication.CreateBuilder(args);
SqlMapper.AddTypeHandler(new SqlDateOnlyTypeHandler());
// Add services to the container.
     builder.Services.AddControllers(options =>
   {
 options.Filters.Add<DateTimeConversionFilter>();
 }).AddNewtonsoftJson(options =>
   {
 options.SerializerSettings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Unspecified;
   /*   options.SerializerSettings.DateParseHandling = Newtonsoft.Json.DateParseHandling.None;*/
 });
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();
var enableSaml = builder.Configuration.GetValue<bool>("SamlSettings:EnableSaml");
if (enableSaml)
{
builder.Services.AddDynamicSaml(builder.Configuration);
builder.Services.AddScoped<ISamlConfigurationResolver, DynamicSamlConfigurationResolver>();
}
else
{
 builder.Services.AddSingleton<ComponentSpace.Saml2.ISamlServiceProvider, DummySamlService>();
}


// Application DI (MediatR, Behaviors, etc.)
builder.Services.AddApplication();

// Infrastructure DI (DbContext, Repositories, etc.)
builder.Services.AddInfrastructure(builder.Configuration);
// Register the 2FA provider (reads TwoFactor:Provider from appsettings.json)
builder.Services.AddTwoFactorProvider(builder.Configuration);
builder.Services.AddMemoryCache();
builder.Services.Configure<SessionSettings>(builder.Configuration.GetSection("SessionSettings"));
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.AddHttpContextAccessor();

// Swagger
// Add Swagger/OpenAPI support.
builder.Services.AddEndpointsApiExplorer();
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("MailSettings"));
builder.Services.AddSwaggerGen(c =>
{
     var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
     var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
     c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    // Add Bearer token authentication to Swagger UI
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by a space and your JWT token",
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireClaim("PasswordExpired", "false")
        .Build();

    options.AddPolicy("AllowWhenPasswordExpired", policy =>
        policy.RequireClaim("PasswordExpired", "true"));

    options.AddPolicy("AllowAllAuthenticated", policy =>
        policy.RequireAuthenticatedUser());
});
var extraOrigins = (builder.Configuration["AllowedOrigins"] ?? string.Empty)
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

var allowedOrigins = new[]
{
    builder.Configuration["BackendUiUrl"],
    "http://localhost:5173",
    "https://localhost:5173",
    "http://localhost:19226",
    builder.Configuration["ConfigurationUiUrl"],
    builder.Configuration["ConfigurationfrontendUrl"],
    builder.Configuration["ClientAppUrl"]
}
.Concat(extraOrigins)
.Where(url => !string.IsNullOrWhiteSpace(url))
.Select(url => url!.TrimEnd('/'))
.Distinct()
.ToArray();

// CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            if (allowedOrigins.Length > 0)
            {
                policy.WithOrigins(allowedOrigins)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            }
            else
            {
                policy.SetIsOriginAllowed(_ => true)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            }
        });
});
var jwtKey = builder.Configuration["JwtSettings:Key"];
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"];
var jwtAudience = builder.Configuration["JwtSettings:Audience"];
builder.Services.AddDistributedMemoryCache();

// JWT Authentication with Token Validation in Database
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var authHeader = context.Request.Headers.Authorization.ToString();
                if (authHeader.StartsWith("Bearer "))
                {
                    context.Token = authHeader.Substring("Bearer ".Length).Trim();
                }
                return Task.CompletedTask;
            }
        };
    });

// Create Serilog
var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
Directory.CreateDirectory(logDirectory); // Ensure Logs folder exists
var errorLogPath = Path.Combine(logDirectory, "errorlog-.txt"); // Will roll by date
var eventLogPath = Path.Combine(logDirectory, "eventlog-.txt");
Serilog.Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.Hosting.Diagnostics", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.AspNetCore.Routing.EndpointMiddleware", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File(
        path: errorLogPath,
        restrictedToMinimumLevel: LogEventLevel.Error,
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 15,
        shared: true,
        rollOnFileSizeLimit: false,
        flushToDiskInterval: TimeSpan.FromSeconds(1),
        encoding: System.Text.Encoding.UTF8
    )
    .WriteTo.File(
        path: eventLogPath,
        restrictedToMinimumLevel: LogEventLevel.Information,
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 15,
        shared: true,
        rollOnFileSizeLimit: false,
        flushToDiskInterval: TimeSpan.FromSeconds(1),
        encoding: System.Text.Encoding.UTF8
    )
    .CreateLogger();
builder.Host.UseSerilog();
var app = builder.Build();

// Middleware Configuration
// Configure the HTTP request pipeline.
app.UseCors("AllowAll");
if (app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseStaticFiles();

var uploadsPath = builder.Configuration["FileStorage:BasePath"];
if (string.IsNullOrWhiteSpace(uploadsPath) ||
    (!OperatingSystem.IsWindows() && Path.GetPathRoot(uploadsPath) is { Length: > 0 } root && root.Contains(':')))
{
    uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
}
if (!Path.IsPathRooted(uploadsPath))
{
    uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), uploadsPath);
}
uploadsPath = Path.GetFullPath(uploadsPath);
Directory.CreateDirectory(uploadsPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/Uploads"
});

app.UseSessionValidation(); // For validate session
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ErrorHandlerMiddleware>();
// Swagger UI for development

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || builder.Configuration.GetValue<bool>("EnableSwagger"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Environment.IsDevelopment()) app.UseHttpsRedirection();

app.UseCors("AllowAll");
app.MapControllers();

// Background service to cleanup expired sessions (optional)
var cleanupTimer = new System.Threading.Timer(async _ =>
{
    using var scope = app.Services.CreateScope();
    var sessionRepo = scope.ServiceProvider.GetRequiredService<IAuth>();
    await sessionRepo.CleanupExpiredSessionsAsync();
}, null, TimeSpan.FromHours(1), TimeSpan.FromHours(1));

app.Run();
