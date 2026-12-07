using MediatR;
using Interfaces;
using Entities.Models.LmsCourseContent;
using Application.Modules.LmsCourseContent.Queries;

namespace Application.Modules.LmsCourseContent.Handlers
{
    public class GetAllLmsCourseContentsHandler(ILmsCourseContent context, IFieldPermission fieldPermission) : IRequestHandler<GetAllLmsCourseContentsQuery, IEnumerable<LmsCourseContentModel>>
    {
        private readonly ILmsCourseContent _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<LmsCourseContentModel>> Handle(GetAllLmsCourseContentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllLmsCourseContent()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "LmsCourseContent");
            return items;
        }
    }
}
