using MediatR;
using Interfaces;
using Application.Modules.AdmissionApplication.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class UpdateAdmissionApplicationHandler(IAdmissionApplication context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAdmissionApplicationCommand, CreationResponseModel<Int32>>
    {
        private readonly IAdmissionApplication _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAdmissionApplicationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AdmissionApplication", request.AdmissionApplication.ID.ToString()!);
            var existingForPerms = await _context.GetAdmissionApplicationById(request.AdmissionApplication.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AdmissionApplication, existingForPerms, "AdmissionApplication");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.AdmissionApplication, "CompositeMeritScore", "ROUND(EntranceScore + QualifyingPercent * 0.25, 2)", 2);
            var result = await _context.UpdateAdmissionApplication(request.AdmissionApplication);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AdmissionApplication", request.AdmissionApplication.ID.ToString()!, existingForPerms, request.AdmissionApplication);
            }
            return result!;
        }
    }
}
