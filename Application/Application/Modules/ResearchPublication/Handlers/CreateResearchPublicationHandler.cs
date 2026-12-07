using MediatR;
using Interfaces;
using Application.Modules.ResearchPublication.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class CreateResearchPublicationHandler(IResearchPublication context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateResearchPublicationCommand, CreationResponseModel<Int32>>
    {
        private readonly IResearchPublication _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateResearchPublicationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ResearchPublication, "ResearchPublication");
            var result = await _context.CreateResearchPublication(request.ResearchPublication);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ResearchPublication", result.Id.ToString()!, request.ResearchPublication.CREATEDBY);
                await _auditLog.LogCreateAsync("ResearchPublication", result.Id.ToString()!, request.ResearchPublication);
            }
            return result!;
        }
    }
}
