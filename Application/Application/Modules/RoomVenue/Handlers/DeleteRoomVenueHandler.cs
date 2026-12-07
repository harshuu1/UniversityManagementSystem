using MediatR;
using Interfaces;
using Application.Modules.RoomVenue.Commands;

namespace Application.Modules.RoomVenue.Handlers
{
    public class DeleteRoomVenueHandler(IRoomVenue context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteRoomVenueCommand, bool>
    {
        private readonly IRoomVenue _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteRoomVenueCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("RoomVenue", request.Id.ToString()!);
            var existingForAudit = await _context.GetRoomVenueById(request.Id);
            var deleted = await _context.DeleteRoomVenue(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("RoomVenue", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("RoomVenue", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
