using MediatR;
using Interfaces;
using Application.Modules.AdmissionApplication.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AdmissionApplication.Handlers
{
    public class CreateAdmissionApplicationHandler(IAdmissionApplication context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAdmissionApplicationCommand, CreationResponseModel<Int32>>
    {
        private readonly IAdmissionApplication _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAdmissionApplicationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AdmissionApplication, "AdmissionApplication");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.AdmissionApplication, "CompositeMeritScore", "ROUND(EntranceScore + QualifyingPercent * 0.25, 2)", 2);
            var result = await _context.CreateAdmissionApplication(request.AdmissionApplication);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AdmissionApplication", result.Id.ToString()!, request.AdmissionApplication.CREATEDBY);
                await _auditLog.LogCreateAsync("AdmissionApplication", result.Id.ToString()!, request.AdmissionApplication);
            }
            return result!;
        }
    }
}
