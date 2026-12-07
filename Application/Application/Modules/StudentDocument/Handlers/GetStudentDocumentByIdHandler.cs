using MediatR;
using Interfaces;
using DTOs.StudentDocument;
using Application.Modules.StudentDocument.Queries;
using Entities.Models.StudentDocument;

namespace Application.Modules.StudentDocument.Handlers
{
    public class GetStudentDocumentByIdHandler(IStudentDocument context, IFieldPermission fieldPermission) : IRequestHandler<GetStudentDocumentByIdQuery, StudentDocumentModel?>
    {
        private readonly IStudentDocument _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<StudentDocumentModel?> Handle(GetStudentDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetStudentDocumentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "StudentDocument");
            return item;
        }
    }
}
