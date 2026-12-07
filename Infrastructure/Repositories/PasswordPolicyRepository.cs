using Application.Modules.PasswordPolicy.Queries;
using Dapper;
using DTOs.PasswordPolicy;
using Entities.Models.PasswordPolicy;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class PasswordPolicyRepository(DbContext context ) : IPasswordPolicy
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;

        #endregion

        #region GET

        public async Task<PasswordPolicyDto?> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<PasswordPolicyDto>(PasswordPolicySQLQuery.GetById, new { id });
        }

        #endregion

        #region POST & PUT

        public async Task<Response> GetPagedListAsync(Request request)
        {
            string sql = GridQueryBuilder.BuildGetAllQuery(request,PasswordPolicySQLQuery.BaseQuery,PasswordPolicySQLQuery.CountQuery);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<PasswordPolicyGridDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<int> Create(PasswordPolicyModel passwordPolicy)
        {

            using var connection = _context.CreateConnection(); 
            return await connection.ExecuteScalarAsync<int>(PasswordPolicySQLQuery.Create, passwordPolicy);
        }

        public async Task<bool> Update(PasswordPolicyModel passwordPolicy)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PasswordPolicySQLQuery.Update, passwordPolicy);
            return rows > 0;
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            int res = await connection.ExecuteAsync(PasswordPolicySQLQuery.Delete, new { id });
            return res > 0;
        }

        #endregion
    }
}