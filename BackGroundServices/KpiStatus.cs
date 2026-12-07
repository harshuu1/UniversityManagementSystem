using Dapper;
using Entities.Models.Kpi;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BackGroundServices
{
    public class KpiStatus
    {
        public static async Task<int> RunAsync(string[] args)
        {


            try
            {
                var serviceProvider = new ServiceCollection()
                    .AddSingleton<IConfiguration>(provider =>
                    {
                        return new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                            .Build();
                    })
                    .AddTransient<KpiUpdate>()
                    .BuildServiceProvider();

                var kpiUpdate = serviceProvider.GetRequiredService<KpiUpdate>();

                await kpiUpdate.UpdateKpiStatus_All();

                Console.WriteLine("********** KPI update completed successfully. **********");
               // Console.ReadLine();
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"********** Error occurred: {ex.Message} **********");
               // Console.ReadLine();

                return 1;
            }
        }
    }

    public class KpiUpdate
    {
        private readonly string? _connectionString;

        public KpiUpdate(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connection");
        }

        public async Task<List<KpiModel>> UpdateKpiStatus_All()
        {
            var query = @"SELECT * FROM Kpi";

            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<KpiModel>(query);

            foreach (var data in result)
            {
                var kpiQuery = data.KPIQuery;
                int id = data.ID;

                Console.WriteLine($"Executing KPI Query: {kpiQuery} for Id: {id}");

                string countQuery = $"SELECT COUNT(*) FROM ({kpiQuery}) AS CountSubquery;";
                int resultCount = await connection.ExecuteScalarAsync<int>(countQuery);

                // Get last ActualValue from KpiMesurement
                var lastValueQuery = @"SELECT TOP 1 ActualValue 
                               FROM KpiMesurement 
                               WHERE KpiId = @KpiId 
                               ORDER BY MeasureDate DESC";

                int? lastActualValue = await connection.ExecuteScalarAsync<int?>(lastValueQuery, new { KpiId = id });

                if (lastActualValue != resultCount)
                {
                    // Update ActualValue in Kpi
                    var updateKpi = @"UPDATE Kpi SET ActualValue = @count WHERE Id = @Id;";
                    await connection.ExecuteAsync(updateKpi, new { count = resultCount, Id = id });

                    // Insert into KpiMesurement
                    var insertMeasurement = @"INSERT INTO KpiMesurement (KpiId, ActualValue, MeasureDate) 
                                      VALUES (@KpiId, @count, GETUTCDATE());";
                    await connection.ExecuteAsync(insertMeasurement, new { count = resultCount, KpiId = id });
                }
                else
                {
                    Console.WriteLine($"Skipping insert for KPI Id {id} as value {resultCount} is same as last.");
                }
            }

            return result.ToList();
        }

    }
}
