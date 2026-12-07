using Interfaces;
using MediatR;
using static Application.Modules.ResearchProjectFormDocument.Queries.ResearchProjectFormDocumentQueries;
using DTOs.ResearchProjectFormDocument;

namespace Application.Modules.ResearchProjectFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IResearchProjectFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, ResearchProjectFormDocumentDTO?>
    {
        private readonly IResearchProjectFormDocument _repo = repo;

        public async Task<ResearchProjectFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
