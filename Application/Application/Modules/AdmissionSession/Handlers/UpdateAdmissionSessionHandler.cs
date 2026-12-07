using MediatR;
using Interfaces;
using Application.Modules.AdmissionSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class UpdateAdmissionSessionHandler(IAdmissionSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAdmissionSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly IAdmissionSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAdmissionSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AdmissionSession", request.AdmissionSession.ID.ToString()!);
            var existingForPerms = await _context.GetAdmissionSessionById(request.AdmissionSession.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AdmissionSession, existingForPerms, "AdmissionSession");
            var result = await _context.UpdateAdmissionSession(request.AdmissionSession);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AdmissionSession", request.AdmissionSession.ID.ToString()!, existingForPerms, request.AdmissionSession);
            }
            return result!;
        }
    }
}
