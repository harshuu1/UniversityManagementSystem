using MediatR;
using Interfaces;
using Entities.Models.RoomVenue;
using Application.Modules.ClassTimetable.Queries;

namespace Application.Modules.ClassTimetable.Handlers
{
    public class GetRoomVenueByPlantIdHandler(IClassTimetable context) : IRequestHandler<GetRoomVenueByPlantIdQuery, IEnumerable<RoomVenueModel>>
    {
        private readonly IClassTimetable _context = context;

        public async Task<IEnumerable<RoomVenueModel>> Handle(GetRoomVenueByPlantIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetRoomVenueByPlantId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
