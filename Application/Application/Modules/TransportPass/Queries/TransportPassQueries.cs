using DTOs.TransportPass;
using Entities.Models.TransportPass;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.TransportPass.Queries
{
     public sealed record GetAllTransportPasssQuery() : IRequest<IEnumerable<TransportPassModel>>;
     public sealed record GetTransportPassByIdQuery(Int32 Id) : IRequest<TransportPassModel?>;
     public sealed record GetTransportPassQuery(Request Request) : IRequest<Response>;
     public sealed record GetTransportPassListProfileQuery(Request Request) : IRequest<Response>;
}
