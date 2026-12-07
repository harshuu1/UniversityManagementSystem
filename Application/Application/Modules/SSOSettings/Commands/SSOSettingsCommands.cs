
using DTOs.SSOSettings;
using MediatR;

namespace Application.Modules.SSOSettings.Commands
{
    public class SSOSettingsCommands
    {
        public sealed record CreateSSOSettingsCommand(SSOSettingsDto Dto) : IRequest<int>;
        public sealed record UpdateSSOSettingsCommand(SSOSettingsDto Dto) : IRequest<bool>;

    }
}
