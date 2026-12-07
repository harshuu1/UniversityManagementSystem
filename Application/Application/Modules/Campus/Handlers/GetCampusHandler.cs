using MediatR;
using Interfaces;
using Application.Modules.Campus.Queries;
using Entities.Models.Response;

namespace Application.Modules.Campus.Handlers
{
    public class GetCampusHandler(ICampus context) : IRequestHandler<GetCampusQuery, Response>
    {
        private readonly ICampus _context = context;

        public async Task<Response> Handle(GetCampusQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCampus(request.Request);
            return result;
        }
    }
}
