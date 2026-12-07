using MediatR;
using Interfaces;
using Application.Modules.TransportPass.Queries;
using Entities.Models.Response;

namespace Application.Modules.TransportPass.Handlers
{
    public class GetTransportPassListProfileHandler(ITransportPass context) : IRequestHandler<GetTransportPassListProfileQuery, Response>
    {
        private readonly ITransportPass _context = context;

        public async Task<Response> Handle(GetTransportPassListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTransportPass_TransportPassListProfile(request.Request);
            return result;
        }
    }
}
