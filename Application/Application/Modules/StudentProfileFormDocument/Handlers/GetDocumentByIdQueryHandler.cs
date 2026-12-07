using Interfaces;
using MediatR;
using static Application.Modules.StudentProfileFormDocument.Queries.StudentProfileFormDocumentQueries;
using DTOs.StudentProfileFormDocument;

namespace Application.Modules.StudentProfileFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IStudentProfileFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, StudentProfileFormDocumentDTO?>
    {
        private readonly IStudentProfileFormDocument _repo = repo;

        public async Task<StudentProfileFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
