using Application.Modules.ExcelReportConfig.Queries;
using ClientAdmin.Models.ExcelReportConfiguration;
using Dapper;
using System.Data;
using static DapperDB.DapperDbContext;

namespace Infrastructure.Repositories
{
    public class ExcelReportConfigRepository(DbContext context) : IExcelReportConfig
    {
        private readonly DbContext _context = context;

        #region GET

        public async Task<List<ExcelReportConfigModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            var result = await connection.QueryAsync<ExcelReportConfigModel>(
                ExcelReportConfigSQLQuery.GetAllQuery
            );
            return result.ToList();
        }

        public async Task<ExcelReportConfigModel?> GetById(int id)
        {
            using var connection = _context.CreateConnection();

            var master = await connection.QueryFirstOrDefaultAsync<ExcelReportConfigModel>(
                ExcelReportConfigSQLQuery.GetById,
                new { Id = id }
            );

            if (master == null) return null;

            var headerFields = await connection.QueryAsync<string>(
                ExcelReportConfigSQLQuery.GetHeaderFieldsByConfigId,
                new { Id = id }
            );

            master.HeaderFields = headerFields.ToList();

            return master;
        }

        #endregion

        #region CREATE

        public async Task<int> Create(ExcelReportConfigModel model)
        {
            using var connection = _context.CreateConnection();

                if (connection.State != ConnectionState.Open)
                connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                var configId = await connection.ExecuteScalarAsync<int>(
                    ExcelReportConfigSQLQuery.InsertMasterQuery,
                    new { model.ReportName, model.Description, model.HeaderQueryId,
                        CreatedBy = model.CREATEDBY,     
                        ModifiedBy = model.MODIFIEDBY
                    },
                    transaction
                );

                foreach (var field in model.HeaderFields)
                    await connection.ExecuteAsync(
                        ExcelReportConfigSQLQuery.InsertHeaderField,
                        new { ExcelConfigId = configId, FieldName = field },
                        transaction
                    );

                transaction.Commit();
                return configId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion

        #region UPDATE

        public async Task<bool> Update(ExcelReportConfigModel model)
        {
            using var connection = _context.CreateConnection();

            if (connection.State != ConnectionState.Open)
                connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(
                    ExcelReportConfigSQLQuery.UpdateMasterQuery,
                    new { model.Id, model.ReportName, model.Description, model.HeaderQueryId },
                    transaction
                );

                await connection.ExecuteAsync(
                    ExcelReportConfigSQLQuery.DeleteHeaderFieldsByConfigId,
                    new { Id = model.Id },
                    transaction
                );

                foreach (var field in model.HeaderFields)
                    await connection.ExecuteAsync(
                        ExcelReportConfigSQLQuery.InsertHeaderField,
                        new { ExcelConfigId = model.Id, FieldName = field },
                        transaction
                    );

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }



        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            if (connection.State != ConnectionState.Open)
                connection.Open();

            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(
                    ExcelReportConfigSQLQuery.DeleteHeaderFieldsByConfigId,
                    new { Id = id },
                    transaction
                );

                await connection.ExecuteAsync(
                    ExcelReportConfigSQLQuery.DeleteMasterQuery,
                    new { Id = id },
                    transaction
                );

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        #endregion

        #region QUERY DROPDOWN

        public async Task<IEnumerable<ExcelReportConfigDto>> GetHeaderQueries()
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<ExcelReportConfigDto>(
                ExcelReportConfigSQLQuery.GetHeaderQueries
            );
        }
        public async Task<IEnumerable<string>> GetQueryFields(int queryId)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<string>(
                ExcelReportConfigSQLQuery.GetQueryFields,
                new { QueryId = queryId }
            );
        }

        public async Task<bool> ValidateDuplicateReportName(string? reportName, int id)
        {
            using var connection = _context.CreateConnection();

            var duplicateCount = await connection.ExecuteScalarAsync<int>(
                ExcelReportConfigSQLQuery.DuplicateReportNameCheck,
                new { ReportName = reportName, Id = id }
            );

            return duplicateCount > 0;
        }


        #endregion
    }
}