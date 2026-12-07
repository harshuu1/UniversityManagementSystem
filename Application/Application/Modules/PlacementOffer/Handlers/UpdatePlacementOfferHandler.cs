using MediatR;
using Interfaces;
using Application.Modules.PlacementOffer.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PlacementOffer.Handlers
{
    public class UpdatePlacementOfferHandler(IPlacementOffer context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePlacementOfferCommand, CreationResponseModel<Int32>>
    {
        private readonly IPlacementOffer _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePlacementOfferCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PlacementOffer", request.PlacementOffer.ID.ToString()!);
            var existingForPerms = await _context.GetPlacementOfferById(request.PlacementOffer.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PlacementOffer, existingForPerms, "PlacementOffer");
            var result = await _context.UpdatePlacementOffer(request.PlacementOffer);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PlacementOffer", request.PlacementOffer.ID.ToString()!, existingForPerms, request.PlacementOffer);
            }
            return result!;
        }
    }
}
