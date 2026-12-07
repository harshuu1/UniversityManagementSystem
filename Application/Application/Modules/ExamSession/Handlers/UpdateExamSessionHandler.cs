using MediatR;
using Interfaces;
using Application.Modules.ExamSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamSession.Handlers
{
    public class UpdateExamSessionHandler(IExamSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateExamSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ExamSession", request.ExamSession.ID.ToString()!);
            var existingForPerms = await _context.GetExamSessionById(request.ExamSession.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ExamSession, existingForPerms, "ExamSession");
            var result = await _context.UpdateExamSession(request.ExamSession);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ExamSession", request.ExamSession.ID.ToString()!, existingForPerms, request.ExamSession);
            }
            return result!;
        }
    }
}
