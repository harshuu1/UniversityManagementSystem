using MediatR;
using Interfaces;
using Application.Modules.ScholarshipScheme.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class CreateScholarshipSchemeHandler(IScholarshipScheme context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateScholarshipSchemeCommand, CreationResponseModel<Int32>>
    {
        private readonly IScholarshipScheme _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateScholarshipSchemeCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ScholarshipScheme, "ScholarshipScheme");
            var result = await _context.CreateScholarshipScheme(request.ScholarshipScheme);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ScholarshipScheme", result.Id.ToString()!, request.ScholarshipScheme.CREATEDBY);
                await _auditLog.LogCreateAsync("ScholarshipScheme", result.Id.ToString()!, request.ScholarshipScheme);
            }
            return result!;
        }
    }
}
