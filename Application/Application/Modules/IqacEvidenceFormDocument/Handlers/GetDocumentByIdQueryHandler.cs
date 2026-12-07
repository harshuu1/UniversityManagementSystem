using Interfaces;
using MediatR;
using static Application.Modules.IqacEvidenceFormDocument.Queries.IqacEvidenceFormDocumentQueries;
using DTOs.IqacEvidenceFormDocument;

namespace Application.Modules.IqacEvidenceFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IIqacEvidenceFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, IqacEvidenceFormDocumentDTO?>
    {
        private readonly IIqacEvidenceFormDocument _repo = repo;

        public async Task<IqacEvidenceFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
