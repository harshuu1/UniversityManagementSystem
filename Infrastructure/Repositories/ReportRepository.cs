using System.Data;
using Application.Modules.Report.Queries;
using Dapper;
using DTOs.Report;
using Entities.Models.Report;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Services;
using static DapperDB.DapperDbContext;

namespace Repositories
{
    public class ReportRepository(DbContext _context) : IReport
    {
        #region GET

        public async Task<ReportDto> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            var multi = await connection.QueryMultipleAsync(ReportSQLQuery.GetReportById, new { Id = id });

            var report = await multi.ReadFirstOrDefaultAsync<ReportDto>();

            if (report == null)
                return null;

            report.RoleIdList = (await multi.ReadAsync<int>()).ToList();

            return report;

        }

        public async Task<IEnumerable<ReportsByTypeQueryDto>> GetAll(bool? flag = false)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<ReportsByTypeQueryDto>(ReportSQLQuery.GetTypeBasedReport(flag));
        }

        public async Task<Response> GetPagedListAsync(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["CategoryName"] = "rc.name"
            };
            string sql = GridQueryBuilder.BuildGetAllQuery(request, ReportSQLQuery.BaseQuery, ReportSQLQuery.CountQuery, tableAlias:"r", fieldMappings:fieldMappings);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<ReportGridDto>();
            var total = await multi.ReadSingleAsync<int>(); 
            return new Response(data.ToList(), [], total, false);
        }

        /// Determines whether a Report with the given name already exists.
        public async Task<bool> IsReportExistsAsync(string name, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(ReportSQLQuery.CheckReportExists,new { Name = name, Id = id });

            return count > 0;
        }


        #endregion

        #region POST & PUT
        public async Task<int> Create(ReportModel report)
        {
            using var connection = _context.CreateConnection();
            var reportId = await connection.QuerySingleAsync<int>(ReportSQLQuery.CreateReport, report);
            return reportId;
        }

        public async Task InsertRolesForReport(int reportId, int roleId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(ReportSQLQuery.CreateReportRole, new { ReportId = reportId, RoleId = roleId });
        }
        public async Task<bool> Update(ReportModel report)
        {
           using var connection = _context.CreateConnection();
            connection.Open();
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    // Update Report details (including FileName)
                    int reportId = await connection.ExecuteAsync(ReportSQLQuery.updateReport, report, transaction);

                    // Delete existing roles
                    await DeleteReportRoles(report.ID, transaction);
                    transaction.Commit();
                    return reportId > 0;

                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using (var transaction = connection.BeginTransaction())
            {
                try
                {
                    // Delete existing roles 
                    await DeleteReportRoles(id, transaction);
                    // Then delete report
                    int res = await connection.ExecuteAsync(ReportSQLQuery.DeleteReport, new { id }, transaction);
                    transaction.Commit();
                    return res > 0;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task DeleteReportRoles(int reportId, IDbTransaction transaction)
        {
            var connection = transaction.Connection;
            await connection.ExecuteAsync(ReportSQLQuery.DeleteReportRole, new { ReportId = reportId }, transaction);
        }

        #endregion

    }
}
