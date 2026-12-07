using MediatR;
using Interfaces;
using Application.Modules.ScholarshipAward.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ScholarshipAward.Handlers
{
    public class CreateScholarshipAwardHandler(IScholarshipAward context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateScholarshipAwardCommand, CreationResponseModel<Int32>>
    {
        private readonly IScholarshipAward _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateScholarshipAwardCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ScholarshipAward, "ScholarshipAward");
            var result = await _context.CreateScholarshipAward(request.ScholarshipAward);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ScholarshipAward", result.Id.ToString()!, request.ScholarshipAward.CREATEDBY);
                await _auditLog.LogCreateAsync("ScholarshipAward", result.Id.ToString()!, request.ScholarshipAward);
            }
            return result!;
        }
    }
}
