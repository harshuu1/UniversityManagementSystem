using MediatR;
using Interfaces;
using DTOs.AcademicSubject;
using Application.Modules.AcademicSubject.Queries;
using Entities.Models.AcademicSubject;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class GetAcademicSubjectByIdHandler(IAcademicSubject context, IFieldPermission fieldPermission) : IRequestHandler<GetAcademicSubjectByIdQuery, AcademicSubjectModel?>
    {
        private readonly IAcademicSubject _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AcademicSubjectModel?> Handle(GetAcademicSubjectByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAcademicSubjectById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AcademicSubject");
            return item;
        }
    }
}
