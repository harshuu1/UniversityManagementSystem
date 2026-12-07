using MediatR;
using Interfaces;
using DTOs.RoomVenue;
using Application.Modules.RoomVenue.Queries;
using Entities.Models.RoomVenue;

namespace Application.Modules.RoomVenue.Handlers
{
    public class GetRoomVenueByIdHandler(IRoomVenue context, IFieldPermission fieldPermission) : IRequestHandler<GetRoomVenueByIdQuery, RoomVenueModel?>
    {
        private readonly IRoomVenue _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<RoomVenueModel?> Handle(GetRoomVenueByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetRoomVenueById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "RoomVenue");
            return item;
        }
    }
}
