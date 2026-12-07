using MediatR;
using Interfaces;
using DTOs.CurriculumSubject;
using Application.Modules.CurriculumSubject.Queries;
using Entities.Models.CurriculumSubject;

namespace Application.Modules.CurriculumSubject.Handlers
{
    public class GetCurriculumSubjectByIdHandler(ICurriculumSubject context, IFieldPermission fieldPermission) : IRequestHandler<GetCurriculumSubjectByIdQuery, CurriculumSubjectModel?>
    {
        private readonly ICurriculumSubject _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CurriculumSubjectModel?> Handle(GetCurriculumSubjectByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCurriculumSubjectById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "CurriculumSubject");
            return item;
        }
    }
}
