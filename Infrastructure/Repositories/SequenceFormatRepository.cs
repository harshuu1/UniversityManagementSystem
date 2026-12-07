using Application.Modules.SequenceFormat.Queries;
using Dapper;
using DTOs.SequenceFormat;
using Entities.Models.Auth;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SequenceFormat;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;
namespace Repositories
{
    public class SequenceFormatRepository(DbContext context, UserInfo userInfo) : ISequenceFormat
    {
        #region MEMBER VARIABLES
        
        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET 

        public async Task<IEnumerable<SequenceFormatModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<SequenceFormatModel>(SequenceFormatSQLQuery.GetAll);
        }

        public async Task<SequenceFormatModel?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<SequenceFormatModel>(
                SequenceFormatSQLQuery.GetById, new { id });
        }




        public async Task<bool> ExistsByName(string sequenceName, int? excludeId = null)
        {
            var query = SequenceFormatSQLQuery.GetSequenceFormatName + " AND (@Id IS NULL OR Id != @Id)";

            using var connection = _context.CreateConnection();
            var count = await connection.ExecuteScalarAsync<int>(query, new { SequenceName = sequenceName, Id = excludeId });
            return count > 0;
        }

        #endregion

        #region POST & PUT
        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request, SequenceFormatSQLQuery.BaseQuery,SequenceFormatSQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<SequenceFormatDTO>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }
        public async Task<int> Create(SequenceFormatModel format)
        {
            format.CREATEDDATE = DateTime.UtcNow;
            format.CREATEDBY = _userInfo.UserId;

            using var connection = _context.CreateConnection();
            return await connection.ExecuteScalarAsync<int>(SequenceFormatSQLQuery.Create, format);
        }

        public async Task<bool> Update(SequenceFormatModel format)
        {
            format.MODIFIEDDATE = DateTime.UtcNow;
            format.MODIFIEDBY = _userInfo.UserId;
            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(SequenceFormatSQLQuery.Update, format);
            return rows > 0;

        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(SequenceFormatSQLQuery.Delete, new { id });
            return rows > 0;
        }
        #endregion        

    }
}