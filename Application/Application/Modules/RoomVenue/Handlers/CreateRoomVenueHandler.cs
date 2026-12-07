using MediatR;
using Interfaces;
using Application.Modules.RoomVenue.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RoomVenue.Handlers
{
    public class CreateRoomVenueHandler(IRoomVenue context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateRoomVenueCommand, CreationResponseModel<Int32>>
    {
        private readonly IRoomVenue _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateRoomVenueCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.RoomVenue, "RoomVenue");
            var result = await _context.CreateRoomVenue(request.RoomVenue);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "RoomVenue", result.Id.ToString()!, request.RoomVenue.CREATEDBY);
                await _auditLog.LogCreateAsync("RoomVenue", result.Id.ToString()!, request.RoomVenue);
            }
            return result!;
        }
    }
}
