using Application.Modules.TableDefination.Queries;
using Dapper;
using Entities.Models.Table;
using Interfaces;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class TableRepository(DbContext context) : ITable
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;

        #endregion

        #region GET

        public async Task<IEnumerable<TableModel>> GetAll()
        {
            return await GetTables();
        }

        public async Task<List<TableModel>> GetTables()
        {
            //var query = "SELECT * FROM TableDefination";
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<TableModel>(TableDefinationSQLQueries.GetTables);
                return result.ToList();
  
        }
        public async Task<List<string>> GetAllFieldsList(string tableName)
        {
            //var sql = @"SELECT COLUMN_NAME 
            //    FROM INFORMATION_SCHEMA.COLUMNS 
            //    WHERE TABLE_NAME = @tableName";
            using var connection = _context.CreateConnection();
            var fields = await connection.QueryAsync<string>(TableDefinationSQLQueries.GetFieldsList, new { tableName });
                return fields.ToList();
        }

        #endregion
    }
}
