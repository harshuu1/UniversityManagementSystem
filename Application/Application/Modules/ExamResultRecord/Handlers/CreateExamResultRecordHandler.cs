using MediatR;
using Interfaces;
using Application.Modules.ExamResultRecord.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamResultRecord.Handlers
{
    public class CreateExamResultRecordHandler(IExamResultRecord context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateExamResultRecordCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamResultRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateExamResultRecordCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ExamResultRecord, "ExamResultRecord");
            var result = await _context.CreateExamResultRecord(request.ExamResultRecord);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ExamResultRecord", result.Id.ToString()!, request.ExamResultRecord.CREATEDBY);
                await _auditLog.LogCreateAsync("ExamResultRecord", result.Id.ToString()!, request.ExamResultRecord);
            }
            return result!;
        }
    }
}
