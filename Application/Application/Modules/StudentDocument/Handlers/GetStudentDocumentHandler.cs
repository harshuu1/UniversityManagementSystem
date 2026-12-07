using MediatR;
using Interfaces;
using Application.Modules.StudentDocument.Queries;
using Entities.Models.Response;

namespace Application.Modules.StudentDocument.Handlers
{
    public class GetStudentDocumentHandler(IStudentDocument context) : IRequestHandler<GetStudentDocumentQuery, Response>
    {
        private readonly IStudentDocument _context = context;

        public async Task<Response> Handle(GetStudentDocumentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetStudentDocument(request.Request);
            return result;
        }
    }
}
