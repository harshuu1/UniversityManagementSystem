using MediatR;
using Interfaces;
using Application.Modules.TransportPass.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TransportPass.Handlers
{
    public class CreateTransportPassHandler(ITransportPass context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateTransportPassCommand, CreationResponseModel<Int32>>
    {
        private readonly ITransportPass _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateTransportPassCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.TransportPass, "TransportPass");
            var result = await _context.CreateTransportPass(request.TransportPass);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "TransportPass", result.Id.ToString()!, request.TransportPass.CREATEDBY);
                await _auditLog.LogCreateAsync("TransportPass", result.Id.ToString()!, request.TransportPass);
            }
            return result!;
        }
    }
}
