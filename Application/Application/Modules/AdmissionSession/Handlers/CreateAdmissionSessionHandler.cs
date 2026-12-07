using MediatR;
using Interfaces;
using Application.Modules.AdmissionSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AdmissionSession.Handlers
{
    public class CreateAdmissionSessionHandler(IAdmissionSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAdmissionSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly IAdmissionSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAdmissionSessionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AdmissionSession, "AdmissionSession");
            var result = await _context.CreateAdmissionSession(request.AdmissionSession);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AdmissionSession", result.Id.ToString()!, request.AdmissionSession.CREATEDBY);
                await _auditLog.LogCreateAsync("AdmissionSession", result.Id.ToString()!, request.AdmissionSession);
            }
            return result!;
        }
    }
}
