using DTOs.XmlIntegration;
using MediatR;

namespace Application.Modules.XMLIntegration.Commands
{
    public class XMLIntegrationCommands
    {
        // Create XML Integration Header
        public sealed record AddXmlIntegrationCommand(XmlIntegrationHeaderDTO XmlIntegrationDto) : IRequest<int>;

        // Update XML Integration Header
        public sealed record UpdateXmlIntegrationCommand(XmlIntegrationHeaderDTO XmlIntegrationDto) : IRequest<int>;

        // Create XML Integration Detail
        public sealed record CreateXmlIntegrationDetailCommand(XmlIntegrationDetailDTO XmlIntegrationDetailDto ) : IRequest<int>;

        // Delete XML Integration Header
        public sealed record DeleteXmlIntegrationCommand(int Id) : IRequest<bool>;

        // Delete XML Integration Detail by ID
        public sealed record DeleteDetailXmlIntegrationCommand(int Id) : IRequest<string>;

        // Delete XML Integration Details by HeaderConfigurationID
        public sealed record DeleteDetailByHeaderConfigurationIDCommand(int HeaderConfigurationID ) : IRequest<int>;
    }
}
