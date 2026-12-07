using MediatR;
using DTOs.Integration;

namespace Application.Modules.Integration.Commands
{
    public sealed record CreateIntegrationCommand(IntegrationDTO Integration) : IRequest<int>;
    public sealed record UpdateIntegrationCommand(int id,IntegrationDTO Integration) : IRequest<int>;
}