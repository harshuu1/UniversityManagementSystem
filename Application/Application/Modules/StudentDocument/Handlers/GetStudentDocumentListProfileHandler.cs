using MediatR;
using Interfaces;
using Application.Modules.StudentDocument.Queries;
using Entities.Models.Response;

namespace Application.Modules.StudentDocument.Handlers
{
    public class GetStudentDocumentListProfileHandler(IStudentDocument context) : IRequestHandler<GetStudentDocumentListProfileQuery, Response>
    {
        private readonly IStudentDocument _context = context;

        public async Task<Response> Handle(GetStudentDocumentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetStudentDocument_StudentDocumentListProfile(request.Request);
            return result;
        }
    }
}
