using MediatR;
using Interfaces;
using Application.Modules.RoomVenue.Queries;
using Entities.Models.Response;

namespace Application.Modules.RoomVenue.Handlers
{
    public class GetRoomVenueHandler(IRoomVenue context) : IRequestHandler<GetRoomVenueQuery, Response>
    {
        private readonly IRoomVenue _context = context;

        public async Task<Response> Handle(GetRoomVenueQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRoomVenue(request.Request);
            return result;
        }
    }
}
