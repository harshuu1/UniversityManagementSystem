using MediatR;
using Interfaces;
using DTOs.ExamResultRecord;
using Application.Modules.ExamResultRecord.Queries;
using Entities.Models.ExamResultRecord;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class GetExamResultRecordByIdHandler(IExamResultRecord context, IFieldPermission fieldPermission) : IRequestHandler<GetExamResultRecordByIdQuery, ExamResultRecordModel?>
    {
        private readonly IExamResultRecord _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ExamResultRecordModel?> Handle(GetExamResultRecordByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetExamResultRecordById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ExamResultRecord");
            return item;
        }
    }
}
