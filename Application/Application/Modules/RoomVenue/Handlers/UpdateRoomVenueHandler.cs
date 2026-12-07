using MediatR;
using Interfaces;
using Application.Modules.RoomVenue.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RoomVenue.Handlers
{
    public class UpdateRoomVenueHandler(IRoomVenue context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateRoomVenueCommand, CreationResponseModel<Int32>>
    {
        private readonly IRoomVenue _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRoomVenueCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("RoomVenue", request.RoomVenue.ID.ToString()!);
            var existingForPerms = await _context.GetRoomVenueById(request.RoomVenue.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.RoomVenue, existingForPerms, "RoomVenue");
            var result = await _context.UpdateRoomVenue(request.RoomVenue);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("RoomVenue", request.RoomVenue.ID.ToString()!, existingForPerms, request.RoomVenue);
            }
            return result!;
        }
    }
}
