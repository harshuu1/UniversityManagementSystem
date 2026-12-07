using MediatR;
using Interfaces;
using Application.Modules.ResearchPublication.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class UpdateResearchPublicationHandler(IResearchPublication context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateResearchPublicationCommand, CreationResponseModel<Int32>>
    {
        private readonly IResearchPublication _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateResearchPublicationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ResearchPublication", request.ResearchPublication.ID.ToString()!);
            var existingForPerms = await _context.GetResearchPublicationById(request.ResearchPublication.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ResearchPublication, existingForPerms, "ResearchPublication");
            var result = await _context.UpdateResearchPublication(request.ResearchPublication);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ResearchPublication", request.ResearchPublication.ID.ToString()!, existingForPerms, request.ResearchPublication);
            }
            return result!;
        }
    }
}
