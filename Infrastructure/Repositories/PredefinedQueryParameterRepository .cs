using Application.Modules.PredefinedQuery.Queries;
using Dapper;
using DTOs.Predefiend_Query_Parameter;
using Entities.Models.Auth;
using Entities.Models.PredefinedQuery;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class PredefinedQueryParameterRepository(DbContext context, UserInfo userInfo) : IPredefinedQueryParameter
    {
        #region MEMBER VARIABLES 

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET 
        public async Task<IEnumerable<PredefinedQueryParameterModel>> GetAll()
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<PredefinedQueryParameterModel>(PredefinedQueryParameterSQLQuery.GetAll);
        }

        public async Task<IEnumerable<PredefinedQueryParameterDto>> GetByQueryId(int queryId)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<PredefinedQueryParameterDto>(PredefinedQueryParameterSQLQuery.GetByQueryId, new { QueryId = queryId });
        }

        public async Task<PredefinedQueryParameterDto?> GetById(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<PredefinedQueryParameterDto>(PredefinedQueryParameterSQLQuery.GetById , new { ID = id });
        }

        #endregion

        #region POST & PUT  
        public async Task<int> Create(PredefinedQueryParameterModel param)
        {
            using var conn = _context.CreateConnection();
            return await conn.ExecuteScalarAsync<int>(PredefinedQueryParameterSQLQuery.Create, param);
        }

        public async Task<bool> Update(PredefinedQueryParameterModel param)
        {
            using var conn = _context.CreateConnection();
            var rows = await conn.ExecuteAsync(PredefinedQueryParameterSQLQuery.Update, param);

            return rows > 0;  
        }

        public async Task BulkInsertOrUpdate(IEnumerable<PredefinedQueryParameterModel> parameters)
        {
            using var conn = _context.CreateConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                foreach (var obj in parameters)
                {
                    if (string.IsNullOrEmpty(obj.ParamName))
                        continue;

                    var exists = await conn.ExecuteScalarAsync<int>(
                        PredefinedQueryParameterSQLQuery.CheckExists, new { obj.ID }, transaction) > 0;

                    if (exists)
                    {
                        await conn.ExecuteAsync(PredefinedQueryParameterSQLQuery.BulkUpdate, obj, transaction);
                    }
                    else
                    {
                        await conn.ExecuteAsync(PredefinedQueryParameterSQLQuery.BulkInsert, obj, transaction);
                    }
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion

        #region DELETE 

        public async Task<int> Delete(int id)
        {
            using var conn = _context.CreateConnection();
            return await conn.ExecuteAsync(PredefinedQueryParameterSQLQuery.Delete, new { ID = id });
        }

        public async Task DeleteParametersNotInList(int predefinedQueryId, List<int> keepIds)
        {
            using var conn = _context.CreateConnection();
            await conn.ExecuteAsync(PredefinedQueryParameterSQLQuery.DeleteExcept,
                new
                {
                    PredefinedQueriesID = predefinedQueryId,
                    KeepIds = keepIds
                }
            );
        }

        #endregion
    }
}