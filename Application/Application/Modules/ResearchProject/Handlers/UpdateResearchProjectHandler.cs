using MediatR;
using Interfaces;
using Application.Modules.ResearchProject.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ResearchProject.Handlers
{
    public class UpdateResearchProjectHandler(IResearchProject context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateResearchProjectCommand, CreationResponseModel<Int32>>
    {
        private readonly IResearchProject _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateResearchProjectCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ResearchProject", request.ResearchProject.ID.ToString()!);
            var existingForPerms = await _context.GetResearchProjectById(request.ResearchProject.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ResearchProject, existingForPerms, "ResearchProject");
            var result = await _context.UpdateResearchProject(request.ResearchProject);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ResearchProject", request.ResearchProject.ID.ToString()!, existingForPerms, request.ResearchProject);
            }
            return result!;
        }
    }
}
