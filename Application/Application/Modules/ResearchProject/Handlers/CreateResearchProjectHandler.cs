using MediatR;
using Interfaces;
using Application.Modules.ResearchProject.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ResearchProject.Handlers
{
    public class CreateResearchProjectHandler(IResearchProject context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateResearchProjectCommand, CreationResponseModel<Int32>>
    {
        private readonly IResearchProject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateResearchProjectCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ResearchProject, "ResearchProject");
            var result = await _context.CreateResearchProject(request.ResearchProject);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ResearchProject", result.Id.ToString()!, request.ResearchProject.CREATEDBY);
                await _auditLog.LogCreateAsync("ResearchProject", result.Id.ToString()!, request.ResearchProject);
            }
            return result!;
        }
    }
}
