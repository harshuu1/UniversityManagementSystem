using MediatR;
using Interfaces;
using Application.Modules.TransportRoute.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TransportRoute.Handlers
{
    public class CreateTransportRouteHandler(ITransportRoute context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateTransportRouteCommand, CreationResponseModel<Int32>>
    {
        private readonly ITransportRoute _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateTransportRouteCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.TransportRoute, "TransportRoute");
            var result = await _context.CreateTransportRoute(request.TransportRoute);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "TransportRoute", result.Id.ToString()!, request.TransportRoute.CREATEDBY);
                await _auditLog.LogCreateAsync("TransportRoute", result.Id.ToString()!, request.TransportRoute);
            }
            return result!;
        }
    }
}
