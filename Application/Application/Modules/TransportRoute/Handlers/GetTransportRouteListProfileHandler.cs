using MediatR;
using Interfaces;
using Application.Modules.TransportRoute.Queries;
using Entities.Models.Response;

namespace Application.Modules.TransportRoute.Handlers
{
    public class GetTransportRouteListProfileHandler(ITransportRoute context) : IRequestHandler<GetTransportRouteListProfileQuery, Response>
    {
        private readonly ITransportRoute _context = context;

        public async Task<Response> Handle(GetTransportRouteListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTransportRoute_TransportRouteListProfile(request.Request);
            return result;
        }
    }
}
