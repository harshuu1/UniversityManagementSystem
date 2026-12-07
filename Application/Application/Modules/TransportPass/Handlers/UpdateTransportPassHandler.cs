using MediatR;
using Interfaces;
using Application.Modules.TransportPass.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TransportPass.Handlers
{
    public class UpdateTransportPassHandler(ITransportPass context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateTransportPassCommand, CreationResponseModel<Int32>>
    {
        private readonly ITransportPass _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTransportPassCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("TransportPass", request.TransportPass.ID.ToString()!);
            var existingForPerms = await _context.GetTransportPassById(request.TransportPass.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.TransportPass, existingForPerms, "TransportPass");
            var result = await _context.UpdateTransportPass(request.TransportPass);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("TransportPass", request.TransportPass.ID.ToString()!, existingForPerms, request.TransportPass);
            }
            return result!;
        }
    }
}
