using Dapper;
using Entities.Models.PredefinedQuery;
using Interfaces;
using static DapperDB.DapperDbContext;
using Application.Modules.PredefinedQuery.Queries;

namespace Repositories
{
    public class QueryTypeRepository(DbContext context) : IQueryType
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;

        #endregion

        #region GET

        public async Task<IEnumerable<QueryTypeModel>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<QueryTypeModel>(QueryTypeSQLQuery.GetAll);
        }

        #endregion
    }
}
