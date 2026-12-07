using Entities.Models.TransportRoute;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.TransportRoute.CardView;

namespace Application.Modules.TransportRoute.Commands
{
     public sealed record CreateTransportRouteCommand(TransportRouteModel TransportRoute) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTransportRouteCommand(TransportRouteModel TransportRoute) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteTransportRouteCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateTransportRouteFormCommand(TransportRouteCardViewProfileDTO transportroute) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTransportRouteFormCommand(TransportRouteCardViewProfileDTO transportroute) : IRequest<CreationResponseModel<Int32>>;
}
