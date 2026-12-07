using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.AdmissionApplicationFormDocument.Queries.AdmissionApplicationFormDocumentQueries;

namespace Application.Modules.AdmissionApplicationFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IAdmissionApplicationFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IAdmissionApplicationFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
