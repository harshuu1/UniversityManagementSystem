using MediatR;
using Interfaces;
using Application.Modules.ResearchProject.Queries;
using Entities.Models.Response;

namespace Application.Modules.ResearchProject.Handlers
{
    public class GetResearchProjectListProfileHandler(IResearchProject context) : IRequestHandler<GetResearchProjectListProfileQuery, Response>
    {
        private readonly IResearchProject _context = context;

        public async Task<Response> Handle(GetResearchProjectListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetResearchProject_ResearchProjectListProfile(request.Request);
            return result;
        }
    }
}
