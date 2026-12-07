using Dapper;
using Entities.Models.AppUser;
using Entities.Models.Auth;
using Entities.Models.Services;
using InfrastructureDI;
using Interfaces;
using Mappings.AppSetting;
using Mappings.AppUser;
using Mappings.Chart;
using Mappings.DashboardProfiles;
using Mappings.Document;
using Mappings.EmailTemplate;
using Mappings.ExcelReportConfiguration;
using Mappings.FileIntegrationMap;
using Mappings.FormPermission;
using Mappings.Kpi;
using Mappings.Link;
using Mappings.MenuPermission;
using Mappings.Notification;
using Mappings.PasswordPolicy;
using Mappings.PdfReportConfiguration;
using Mappings.Predefiendquery;
using Mappings.Report;
using Mappings.ReportCategory;
using Mappings.ResourceString;
using Mappings.RestPullIntegration;
using Mappings.RestPushIntegration;
using Mappings.Role;
using Mappings.SequenceFormat;
using Mappings.SSOConfiguration;
using Mappings.SSOSettings;
using Mappings.XmlIntegration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.SqlServer.Dac;
using Moq;
using Services;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Security.Claims;
using DBContext = DapperDB.DapperDbContext.DbContext;

namespace XunitWeb.TestInfrastructures
{
    public abstract class BaseTest
    {
        private static DateTime? _lastDacpacWriteTime;
        private static readonly object _schemaLock = new();

        protected readonly IServiceProvider Services;
        protected string BasePath =>
            Services.GetRequiredService<IConfiguration>()["FileStorage:BasePath"]
            ?? throw new InvalidOperationException("FileStorage:BasePath is missing in test configuration.");

        protected BaseTest()
        {
            // ------------------------------------------------------------
            // 1. Load test configuration
            // ------------------------------------------------------------
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { "FileStorage:BasePath", Path.Combine(AppContext.BaseDirectory, "TestFiles") }
                })
                .Build();

            string testDbConn = config.GetConnectionString("TestDb")
                ?? throw new Exception("TestDb missing in test appsettings.json");

            string dacpacPath = config["DacPacPath"]
                ?? throw new Exception("DacPacPath missing in test appsettings.json");

            // ------------------------------------------------------------
            // 2. Prepare DB: Create + Apply DACPAC
            // ------------------------------------------------------------
            EnsureTestDatabaseUpToDate(testDbConn, dacpacPath);

            // ------------------------------------------------------------
            // 3. Setup Dependency Injection
            // ------------------------------------------------------------
            var services = new ServiceCollection();

            // Real repositories + services from Infrastructure layer
            services.AddInfrastructure();

            // Logging
            services.AddLogging();

