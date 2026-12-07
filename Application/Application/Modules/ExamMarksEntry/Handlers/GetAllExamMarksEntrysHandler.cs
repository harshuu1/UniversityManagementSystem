using MediatR;
using Interfaces;
using Entities.Models.ExamMarksEntry;
using Application.Modules.ExamMarksEntry.Queries;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class GetAllExamMarksEntrysHandler(IExamMarksEntry context, IFieldPermission fieldPermission) : IRequestHandler<GetAllExamMarksEntrysQuery, IEnumerable<ExamMarksEntryModel>>
    {
        private readonly IExamMarksEntry _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ExamMarksEntryModel>> Handle(GetAllExamMarksEntrysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllExamMarksEntry()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ExamMarksEntry");
            return items;
        }
    }
}
