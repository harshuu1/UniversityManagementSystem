using MediatR;
using Interfaces;
using Entities.Models.ExamResultRecord;
using Application.Modules.ExamResultRecord.Queries;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class GetAllExamResultRecordsHandler(IExamResultRecord context, IFieldPermission fieldPermission) : IRequestHandler<GetAllExamResultRecordsQuery, IEnumerable<ExamResultRecordModel>>
    {
        private readonly IExamResultRecord _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ExamResultRecordModel>> Handle(GetAllExamResultRecordsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllExamResultRecord()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ExamResultRecord");
            return items;
        }
    }
}
