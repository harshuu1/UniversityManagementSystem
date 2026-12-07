using DTOs.RestPullIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.RestPullIntegration;

namespace Interfaces
{
    public interface IRestPullIntegration
    {
        Task<IEnumerable<RestPullIntegrationHeaderModel>> GetAllIntegrations();
        Task<RestPullIntegrationHeaderDto?> GetIntegrationById(int id);
        Task<int> CreateIntegration(RestPullIntegrationHeaderModel integration);
        Task<int> UpdateIntegration(int id, RestPullIntegrationHeaderModel integration);
        Task<bool> DeleteIntegration(int id);

        // Filtered Integrations
        Task<Response> GetPagedListAsyncHeader(Request request);
        //Task<IEnumerable<RestPullIntegrationHeaderModel>> GetRestPullResponse(int Id);

        Task<string?> GetRestPullResponse(int id);
        Task<IEnumerable<GetFieldsByTableIdDTO>> GetFieldsByTableIdAsync(int tableId);
        //Task<IEnumerable<RestPullIntegrationDetailModel>> GetRestResponseFieldsByTableIdAsync(int tableId);
        Task<string?> GetRawRestResponseByTableIdAsync(int headerId);

        Task<int> Create(RestPullIntegrationDetailModel response);
        Task<IEnumerable<GetDetailTableDTO>> GetDetailTable(int tableId);
        //Task<Response> GetRestPullIntegrationFrameworkDetails(Request request);
        Task<Response> GetPagedListAsyncDetail(Request request, int? headerId, int? detailTableId);
        Task<bool> DeleteRestPullIntegrationFrameworkDetail(int id);
        Task<bool> DeleteRestPullIntegrationFrameworkDetailByHeaderId(int headerId);

        //Task<bool> SaveRequestParametersBatch(List<RequestParameter> parameters);

        Task<int> SaveRequestParameter(RequestParameter parameter);

        Task<IEnumerable<RequestParameter>> GetRequestParametersByHeaderId(int headerId);
        Task<bool> DeleteRequestParametersByHeaderId(int headerId);

        // Table mapping
        //Task<IEnumerable<RestPullIntegrationHeaderModel>> GetTableIdFromHeader(int id);

        // Authentication Validation
        Task<AuthenticationValidationResponse> ValidateAuthentication(RestPullIntegrationHeaderModel request, List<RequestParameter>? parameters = null);

        Task<AuthenticationValidationResponse> ValidateApiBasedOnMode(RestPullIntegrationHeaderModel header, List<RequestParameter>? parameters = null);


        //Task<Response> GetRequestParametersByHeaderId(int headerId);
        //Task<IEnumerable<RestPullIntegrationHeaderModel>> GetTableIdFromHeader(int Id);

        Task<RestPullIntegrationHeaderModel?> GetTableIdFromHeaderAsync(int Id);

        //Task<AuthenticationValidationResponse> ValidateAuthentication(RestPullIntegrationHeaderModel request);

        //commented code related deletion popup

        //Task<RelatedRestPullDataDto> GetRestPullRelatedDataAsync(int headerId);

        Task<bool> HasDetailRecords(int headerId);

        //Download json file
        Task<(string? JsonContent, string? FileName)>GetJsonTemplateByIntegrationId(int integrationId, bool isPush);


        Task<IEnumerable<RestPullIntegrationDetailDto?>> GetDetailById(int headerId);






    }
}

