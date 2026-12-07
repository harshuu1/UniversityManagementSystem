using Dapper;
using Entities.Enums;
using Entities.Models.FieldDefination;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class FieldTypeRepository(DbContext context) : IFieldType
    {
        string AdminSchema = DatabaseSchema.Admin.ToString();

        public async Task<IEnumerable<FieldTypeModel>> GetAllFieldTypesAsync()
        {
            return await GetAllAsync();
        }

        public async Task<IEnumerable<FieldTypeModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            string sql = $@"SELECT [Id], [Name] FROM [{AdminSchema}].[FieldTypes] ORDER BY [Name];";
            using var conn = context.CreateConnection();
            return await conn.QueryAsync<FieldTypeModel>(sql);
        }
    }
}
