using MediatR;
using Interfaces;
using Application.Modules.RoomVenue.Queries;
using Entities.Models.Response;

namespace Application.Modules.RoomVenue.Handlers
{
    public class GetRoomVenueListProfileHandler(IRoomVenue context) : IRequestHandler<GetRoomVenueListProfileQuery, Response>
    {
        private readonly IRoomVenue _context = context;

        public async Task<Response> Handle(GetRoomVenueListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRoomVenue_RoomVenueListProfile(request.Request);
            return result;
        }
    }
}
