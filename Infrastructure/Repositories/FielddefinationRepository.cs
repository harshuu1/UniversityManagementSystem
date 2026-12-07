using Application.Modules.FieldDefinition.Queries;
using Dapper;
using DTOs.FieldDefination;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class FieldDefinationRepository(DbContext context) : IFieldDefination
    {
        #region MEMBER VARIABLE

        private readonly DbContext _context = context;
        #endregion

        #region GET

        public async Task<IEnumerable<FieldDefinitionDto>> GetNamesByTableId(int tableId)
        {
            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<FieldDefinitionDto>(FieldDefinitionSQLQuery.GetFieldsByTable, new { TableId = tableId });
            }
        }
        #endregion
    }
}