using MediatR;
using Interfaces;
using Entities.Models.RoomVenue;
using Application.Modules.RoomVenue.Queries;

namespace Application.Modules.RoomVenue.Handlers
{
    public class GetAllRoomVenuesHandler(IRoomVenue context, IFieldPermission fieldPermission) : IRequestHandler<GetAllRoomVenuesQuery, IEnumerable<RoomVenueModel>>
    {
        private readonly IRoomVenue _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<RoomVenueModel>> Handle(GetAllRoomVenuesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllRoomVenue()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "RoomVenue");
            return items;
        }
    }
}
