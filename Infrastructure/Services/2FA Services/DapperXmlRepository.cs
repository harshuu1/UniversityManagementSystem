using Dapper;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Xml.Linq;
using static DapperDB.DapperDbContext;

namespace Infrastructure.DataProtection;

public class DapperXmlRepository(
    IServiceScopeFactory scopeFactory,
    ILogger<DapperXmlRepository> logger) : IXmlRepository
{
    private const string Schema = "admin";

    public IReadOnlyCollection<XElement> GetAllElements()
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            using var connection = scope.ServiceProvider
                .GetRequiredService<DbContext>()
                .CreateConnection();

            var rows = connection.Query<string>(
                $"SELECT [Xml] FROM [{Schema}].[DataProtectionKeys]");

            return rows
                .Select(XElement.Parse)
                .ToList()
                .AsReadOnly();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to load data protection keys.");
            return Array.Empty<XElement>();
        }
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            using var connection = scope.ServiceProvider
                .GetRequiredService<DbContext>()
                .CreateConnection();

            connection.Execute(
                $"""
                INSERT INTO [{Schema}].[DataProtectionKeys]
                    ([FriendlyName], [Xml])
                VALUES
                    (@FriendlyName, @Xml)
                """,
                new
                {
                    FriendlyName = friendlyName,
                    Xml = element.ToString(SaveOptions.DisableFormatting)
                });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to store data protection key.");
            throw;
        }
    }
}