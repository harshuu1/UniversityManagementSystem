using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.StudentProfileFormDocument.Queries.StudentProfileFormDocumentQueries;

namespace Application.Modules.StudentProfileFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IStudentProfileFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IStudentProfileFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
