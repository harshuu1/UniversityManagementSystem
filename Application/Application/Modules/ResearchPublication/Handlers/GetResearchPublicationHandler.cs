using MediatR;
using Interfaces;
using Application.Modules.ResearchPublication.Queries;
using Entities.Models.Response;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class GetResearchPublicationHandler(IResearchPublication context) : IRequestHandler<GetResearchPublicationQuery, Response>
    {
        private readonly IResearchPublication _context = context;

        public async Task<Response> Handle(GetResearchPublicationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetResearchPublication(request.Request);
            return result;
        }
    }
}
