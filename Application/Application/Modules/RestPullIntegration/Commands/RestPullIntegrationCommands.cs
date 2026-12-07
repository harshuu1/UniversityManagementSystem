using DTOs.RestPullIntegration;
using Entities.Models.RestPullIntegration;
using MediatR;

namespace Application.Modules.RestPullIntegration.Commands
{
    public class RestPullIntegrationCommands
    {

        // Create RestPullIntegration Header
        public sealed record CreateRestPullIntegrationCommand(RestPullIntegrationHeaderDto Integration) : IRequest<int>;

        // Update RestPullIntegration Header
        public sealed record UpdateRestPullIntegrationCommand(RestPullIntegrationHeaderDto Integration) : IRequest<int>;

        // Delete RestPullIntegration by ID
        public sealed record DeleteRestPullIntegrationCommand(int Id) : IRequest<bool>;

        // Create RestPullIntegration Detail
        public sealed record SaveRestPullIntegrationDetailCommand(RestPullIntegrationDetailDto Detail) : IRequest<int>;

        //  Delete Framework Detail by Detail ID
        public sealed record DeleteRestPullIntegrationFrameworkDetailCommand(int Id) : IRequest<bool>;

        // Delete all Framework Detail records for a given Header ID
        public sealed record DeleteRestPullIntegrationFrameworkDetailByHeaderIdCommand(int Id) : IRequest<bool>;

        // Create Request Parameter
        public sealed record SaveRestPullRequestParameterCommand(RequestParameterDto Parameter) : IRequest<int>;

        // Delete all Request Parameters for a given Header ID
        public sealed record DeleteRequestParametersByHeaderIdCommand(int HeaderId) : IRequest<bool>;

       

    }
}
