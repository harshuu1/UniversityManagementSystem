using Application.Modules.Integration.Queries;
using Dapper;
using Entities.Models.Integration;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories;

public class IntegrationRepository(DbContext context) : IIntegration
{
    #region MEMBER VARIABLES
    private readonly DbContext _context = context;
    #endregion


    #region POST 

    public async Task<int> CreateIntegration(IntegrationModel integration)
    {
        using var connection = _context.CreateConnection();

        // Ensure connection is open
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            // Parent Insert
            var parentId = await connection.ExecuteScalarAsync<int>(
                IntegrationSQLQuery.Insert,
                integration,
                transaction
            );

            // ChildOne Insert
            if (integration.ChaildOneIntegartionField != null && integration.ChaildOneIntegartionField.Any())
            {
                foreach (var child in integration.ChaildOneIntegartionField)
                {
                    child.IntegrationFieldID = parentId;

                    await connection.ExecuteAsync(
                        IntegrationSQLQuery.InsertChildOne,
                        child,
                        transaction
                    );
                }
            }

            // ChildTwo Insert
            if (integration.ChaildTwoIntegartionField != null && integration.ChaildTwoIntegartionField.Any())
            {
                foreach (var child in integration.ChaildTwoIntegartionField)
                {
                    child.IntegrationFieldID = parentId;

                    await connection.ExecuteAsync(
                        IntegrationSQLQuery.InsertChildTwo,
                        child,
                        transaction
                    );
                }
            }

            transaction.Commit();

            return parentId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    #endregion POST 

    public async Task<int> UpdateIntegration(int id, IntegrationModel integration)
    {
        using var connection = _context.CreateConnection();

        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            // Update Parent
            await connection.ExecuteAsync(
                IntegrationSQLQuery.Update,
               integration,transaction
            );

            // Delete old ChildOne
            await connection.ExecuteAsync(
                IntegrationSQLQuery.DeleteChildOne,
                new { IntegrationFieldID = id },
                transaction
            );

            // Insert ChildOne
            if (integration.ChaildOneIntegartionField != null && integration.ChaildOneIntegartionField.Any())
            {
                foreach (var child in integration.ChaildOneIntegartionField)
                {
                    child.IntegrationFieldID = id;

                    await connection.ExecuteAsync(
                        IntegrationSQLQuery.InsertChildOne,
                        child,
                        transaction
                    );
                }
            }

            // Delete old ChildTwo
            await connection.ExecuteAsync(
                IntegrationSQLQuery.DeleteChildTwo,
                new { IntegrationFieldID = id },
                transaction
            );

            // Insert ChildTwo
            if (integration.ChaildTwoIntegartionField != null && integration.ChaildTwoIntegartionField.Any())
            {
                foreach (var child in integration.ChaildTwoIntegartionField)
                {
                    child.IntegrationFieldID = id;

                    await connection.ExecuteAsync(
                        IntegrationSQLQuery.InsertChildTwo,
                        child,
                        transaction
                    );
                }
            }

            transaction.Commit();

            return id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
