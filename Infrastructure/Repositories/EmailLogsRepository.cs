using Application.Modules.EmailLogs.Queries;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Entities.Models.Auth;
using Entities.Models.EmailLog;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Microsoft.Data.SqlClient;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class EmailLogsRepository(DbContext context) : IEmailLogs
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;

        #endregion

        #region INSERT

        public async Task<int> AddAsync(EmailLog entity)
        {
            using var connection = _context.CreateConnection();

            var sql = GetEmailLogsSQLQuery.Insert;

            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        #endregion

        #region GET ALL WITH FILTER

        public async Task<Response> GetPagedListAsync(Request request)
        {
            string baseQuery = GetEmailLogsSQLQuery.BaseQuery;
            string countQuery = GetEmailLogsSQLQuery.CountQuery;
            var parameters = new DynamicParameters();

            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EL.Id",
                ["emailTo"] = "EL.EmailTo",
                ["subject"] = "EL.Subject",
                ["status"] = "EL.Status",
                ["sentAt"] = "EL.SentAt"
            };

            parameters.AddDynamicParams(request);

            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                baseQuery,
                countQuery,
                orderBy: "EL.Id",
                tableAlias: "EL",
                fieldMappings: fieldMappings
            );

            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, parameters);
            var data = await multi.ReadAsync<EmailLog>();
            var total = await multi.ReadSingleAsync<int>();

            return new Response(data.ToList(), [], total, false);
        }

        #endregion

        #region GET BY ID

        public async Task<EmailLog?> GetByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<EmailLog>(GetEmailLogsSQLQuery.GetById, new { Id = id });
        }

        #endregion
    }
}
