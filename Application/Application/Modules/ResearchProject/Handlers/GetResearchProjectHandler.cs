using MediatR;
using Interfaces;
using Application.Modules.ResearchProject.Queries;
using Entities.Models.Response;

namespace Application.Modules.ResearchProject.Handlers
{
    public class GetResearchProjectHandler(IResearchProject context) : IRequestHandler<GetResearchProjectQuery, Response>
    {
        private readonly IResearchProject _context = context;

        public async Task<Response> Handle(GetResearchProjectQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetResearchProject(request.Request);
            return result;
        }
    }
}
