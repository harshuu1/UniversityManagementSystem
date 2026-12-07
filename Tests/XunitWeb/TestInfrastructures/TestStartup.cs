using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

public class TestWebApplicationFactory<TStartup>
    : WebApplicationFactory<TStartup> where TStartup : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((ctx, configBuilder) =>
        {
            configBuilder.AddJsonFile(
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
                optional: false
            );
        });
    }
}

//using Dapper;
//using Entities.Models.Auth;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Mvc.Testing;
//using Microsoft.Data.SqlClient;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.SqlServer.Dac;
//using DBContext = DapperDB.DapperDbContext.DbContext;

//namespace XunitWeb
//{
//    public class TestWebApplicationFactory<TStartup>
//        : WebApplicationFactory<TStartup> where TStartup : class
//    {
//        protected override void ConfigureWebHost(IWebHostBuilder builder)
//        {
//            builder.UseEnvironment("Testing");

//            builder.ConfigureAppConfiguration((ctx, configBuilder) =>
//            {
//                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
//                configBuilder.AddJsonFile(path, optional: false);
//            });

//            builder.ConfigureServices(services =>
//            {
//                var provider = services.BuildServiceProvider();
//                var config = provider.GetRequiredService<IConfiguration>();

//                string testDbConn = config.GetConnectionString("TestDb")
//                    ?? throw new Exception("TestDb missing in appsettings.json");

//                // =============================================================
//                // NEW DACPAC PATH LOGIC (shared with BaseTest)
//                // =============================================================
//                string dacpacPath = Path.Combine(AppContext.BaseDirectory, "Database", "DynamicDemo.dacpac");

//                if (!File.Exists(dacpacPath))
//                    throw new FileNotFoundException($"DACPAC file not found: {dacpacPath}");

//                // Create DB + Apply schema
//                EnsureTestDatabaseUpToDate(testDbConn, dacpacPath);

//                // Override DbContext for TestDb
//                var dbDescriptor = services.FirstOrDefault(x => x.ServiceType == typeof(DBContext));
//                if (dbDescriptor != null)
//                    services.Remove(dbDescriptor);

//                services.AddScoped<DBContext>(_ =>
//                {
//                    var overrideConfig = new ConfigurationBuilder()
//                        .AddInMemoryCollection(new Dictionary<string, string?>
//                        {
//                            { "ConnectionStrings:connection", testDbConn }
//                        })
//                        .Build();

//                    return new DBContext(overrideConfig);
//                });

//                // Fake user
//                services.AddSingleton<IUserInfo>(new TestUserInfo());
//            });
//        }

//        private void EnsureTestDatabaseUpToDate(string testDbConn, string dacpacPath)
//        {
//            var builder = new SqlConnectionStringBuilder(testDbConn);
//            string dbName = builder.InitialCatalog;

//            builder.InitialCatalog = "master";

//            using (var masterConn = new SqlConnection(builder.ConnectionString))
//            {
//                masterConn.Open();

//                int exists = masterConn.ExecuteScalar<int>(
//                    $"SELECT COUNT(*) FROM sys.databases WHERE name = '{dbName}'");

//                if (exists == 0)
//                    masterConn.Execute($"CREATE DATABASE [{dbName}]");
//            }

//            var dacService = new DacServices(builder.ConnectionString);
//            var dacpac = DacPackage.Load(dacpacPath);

//            var deployOptions = new DacDeployOptions
//            {
//                BlockOnPossibleDataLoss = false,
//                CreateNewDatabase = false
//            };

//            dacService.Deploy(dacpac, dbName, upgradeExisting: true, deployOptions);
//        }
//    }

//    public class TestUserInfo : IUserInfo
//    {
//        public int? UserId { get; set; } = 9999;
//        public string? FirstName { get; set; } = "Test";
//        public string? LastName { get; set; } = "User";
//        public string? PhoneNo { get; set; } = "0000000000";
//        public string? Email { get; set; } = "test@test.com";
//        public int? RoleId { get; set; } = 1;
//        public string? Token { get; set; } = "test-token";
//        public bool IsActive { get; set; } = true;
//    }
//}


