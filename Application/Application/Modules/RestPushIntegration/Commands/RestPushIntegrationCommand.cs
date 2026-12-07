using DTOs.RestPushIntegration;
using MediatR;

namespace Application.Modules.RestPushIntegration.Commands
{
    public class RestPushIntegrationCommand
    {
        // Command to delete an integration by ID
        public sealed record DeleteIntegrationCommand(int Id) : IRequest<bool>;

        // Command to save a request parameter
        public sealed record SaveRequestParameterCommand(RequestParameterDTO Parameter) : IRequest<int>;

        // Command to delete a request parameter by ID
        public sealed record DeleteRequestParameterCommand(int Id) : IRequest<bool>;

        // Command to delete all detail configurations for a given header ID
        public sealed record DeleteDetailConfigurationByHeaderCommand(int Id) : IRequest<bool>;

        // Command to delete header and detail configurations for a given header ID
        public sealed record DeleteHeaderDetailConfigurationByHeaderIdCommand(int Id) : IRequest<bool>;

        // Command to delete a detail configuration by ID
        public sealed record DeleteDetailConfigurationCommand(int Id) : IRequest<bool>;

        // Command to create a new REST push integration
        public sealed record CreateRestPushIntegrationCommand(RestPushIntegrationDTO Integration)  : IRequest<int>;

        // Command to update an existing REST push integration
        public sealed record UpdateRestPushIntegrationCommand(RestPushIntegrationDTO Integration) : IRequest<int>;

        // Command to save a detail configuration
        public sealed record SaveDetailConfigurationCommand(RestPushIntegrationDetailDTO Detail) : IRequest<int>;
        
    }
}
