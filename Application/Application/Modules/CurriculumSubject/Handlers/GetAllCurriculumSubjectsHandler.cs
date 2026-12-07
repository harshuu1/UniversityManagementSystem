using MediatR;
using Interfaces;
using Entities.Models.CurriculumSubject;
using Application.Modules.CurriculumSubject.Queries;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class GetAllCurriculumSubjectsHandler(ICurriculumSubject context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCurriculumSubjectsQuery, IEnumerable<CurriculumSubjectModel>>
    {
        private readonly ICurriculumSubject _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CurriculumSubjectModel>> Handle(GetAllCurriculumSubjectsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCurriculumSubject()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "CurriculumSubject");
            return items;
        }
    }
}
