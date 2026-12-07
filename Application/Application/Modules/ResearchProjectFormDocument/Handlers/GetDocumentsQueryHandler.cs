using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.ResearchProjectFormDocument.Queries.ResearchProjectFormDocumentQueries;

namespace Application.Modules.ResearchProjectFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IResearchProjectFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IResearchProjectFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
