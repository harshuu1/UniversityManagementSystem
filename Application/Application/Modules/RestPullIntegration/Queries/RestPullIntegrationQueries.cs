using DTOs.RestPullIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.RestPullIntegration;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Modules.RestPullIntegration.Queries;

public class RestPullIntegrationQueries
{
    // Get all RestPullIntegration headers
    public sealed record GetAllRestPullIntegrationsQuery() : IRequest<List<RestPullIntegrationHeaderModel>>;

    // Get single RestPullIntegration header by ID
    public sealed record GetRestPullIntegrationByIdQuery(int Id) : IRequest<RestPullIntegrationHeaderDto?>;

    // Get paginated/filterable list of RestPullIntegrations
    public sealed record GetRestPullIntegrationsQuery(Request Request) : IRequest<Response>;

    // Get detail table records by TableID
    public sealed record GetRestPullDetailTableQuery(int TableId)  : IRequest<IEnumerable<GetDetailTableDTO>>;

    // Get Framework Details  
    public sealed record GetRestPullIntegrationFrameworkDetailsQuery(Request Request, int? Id, int? DetailTableId = null) : IRequest<Response>;

    // Get all Request Parameters for a Header ID
    public sealed record GetRequestParametersByHeaderIdQuery(int HeaderId) : IRequest<IEnumerable<RequestParameter>>;

    // Get stored response JSON for given Integration ID
    public sealed record GetRestPullResponseQuery(int Id) : IRequest<string>;

    // Get fields by Table ID
    public sealed record GetFieldsByTableIdQuery(int TableId) : IRequest<IEnumerable<GetFieldsByTableIdDTO>>;

    // Get response fields by Table ID
    public sealed record GetRestResponseFieldsByTableIdQuery(int TableId, string? Mode, string? ParentKey) : IRequest<RestResponseFieldsResponseDto>;

    // Get TableId using HeaderId
    public sealed record GetTableIdFromHeaderQuery(int Id) : IRequest<RestPullIntegrationHeaderModel?>;

    // Validate authentication
    public sealed record ValidateAuthenticationQuery(RestPullIntegrationHeaderModel Request) : IRequest<IActionResult>;

    // Check if Integration Name already exists
    public sealed record IsIntegrationNameDuplicateQuery(string Name, int? ExcludeId = null) : IRequest<bool>;
    // Download JSON Template (Pull or Push by IntegrationId)
    public sealed record DownloadJsonTemplateQuery(int IntegrationId,bool IsPush) : IRequest<FileResult>;

    //Get Detail Data By HeaderId
    public sealed record GetDetailByIdQuery(int HeaderId) : IRequest<List<RestPullIntegrationDetailDto?>>;





}
