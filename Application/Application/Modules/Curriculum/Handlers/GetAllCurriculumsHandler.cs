using MediatR;
using Interfaces;
using Entities.Models.Curriculum;
using Application.Modules.Curriculum.Queries;

namespace Application.Modules.Curriculum.Handlers
{
    public class GetAllCurriculumsHandler(ICurriculum context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCurriculumsQuery, IEnumerable<CurriculumModel>>
    {
        private readonly ICurriculum _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CurriculumModel>> Handle(GetAllCurriculumsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCurriculum()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "Curriculum");
            return items;
        }
    }
}
