using MediatR;
using Interfaces;
using Entities.Models.AcademicSubject;
using Application.Modules.AcademicSubject.Queries;

namespace Application.Modules.AcademicSubject.Handlers
{
    public class GetAllAcademicSubjectsHandler(IAcademicSubject context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAcademicSubjectsQuery, IEnumerable<AcademicSubjectModel>>
    {
        private readonly IAcademicSubject _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AcademicSubjectModel>> Handle(GetAllAcademicSubjectsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAcademicSubject()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AcademicSubject");
            return items;
        }
    }
}
