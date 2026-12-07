using DTOs.SSOConfiguration;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.SSOConfiguration;
using MediatR;

namespace Application.Modules.SSOConfiguration.Queries
{

    // Gets all SSO without pagination or filters.
    public sealed record GetAllSSOConfigurationQuery() : IRequest<List<SSOConfigurationModel>>;

    // Gets a single SSO by its unique ID.
    public sealed record GetSSOConfigurationByIdQuery(int Id) : IRequest<SSOConfigurationDto>;

    // Gets a paginated and filtered list of SSO
    public sealed record GetSSOConfigurationQuery(Request Request) : IRequest<Response>;

}