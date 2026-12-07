using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.IqacEvidenceFormDocument.Queries.IqacEvidenceFormDocumentQueries;

namespace Application.Modules.IqacEvidenceFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IIqacEvidenceFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IIqacEvidenceFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
