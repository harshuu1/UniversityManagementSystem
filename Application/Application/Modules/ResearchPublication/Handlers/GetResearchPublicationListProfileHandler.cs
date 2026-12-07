using MediatR;
using Interfaces;
using Application.Modules.ResearchPublication.Queries;
using Entities.Models.Response;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class GetResearchPublicationListProfileHandler(IResearchPublication context) : IRequestHandler<GetResearchPublicationListProfileQuery, Response>
    {
        private readonly IResearchPublication _context = context;

        public async Task<Response> Handle(GetResearchPublicationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetResearchPublication_ResearchPublicationListProfile(request.Request);
            return result;
        }
    }
}
