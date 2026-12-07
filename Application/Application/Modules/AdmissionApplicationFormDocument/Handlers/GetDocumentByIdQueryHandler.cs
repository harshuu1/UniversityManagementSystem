using Interfaces;
using MediatR;
using static Application.Modules.AdmissionApplicationFormDocument.Queries.AdmissionApplicationFormDocumentQueries;
using DTOs.AdmissionApplicationFormDocument;

namespace Application.Modules.AdmissionApplicationFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IAdmissionApplicationFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, AdmissionApplicationFormDocumentDTO?>
    {
        private readonly IAdmissionApplicationFormDocument _repo = repo;

        public async Task<AdmissionApplicationFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
