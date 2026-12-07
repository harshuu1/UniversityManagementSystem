using MediatR;
using Interfaces;
using Application.Modules.University.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.University.Handlers
{
    public class CreateUniversityHandler(IUniversity context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateUniversityCommand, CreationResponseModel<Int32>>
    {
        private readonly IUniversity _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateUniversityCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.University, "University");
            var result = await _context.CreateUniversity(request.University);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "University", result.Id.ToString()!, request.University.CREATEDBY);
                await _auditLog.LogCreateAsync("University", result.Id.ToString()!, request.University);
            }
            return result!;
        }
    }
}
