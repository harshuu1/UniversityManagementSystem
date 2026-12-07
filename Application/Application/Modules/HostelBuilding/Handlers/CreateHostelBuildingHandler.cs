using MediatR;
using Interfaces;
using Application.Modules.HostelBuilding.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HostelBuilding.Handlers
{
    public class CreateHostelBuildingHandler(IHostelBuilding context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHostelBuildingCommand, CreationResponseModel<Int32>>
    {
        private readonly IHostelBuilding _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHostelBuildingCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HostelBuilding, "HostelBuilding");
            var result = await _context.CreateHostelBuilding(request.HostelBuilding);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HostelBuilding", result.Id.ToString()!, request.HostelBuilding.CREATEDBY);
                await _auditLog.LogCreateAsync("HostelBuilding", result.Id.ToString()!, request.HostelBuilding);
            }
            return result!;
        }
    }
}
