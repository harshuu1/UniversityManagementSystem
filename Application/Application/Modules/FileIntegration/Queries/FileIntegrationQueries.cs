using DTOs.FileIntegrations;
using Entities.Models.FileIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;
using static Entities.Models.FileIntegration.FileIntegrationHeaderModel;


namespace Application.Modules.FileIntegration.Queries
{
    // Get All 
    public sealed record GetAllHeaderConfigurationsQuery(): IRequest<IEnumerable<FileIntegrationHeaderModel>>;
    public sealed record GetIntegrationDirectionsQuery() : IRequest<IEnumerable<object>>;
    public sealed record GetAllDetailConfigurationsQuery() : IRequest<List<FileIntegrationDetailModel>>;

    // Get All (Server Side Pagination) 

    public sealed record GetHeaderConfigurationQuery(Request Request) : IRequest<Response>;
    public sealed record GetFileColumnsQuery(FileColumnsRequest Request) : IRequest<(bool IsSuccess, object Result)>;
    public sealed record GetDetailConfigurationsQuery(Request Request, int HeaderId): IRequest<object>;

    // Get By Id
    public sealed record GetHeaderConfigurationByIdQuery(int Id) : IRequest<UpdateHeaderDTO?>;
    public sealed record GetDetailConfigurationByIdQuery(int Id) : IRequest<FileIntegrationDetailModel?>;

    // Get Detail File Integration Usage By Id
    public sealed record GetDetailFileIntegrationUsageQuery(int Id): IRequest<List<Dictionary<string, object>>>;
}


