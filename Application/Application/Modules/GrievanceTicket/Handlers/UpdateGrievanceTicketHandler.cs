using MediatR;
using Interfaces;
using Application.Modules.GrievanceTicket.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class UpdateGrievanceTicketHandler(IGrievanceTicket context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateGrievanceTicketCommand, CreationResponseModel<Int32>>
    {
        private readonly IGrievanceTicket _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateGrievanceTicketCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("GrievanceTicket", request.GrievanceTicket.ID.ToString()!);
            var existingForPerms = await _context.GetGrievanceTicketById(request.GrievanceTicket.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.GrievanceTicket, existingForPerms, "GrievanceTicket");
            var result = await _context.UpdateGrievanceTicket(request.GrievanceTicket);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("GrievanceTicket", request.GrievanceTicket.ID.ToString()!, existingForPerms, request.GrievanceTicket);
            }
            return result!;
        }
    }
}
