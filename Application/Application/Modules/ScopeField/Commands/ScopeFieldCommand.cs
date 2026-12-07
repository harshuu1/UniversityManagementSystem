
using DTOs.ScopeFields;
using MediatR;

namespace Application.Modules.ScopeField.Commands
{
    public class ScopeFieldCommand
    {
        public sealed record SaveScopeCommand(List<ScopeFieldSaveDTO> Scopes) : IRequest<bool>;

    }
}
