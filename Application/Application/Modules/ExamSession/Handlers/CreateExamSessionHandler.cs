using MediatR;
using Interfaces;
using Application.Modules.ExamSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamSession.Handlers
{
    public class CreateExamSessionHandler(IExamSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateExamSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateExamSessionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ExamSession, "ExamSession");
            var result = await _context.CreateExamSession(request.ExamSession);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ExamSession", result.Id.ToString()!, request.ExamSession.CREATEDBY);
                await _auditLog.LogCreateAsync("ExamSession", result.Id.ToString()!, request.ExamSession);
            }
            return result!;
        }
    }
}
