using MediatR;
using Interfaces;
using Entities.Models.RoomVenue;
using Application.Modules.UniversityEvent.Queries;

namespace Application.Modules.UniversityEvent.Handlers
{
    public class GetRoomVenueByPlantIdHandler(IUniversityEvent context) : IRequestHandler<GetRoomVenueByPlantIdQuery, IEnumerable<RoomVenueModel>>
    {
        private readonly IUniversityEvent _context = context;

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
