using MediatR;
using Interfaces;
using Application.Modules.ExamRegistration.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class UpdateExamRegistrationHandler(IExamRegistration context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateExamRegistrationCommand, CreationResponseModel<Int32>>
    {
        private readonly IExamRegistration _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateExamRegistrationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ExamRegistration", request.ExamRegistration.ID.ToString()!);
            var existingForPerms = await _context.GetExamRegistrationById(request.ExamRegistration.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ExamRegistration, existingForPerms, "ExamRegistration");
            var result = await _context.UpdateExamRegistration(request.ExamRegistration);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ExamRegistration", request.ExamRegistration.ID.ToString()!, existingForPerms, request.ExamRegistration);
            }
            return result!;
        }
    }
}
