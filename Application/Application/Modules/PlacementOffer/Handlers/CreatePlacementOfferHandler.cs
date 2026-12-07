using MediatR;
using Interfaces;
using Application.Modules.PlacementOffer.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class CreatePlacementOfferHandler(IPlacementOffer context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePlacementOfferCommand, CreationResponseModel<Int32>>
    {
        private readonly IPlacementOffer _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePlacementOfferCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PlacementOffer, "PlacementOffer");
            var result = await _context.CreatePlacementOffer(request.PlacementOffer);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PlacementOffer", result.Id.ToString()!, request.PlacementOffer.CREATEDBY);
                await _auditLog.LogCreateAsync("PlacementOffer", result.Id.ToString()!, request.PlacementOffer);
            }
            return result!;
        }
    }
}
