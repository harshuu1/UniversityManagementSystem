using Application.Modules.ValueMapper.Queries;
using Dapper;
using DTOs.ValueMapper;
using Entities.Models.ValueMapper;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class ValueMapperRepository(DbContext context) : IValueMapper
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;

        #endregion

        #region GET
        public async Task<List<int>> GetValueMapperAsync(ValueMapperDTO valueMapper)
        {
            if (string.IsNullOrWhiteSpace(valueMapper?.sourceTableName))
                return new List<int>();

            using var connection = _context.CreateConnection();

            var rawName = valueMapper.sourceTableName.Trim().Trim('[', ']');
            string? schemaName = null;
            string tableName = rawName;
            if (rawName.Contains('.'))
            {
                var parts = rawName.Split('.', 2);
                schemaName = parts[0].Trim('[', ']');
                tableName = parts[1].Trim('[', ']');
            }

            var resolved = await connection.QueryFirstOrDefaultAsync<(string SchemaName, string TableName)>(
                @"SELECT TOP 1 TABLE_SCHEMA AS SchemaName, TABLE_NAME AS TableName
                  FROM INFORMATION_SCHEMA.TABLES
                  WHERE TABLE_TYPE = 'BASE TABLE'
                    AND LOWER(TABLE_NAME) = LOWER(@TableName)
                    AND (@SchemaName IS NULL OR LOWER(TABLE_SCHEMA) = LOWER(@SchemaName))
                  ORDER BY CASE LOWER(TABLE_SCHEMA)
                      WHEN 'app' THEN 1
                      WHEN 'admin' THEN 2
                      WHEN 'config' THEN 3
                      WHEN 'dbo' THEN 4
                      ELSE 5 END",
                new { TableName = tableName, SchemaName = schemaName });

            if (string.IsNullOrWhiteSpace(resolved.TableName))
                return new List<int>();

            var sql = $"SELECT ID FROM [{resolved.SchemaName}].[{resolved.TableName}] ORDER BY ID";
            var orders = (await connection.QueryAsync<int>(sql)).ToList();

            return orders;
        }

        #endregion
    }
}
