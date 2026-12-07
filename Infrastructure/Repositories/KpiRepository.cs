using System.Data;
using System.Text.RegularExpressions;
using Dapper;
using Entities.Models.Kpi;
using Entities.Models.Request;
using Entities.Models.Response;
using Interfaces;
using Microsoft.Data.SqlClient;
using static DapperDB.DapperDbContext;
using Application.Modules.Kpi.Queries;
using DTOs.Kpi;
using Entities.Models.Auth;
using DPL.Telerik.Barcode.Validation;
using System.ComponentModel.DataAnnotations;
using Services;

namespace Repositories
{
    public class KpiRepository(DbContext context, UserInfo userInfo) : IKpi
    {
        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET 

        public async Task<IEnumerable<KpiModel>> GetAll()
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<KpiModel>(KpiSQLQuery.GetAllQuery);
        }

        public async Task<KpiDto> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<KpiDto>(
                KpiSQLQuery.GetKpiById,
                new { Id = id }
            ) ?? new KpiDto();
        }

        public async Task<KpiUsageDto> GetUsage(int kpiId)
        {
            using var connection = _context.CreateConnection();

            var list = (await connection.QueryAsync<KpiUsageItemDto>(
                KpiSQLQuery.GetKpiUsageQuery,
                new { KpiId = kpiId }
            )).ToList();

            int maxVisible = 3;

            if (list.Count > maxVisible)
            {
                int remaining = list.Count - maxVisible;

                var visibleList = list.Take(maxVisible).ToList();
                                
                visibleList.Add(new KpiUsageItemDto
                {
                    UsageId = null,
                    DashboardProfileName = $"+{remaining} more...",
                    KpiId = kpiId
                });

                list = visibleList;
            }

            return new KpiUsageDto
            {
                KpiId = kpiId,
                UsageList = list
            };
        }

        public async Task<KpiModel> GetActualValue(int? kpiId)
        {
            using var connection = _context.CreateConnection();
            try
            {
                var actualValue = await connection.ExecuteScalarAsync<decimal?>(
                    KpiSQLQuery.GetKpiActualValue,
                    new { Id = kpiId }
                );
                if (actualValue == null)
                {
                    return new KpiModel
                    {
                        Success = false,
                        ActualValue = null
                    };
                }
                return new KpiModel
                {
                    Success = true,
                    ActualValue = actualValue.HasValue
                ? (int?)Convert.ToInt32(actualValue.Value)
                : null
                };
            }
            catch (ApplicationException)
            {
                return new KpiModel
                {
                    Success = false,
                    ActualValue = null
                };
            }
        }

        private async Task<int> GetActualValueFromQuery(int predefinedQueryId, IDbConnection connection, IDbTransaction transaction)
        {
            string? dynamicQuery = await connection.ExecuteScalarAsync<string>(
                KpiSQLQuery.GetDynamicQueryById,
                new { Id = predefinedQueryId },
                transaction
            );
            if (string.IsNullOrEmpty(dynamicQuery))
                throw new ValidationException("predefinedQuery is not found");

            var parameters = new { _userInfo.UserId, _userInfo.RoleId };
            int resultCount = 0;

            string normalizedQuery = Regex.Replace(dynamicQuery, @"\s+", " ").Trim();
            if (normalizedQuery.Contains("SELECT COUNT(", StringComparison.OrdinalIgnoreCase))
            {
                resultCount = await connection.ExecuteScalarAsync<int>(dynamicQuery, parameters, transaction);
            }
            return resultCount;
        }

        /// Determines whether a Kpi with the given name already exists.
        public async Task<bool> IsKpiExistsAsync(string DisplayName, int id)
        {
            using var connection = _context.CreateConnection();

            int count = await connection.ExecuteScalarAsync<int>(KpiSQLQuery.CheckKpiExists,new { DisplayName, Id = id });

            return count > 0;
        }


        #endregion

        #region POST & PUT

        public async Task<int> Create(KpiModel kpi)
        {
            using var connection = _context.CreateConnection();

            if (connection.State != ConnectionState.Open)
                connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                int resultCount = await GetActualValueFromQuery(kpi.PredefinedQueryId, connection, transaction);
              
                int kpiId = await connection.ExecuteScalarAsync<int>(
                    KpiSQLQuery.InsertKpi,
                    new
                    {
                        kpi.DisplayName,
                        kpi.KPITitle,
                        kpi.GoalValue,
                        kpi.Threshold,
                        kpi.PredefinedQueryId,
                        kpi.LinkedReportId,   
                        kpi.LinkedFormId,       
                        kpi.CREATEDBY,
                        kpi.CREATEDDATE,
                        ActualValue = resultCount
                    },
                    transaction
                );
                await connection.ExecuteAsync(
                    KpiSQLQuery.InsertKpiMeasurement,
                    new
                    {
                        KpiId = kpiId,
                        ActualValue = resultCount,
                        CreatedBy = kpi.CREATEDBY
                    },
                    transaction
                );

                transaction.Commit();
                return kpiId;
            }
            catch (ApplicationException)
            {
                transaction.Rollback();
                return 0;
            }
        }
        public async Task<Response> GetPagedListAsync(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["displayName"] = "k.DisplayName",
                ["kpiTitle"] = "k.KpiTitle",
                ["kpiQuery"] = "pdk.Name",
                ["goalValue"] = "k.GoalValue",
                ["threshold"] = "k.Threshold"
            };

            string sql = GridQueryBuilder.BuildGetAllQuery(request, KpiSQLQuery.BaseQuery, KpiSQLQuery.CountQuery,"k.Id","k", fieldMappings);
            using var connection = _context.CreateConnection();
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var data = await multi.ReadAsync<GridKpiDto>();
            var total = await multi.ReadSingleAsync<int>();
            return new Response(data.ToList(), [], total, false);
        }

        public async Task<bool> Update(KpiModel kpi)
        {
            using var connection = _context.CreateConnection();

            if (connection.State != ConnectionState.Open)
                connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                int resultCount = await GetActualValueFromQuery(kpi.PredefinedQueryId, connection, transaction);

                int updateRows = await connection.ExecuteAsync(
                    KpiSQLQuery.UpdateKpi,
                    kpi,
                    transaction
                );
                int insertRows = await connection.ExecuteAsync(
                    KpiSQLQuery.InsertNewMeasurement,
                    new
                    {
                        KpiId = kpi.ID,
                         kpi.LinkedReportId,  
                         kpi.LinkedFormId,       
                        ActualValue = resultCount,
                        CreatedBy = kpi.MODIFIEDBY
                    },
                    transaction
                );

                transaction.Commit();
                return updateRows > 0 && insertRows > 0;
            }
            catch (ApplicationException)
            {
                transaction.Rollback();
                return false;
            }
        }

        #endregion

        #region DELETE

        public async Task<bool> Delete(int id)
        {
            using var connection = _context.CreateConnection();

            if (connection.State != ConnectionState.Open)
                await ((SqlConnection)connection).OpenAsync();

            using var transaction = connection.BeginTransaction();

            try
            {
                int rowsAffected = await connection.ExecuteAsync(
                    KpiSQLQuery.DeleteKpi,
                    new { Id = id },
                    transaction
                );

                if (rowsAffected > 0)
                {
                    transaction.Commit();
                    return true;
                }
                else
                {
                    transaction.Rollback();
                    return false;
                }
            }
            catch (ApplicationException)
            {
                transaction.Rollback();
                return false;
            }
        }

        #endregion
    }
}

