using Dapper;
using DTOs.PredefindQuery;
using Entities.Models.FieldDefination;
using Entities.Models.PredefinedQuery;
using Entities.Models.Request;
using Entities.Models.Response;
using System.Data;

namespace Interfaces
{
    public interface IPredefinedQuery
    {
        Task<bool> ExecuteDynamicQuery<T>(string queryName, T parameters);
        Task<dynamic?> ExecuteQueryForSingleRecord(string queryName, long recordId);
        Task<IEnumerable<dynamic>> ExecuteQueryAllRecords(string queryName, long recordId = 0);
        Task<IEnumerable<dynamic>> ExecuteChildQueryRecords(string queryName, long parentRecordId);
    }

    public interface IPredefinedQueryRepository : IPredefinedQuery
    {
        Task<IEnumerable<PredefinedQueryModel>> GetAll(int? queryTypeId = null);
        Task<Response> GetPagedListAsync(Request request);
        Task<Response> GetChildrenPagedAsync(int parentId);
        Task<IEnumerable<PredefinedQueryModel>> GetPredefinedQueries();
        Task<PredefinedQueryDto> GetById(int id);
        Task<IEnumerable<FieldTypeModel>> GetFieldTypes();
        Task<PredefinedQueryUsageDtoModel> GetPredefinedQueryUsage(int predefinedQueryId);
        Task<bool> IsPredefinedQueryExistsAsync(string name, int id);
        Task<int> Create(PredefinedQueryModel Model);   
        Task<bool> Update(PredefinedQueryModel Model);
        Task<bool> Delete(int id);
        Task<IEnumerable<dynamic>> ExecuteQuery(string sql, DynamicParameters parameters);
        new Task<bool> ExecuteDynamicQuery<T>(string queryName, T parameters);
        Task<(bool Success, string ErrorMessage)> ExecuteTestQuery(string query);
        Task<bool> RecalculateKpis(PredefinedQueryModel Model, IDbConnection connection);
        Task<bool> ValidatePredefinedQuery(PredefinedQueryModel model, IDbConnection connection);
        Task<IEnumerable<DetailQueryDto>> GetReportDetailQuery( int currentQueryId );
        Task<IEnumerable<PredefinedQueryDto>> ExecuteParentSearchAsync(string searchText);
        Task<PredefinedQueryUsageDtoModel> GetDetailQueryExternalUsagesAsync(int detailId);
    }
}
