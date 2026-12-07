using MediatR;
using Interfaces;
using Application.Modules.GrievanceTicket.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class CreateGrievanceTicketHandler(IGrievanceTicket context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateGrievanceTicketCommand, CreationResponseModel<Int32>>
    {
        private readonly IGrievanceTicket _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateGrievanceTicketCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.GrievanceTicket, "GrievanceTicket");
            var result = await _context.CreateGrievanceTicket(request.GrievanceTicket);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "GrievanceTicket", result.Id.ToString()!, request.GrievanceTicket.CREATEDBY);
                await _auditLog.LogCreateAsync("GrievanceTicket", result.Id.ToString()!, request.GrievanceTicket);
            }
            return result!;
        }
    }
}
