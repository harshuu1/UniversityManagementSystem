using MediatR;
using Interfaces;
using Entities.Models.StudentDocument;
using Application.Modules.StudentDocument.Queries;

namespace Application.Modules.StudentDocument.Handlers
{
    public class GetAllStudentDocumentsHandler(IStudentDocument context, IFieldPermission fieldPermission) : IRequestHandler<GetAllStudentDocumentsQuery, IEnumerable<StudentDocumentModel>>
    {
        private readonly IStudentDocument _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<StudentDocumentModel>> Handle(GetAllStudentDocumentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllStudentDocument()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "StudentDocument");
            return items;
        }
    }
}
