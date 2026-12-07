using DTOs.SSOConfiguration;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Modules.SSOConfiguration.Commands
{
    // Create SSO
    public sealed record CreateSSOConfigurationCommand(SSOConfigurationDto SSOConfiguration) : IRequest<int>;
    // Update SSO
    public sealed record UpdateSSOConfigurationCommand(SSOConfigurationDto SSOConfiguration) : IRequest<bool>;
    // Delete SSO
    public sealed record DeleteSSOConfigurationCommand(int Id) : IRequest<bool>;

    public sealed record ImportSSOConfigurationCommand(IFormFile MetadataFile) : IRequest<int>;
}
