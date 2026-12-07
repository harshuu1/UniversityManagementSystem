using Application.Modules.Token.Queries;
using Dapper;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class TokenRepository : ITokenRepository, IToken
    {
        private readonly DbContext _context;

        public TokenRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsValidTokenAsync(string token)
        {
            using var connection = _context.CreateConnection();
            //var query = "SELECT COUNT(1) FROM UserToken WHERE Token = @Token AND ExpiryDate > GETUTCDATE()";
            var query = TokenSQLQuery.IsValidTokenQuery;

            var result = await connection.ExecuteScalarAsync<int>(query, new { Token = token });
            return result > 0;
        }
    }
}
