using MediatR;
using Interfaces;
using Application.Modules.TransportRoute.Queries;
using Entities.Models.Response;

namespace Application.Modules.TransportRoute.Handlers
{
    public class GetTransportRouteHandler(ITransportRoute context) : IRequestHandler<GetTransportRouteQuery, Response>
    {
        private readonly ITransportRoute _context = context;

        public async Task<Response> Handle(GetTransportRouteQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTransportRoute(request.Request);
            return result;
        }
    }
}
