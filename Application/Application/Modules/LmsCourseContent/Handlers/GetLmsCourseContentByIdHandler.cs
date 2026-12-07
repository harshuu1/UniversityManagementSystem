using MediatR;
using Interfaces;
using DTOs.LmsCourseContent;
using Application.Modules.LmsCourseContent.Queries;
using Entities.Models.LmsCourseContent;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class GetLmsCourseContentByIdHandler(ILmsCourseContent context, IFieldPermission fieldPermission) : IRequestHandler<GetLmsCourseContentByIdQuery, LmsCourseContentModel?>
    {
        private readonly ILmsCourseContent _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<LmsCourseContentModel?> Handle(GetLmsCourseContentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetLmsCourseContentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "LmsCourseContent");
            return item;
        }
    }
}
