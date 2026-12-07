using DTOs.AppUser;
using DTOs.RestPushIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.RestPushIntegration;
using System.Data;

namespace Interfaces
{
    public interface IRestPushIntegration
    {
        Task<RestPushIntegrationDTO?> GetIntegrationById(int id);
        Task<bool> DeleteIntegration(int id);
        Task<int> CreateIntegration(RestPushIntegrationFrameworkHeaderModel integration);
        Task<int> UpdateIntegration(RestPushIntegrationFrameworkHeaderModel integration);
        Task<Response> GetPagedListAsync(Request request);
        Task<int> SaveDetailConfiguration(RestPushIntegrationFrameworkDetailModel model);
        Task<bool> DeleteDetailConfiguration(int id);
        Task<Response> GetPagedListAsyncDetail(Request request, int? headerId, int? detailTableId, int? detailQueryId);
        Task<GetTableIdFromHeaderDTO?> GetTableIdFromHeader(int Id);
        Task<List<GetFieldsByTableIdDTO>> GetFieldsByTableId(int tableId);
        Task<string?> GetJsonKeysByHeadreIdAsync(int headerId);
        Task<bool> DeleteDetailConfigurationByHeaderId(int headerId);
        Task<bool> DeleteHeaderDetailConfigurationByHeaderId(int headerId);
        Task<int> SaveRequestParameter(RESTPushIntegrationRequestParametersModel parameter);
        Task<List<RequestParameterDTO>> GetRequestParametersByHeaderId(int headerId);
        Task<bool> DeleteRequestParameter(int id);
        Task<List<GetDetailTableDTO>> GetDetailTable(int tableId);
        Task<List<PredefinedQueryDto>> GetByQueryTypeName();
        Task<bool> HasDetailRecords(int headerId);
        Task<bool> IsDuplicateIntegrationName(string name, int? id = null);
        Task<string?> CheckDynamicQuery(int queryId);
        Task<DataTable?> GetFieldsFromQuery(string query);
        Task<IEnumerable<GetAllDetailQueryDto>> GetAllDetailQuery(int tableId);
        Task<IEnumerable<RestPushIntegrationDetailDTO?>> GetDetailByHeaderId(int headerId);
        //TaskStatus
        Task<Response> GetTaskStatusbyIntegrationIdList( Request request,int integrationId,int integrationType);
        Task<IEnumerable<RestPushIntegrationDetailDTO?>> GetHeaderWithDetailsByHeaderId(int headerId);     
        Task<Dictionary<string, int>> GetFieldTypeMapByQuery(int queryId);
    }
}

