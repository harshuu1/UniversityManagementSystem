using MediatR;
using Interfaces;
using DTOs.Curriculum;
using Application.Modules.Curriculum.Queries;
using Entities.Models.Curriculum;

namespace Application.Modules.Curriculum.Handlers
{
    public class GetCurriculumByIdHandler(ICurriculum context, IFieldPermission fieldPermission) : IRequestHandler<GetCurriculumByIdQuery, CurriculumModel?>
    {
        private readonly ICurriculum _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CurriculumModel?> Handle(GetCurriculumByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCurriculumById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "Curriculum");
            return item;
        }
    }
}
