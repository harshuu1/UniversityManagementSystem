using MediatR;
using Interfaces;
using Entities.Models.RoomVenue;
using Application.Modules.ExamRegistration.Queries;

namespace Application.Modules.ExamRegistration.Handlers
{
    public class GetRoomVenueByPlantIdHandler(IExamRegistration context) : IRequestHandler<GetRoomVenueByPlantIdQuery, IEnumerable<RoomVenueModel>>
    {
        private readonly IExamRegistration _context = context;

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
