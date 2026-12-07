using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Entities.Models.Auth;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class DynamicQueryRepository(DbContext context, IUserInfo userInfo) : IDynamicQuery
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion MEMBER VARIABLES

        #region GET

        public async Task<int> ExecuteQueryCountAsync(string query)
        {
            using var connection = _context.CreateConnection();

            // Inject logged-in user parameters
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", _userInfo.UserId);
            parameters.Add("@RoleId", _userInfo.RoleId);

            var safeQuery = $@"
            BEGIN TRANSACTION;
            {query};
            ROLLBACK TRANSACTION;
        ";

            var count = await connection.ExecuteScalarAsync<int>(
                safeQuery,
                parameters
            );

            return count;
        }

        #endregion GET

    }
}
