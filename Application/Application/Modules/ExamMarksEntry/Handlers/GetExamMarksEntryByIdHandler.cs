using MediatR;
using Interfaces;
using DTOs.ExamMarksEntry;
using Application.Modules.ExamMarksEntry.Queries;
using Entities.Models.ExamMarksEntry;

namespace Application.Modules.ExamMarksEntry.Handlers
{
    public class GetExamMarksEntryByIdHandler(IExamMarksEntry context, IFieldPermission fieldPermission) : IRequestHandler<GetExamMarksEntryByIdQuery, ExamMarksEntryModel?>
    {
        private readonly IExamMarksEntry _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ExamMarksEntryModel?> Handle(GetExamMarksEntryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetExamMarksEntryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ExamMarksEntry");
            return item;
        }
    }
}
