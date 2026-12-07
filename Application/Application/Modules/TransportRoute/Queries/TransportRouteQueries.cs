using DTOs.TransportRoute;
using Entities.Models.TransportRoute;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.TransportRoute.Queries
{
     public sealed record GetAllTransportRoutesQuery() : IRequest<IEnumerable<TransportRouteModel>>;
     public sealed record GetTransportRouteByIdQuery(Int32 Id) : IRequest<TransportRouteModel?>;
     public sealed record GetTransportRouteQuery(Request Request) : IRequest<Response>;
     public sealed record GetTransportRouteListProfileQuery(Request Request) : IRequest<Response>;
}
