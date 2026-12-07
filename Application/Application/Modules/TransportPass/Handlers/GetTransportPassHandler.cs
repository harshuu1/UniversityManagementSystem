using MediatR;
using Interfaces;
using Application.Modules.TransportPass.Queries;
using Entities.Models.Response;

namespace Application.Modules.TransportPass.Handlers
{
    public class GetTransportPassHandler(ITransportPass context) : IRequestHandler<GetTransportPassQuery, Response>
    {
        private readonly ITransportPass _context = context;

        public async Task<Response> Handle(GetTransportPassQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTransportPass(request.Request);
            return result;
        }
    }
}
