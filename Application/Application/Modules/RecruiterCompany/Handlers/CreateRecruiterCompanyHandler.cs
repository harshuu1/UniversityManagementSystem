using MediatR;
using Interfaces;
using Application.Modules.RecruiterCompany.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RecruiterCompany.Handlers
{
    public class CreateRecruiterCompanyHandler(IRecruiterCompany context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateRecruiterCompanyCommand, CreationResponseModel<Int32>>
    {
        private readonly IRecruiterCompany _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateRecruiterCompanyCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.RecruiterCompany, "RecruiterCompany");
            var result = await _context.CreateRecruiterCompany(request.RecruiterCompany);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "RecruiterCompany", result.Id.ToString()!, request.RecruiterCompany.CREATEDBY);
                await _auditLog.LogCreateAsync("RecruiterCompany", result.Id.ToString()!, request.RecruiterCompany);
            }
            return result!;
        }
    }
}
