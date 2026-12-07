using MediatR;
using Interfaces;
using Application.Modules.TransportRoute.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TransportRoute.Handlers
{
    public class UpdateTransportRouteHandler(ITransportRoute context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateTransportRouteCommand, CreationResponseModel<Int32>>
    {
        private readonly ITransportRoute _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTransportRouteCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("TransportRoute", request.TransportRoute.ID.ToString()!);
            var existingForPerms = await _context.GetTransportRouteById(request.TransportRoute.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.TransportRoute, existingForPerms, "TransportRoute");
            var result = await _context.UpdateTransportRoute(request.TransportRoute);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("TransportRoute", request.TransportRoute.ID.ToString()!, existingForPerms, request.TransportRoute);
            }
            return result!;
        }
    }
}
