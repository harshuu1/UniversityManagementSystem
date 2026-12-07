using DTOs.EmailTemplate;
using DTOs.RestPushIntegration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.RestPushIntegration;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Application.Modules.RestPushIntegration.Queries
{
    public class RestPushIntegrationQuery
    {
        // Query to get all integrations with filter/paging request
        public sealed record GetIntegrations(Request Request) : IRequest<Response>;

        // Query to get a single integration by its ID
        public sealed record GetIntegrationByIdQuery(int Id) : IRequest<RestPushIntegrationDTO?>;

        // Query to get request parameters by header ID
        public sealed record GetRequestParametersByHeaderIdQuery(int HeaderId) : IRequest<List<RequestParameterDTO>>;

        // Query to get table ID details from header ID
        public sealed record GetTableIdFromHeaderQuery(int Id) : IRequest<GetTableIdFromHeaderDTO?>;

        // Query to get all fields by table ID
        public sealed record GetFieldsByTableIdQuery(int TableId) : IRequest<List<GetFieldsByTableIdDTO>>;

        // Query to get JSON keys for a given header ID
        public sealed record GetJsonKeysByHeaderIdQuery(int HeaderId, string? Mode, string? ParentKey) : IRequest<List<string>>;


        // Query to get detail table fields by table ID
        public sealed record GetDetailTableQuery(int TableId) : IRequest<List<GetDetailTableDTO>>;

        // Query to get detail configuration using filters with header ID
        public sealed record GetDetailConfigurationQuery(Request Request, int? HeaderId, int? DetailTableId = null, int? detailQueryId = null) : IRequest<Response>;

        // Query to get predefined queries by query type name
        public sealed record GetByQueryTypeNameQuery() : IRequest<List<PredefinedQueryDto>>;

        // Query to get fields from a predefined query by query ID
        public sealed record GetFieldsFromQuery(int QueryId, bool IsEmailTemplate = false) : IRequest<IActionResult>;

        // Query to get Detail PredefinedQuery by Parant Query ID
        public sealed record GetDetailQuery(int QueryId) : IRequest<IActionResult>;

        // Query to get Detail Configuration(Control Mapping) by Header ID
        public sealed record GetDetailByHeaderIdQuery(int HeaderId) : IRequest<List<RestPushIntegrationDetailDTO?>>;

        // Query to get Header and Detail Configuration(Control Mapping) by Header ID
        public sealed record GetHeaderWithDetailsByHeaderIdQuery(int HeaderId) : IRequest<List<RestPushIntegrationDetailDTO?>>;

        //Task Status
        public sealed record GetTaskStatusPagedQuery(Request Request,int IntegrationId,int IntegrationType  ) : IRequest<Response>;

    }
}