            // Register MediatR and scan Application layer (Handlers)
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(Application.Modules.EmailTemplate.Handler.CreateEmailTemplateHandler).Assembly
                );
                cfg.RegisterServicesFromAssembly(
                    typeof(Application.Modules.RestPushIntegration.Handler.CreateRestPushIntegrationHandler).Assembly
                );
            });

            // ------------------------------------------------------------
            // 4. AutoMapper Profiles
            // ------------------------------------------------------------
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<FormPermissionProfile>();
                cfg.AddProfile<XmlIntegrationProfile>();
                cfg.AddProfile<ResourceStringProfile>();
                cfg.AddProfile<MenuPermissionProfile>();
                cfg.AddProfile<FileIntegrationProfile>();
                cfg.AddProfile<DocumentProfile>();
                cfg.AddProfile<EmailTemplateProfile>();
                cfg.AddProfile<RestPullIntegrationProfile>();
                cfg.AddProfile<RestPushIntegrationProfile>();
                cfg.AddProfile<KpiProfile>();
                cfg.AddProfile<PredefiendQueryProfile>();
                cfg.AddProfile<PredefiendQueryParameterProfile>();
                cfg.AddProfile<PasswordPolicyProfile>();
                cfg.AddProfile<RoleProfile>();
                cfg.AddProfile<SequenceFormatProfile>();
                cfg.AddProfile<SSOConfigurationProfile>();
                cfg.AddProfile<SSOSettingsProfile>();
                cfg.AddProfile<LinkProfile>();
                cfg.AddProfile<NotificationProfile>();
                cfg.AddProfile<DashboardProfile>();
                cfg.AddProfile<ReportProfile>();
                cfg.AddProfile<ReportCategoryProfile>();
                cfg.AddProfile<AppSettingProfile>();
                cfg.AddProfile<ChartProfile>();
                cfg.AddProfile<AppUserProfile>();
                cfg.AddProfile<ExcelReportConfigProfile>();
                cfg.AddProfile<PdfReportConfigurationProfile>();

                cfg.AllowNullCollections = true;
            });

            // ------------------------------------------------------------
            // 5. Audit Resolver
            // ------------------------------------------------------------
            services.AddTransient(typeof(Application.AuditResolver.AuditResolver<,>));

            // ------------------------------------------------------------
            // 6. Fake authenticated user - Register BOTH IUserInfo AND UserInfo
            // ------------------------------------------------------------

            // Create a mock HttpContextAccessor with fake claims
            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "9999"),
                new Claim("firstName", "Test"),
                new Claim("lastName", "User"),
                new Claim("phoneNo", "0000000000"),
                new Claim("email", "test@test.com"),
                new Claim("roleId", "1"),
                new Claim("token", "test-token")
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            var mockHttpContext = new Mock<HttpContext>();
            mockHttpContext.Setup(x => x.User).Returns(claimsPrincipal);
            mockHttpContextAccessor.Setup(x => x.HttpContext).Returns(mockHttpContext.Object);

            // Register the mock HttpContextAccessor
            services.AddSingleton<IHttpContextAccessor>(mockHttpContextAccessor.Object);

            // Register UserInfo (concrete class) - it will read from HttpContextAccessor
            services.AddScoped<UserInfo>();

            // Also register IUserInfo pointing to the same UserInfo instance
            services.AddScoped<IUserInfo>(sp => sp.GetRequiredService<UserInfo>());

            // ------------------------------------------------------------
            // 7. Override Dapper DbContext to always use TestDb
            // ------------------------------------------------------------
            services.AddScoped(_ =>
            {
                var overrideConfig = new ConfigurationBuilder()
                    .AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        { "ConnectionStrings:connection", testDbConn }
                    })
                    .Build();

                return new DBContext(overrideConfig);
            });

            services.AddScoped<IDbConnection>(_ => new SqlConnection(testDbConn));

            // ------------------------------------------------------------
            // 8. Add configuration to DI
            // ------------------------------------------------------------

            // Load configuration from appsettings.json (includes JwtSettings, SmtpSettings, etc.)
            var testConfig = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            services.AddSingleton<IConfiguration>(testConfig);

            // Configure settings from appsettings.json
            services.Configure<SmtpSettings>(testConfig.GetSection("SmtpSettings"));
            services.Configure<JwtSettings>(testConfig.GetSection("JwtSettings"));

            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.WebRootPath)
                   .Returns(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"));
            services.AddSingleton<IWebHostEnvironment>(envMock.Object);

            services.AddScoped<IDbConnection>(_ =>
            {
                var connection = new SqlConnection(testDbConn);
                connection.Open();
                return connection;
            });

            // Build final provider
            Services = services.BuildServiceProvider();
        }

        // =====================================================================
        // Create DB if missing + Apply DACPAC schema update
        // =====================================================================
        private void EnsureTestDatabaseUpToDate(string testDbConn, string dacpacPath)
        {
            var dacpacWriteTime = File.GetLastWriteTimeUtc(dacpacPath);

            // FAST EXIT (no IO, no SQL, no DAC)
            if (_lastDacpacWriteTime == dacpacWriteTime)
                return;

            lock (_schemaLock)
            {
                if (_lastDacpacWriteTime == dacpacWriteTime)
                    return;

                var builder = new SqlConnectionStringBuilder(testDbConn);
                string dbName = builder.InitialCatalog;

                builder.InitialCatalog = "master";

                using (var conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();

                    int exists = conn.ExecuteScalar<int>(
                        $"SELECT COUNT(*) FROM sys.databases WHERE name = '{dbName}'");

                    if (exists == 0)
                        conn.Execute($"CREATE DATABASE [{dbName}]");
                }

                var dacService = new DacServices(builder.ConnectionString);
                var dacpac = DacPackage.Load(dacpacPath);

                var deployOptions = new DacDeployOptions
                {
                    BlockOnPossibleDataLoss = false,
                    CreateNewDatabase = false
                };

                dacService.Deploy(dacpac, dbName, upgradeExisting: true, deployOptions);

                // Remember timestamp
                _lastDacpacWriteTime = dacpacWriteTime;
            }
        }

        // Explicitly runs DataAnnotations validation on a DTO.
        // Intended for DTO-validation test scenarios only.
        protected static void ValidateDto(object dto)
        {
            Validator.ValidateObject(
                dto,
                new ValidationContext(dto),
                validateAllProperties: true
            );
        }
    }

    // =====================================================================
    // Fake user for audit + authentication (NOT USED ANYMORE - keeping for reference)
    // =====================================================================
    public class TestUserInfo : IUserInfo
    {
        public int? UserId { get; set; } = 9999;
        public string? FirstName { get; set; } = "Test";
        public string? LastName { get; set; } = "User";
        public string? PhoneNo { get; set; } = "0000000000";
        public string? Email { get; set; } = "test@test.com";
        public int? RoleId { get; set; } = 1;
        public int? PlantId { get; set; } = null;
        public bool IsAdministrator { get; set; } = true;
        public string? Token { get; set; } = "test-token";
        public bool IsActive { get; set; } = true;
    }
}