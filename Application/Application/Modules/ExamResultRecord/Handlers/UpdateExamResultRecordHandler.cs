using MediatR;
using Interfaces;
using Application.Modules.ExamResultRecord.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class UpdateExamResultRecordHandler(IExamResultRecord context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateExamResultRecordCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamResultRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamResultRecordCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ExamResultRecord", request.ExamResultRecord.ID.ToString()!);
            var existingForPerms = await _context.GetExamResultRecordById(request.ExamResultRecord.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ExamResultRecord, existingForPerms, "ExamResultRecord");
            var result = await _context.UpdateExamResultRecord(request.ExamResultRecord);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ExamResultRecord", request.ExamResultRecord.ID.ToString()!, existingForPerms, request.ExamResultRecord);
            }
            return result!;
        }
    }
}
