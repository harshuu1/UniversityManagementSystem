using Entities.Models.RoomVenue;
using DTOs.UniversityEvent;
using Entities.Models.UniversityEvent;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.UniversityEvent.Queries
{
     public sealed record GetAllUniversityEventsQuery() : IRequest<IEnumerable<UniversityEventModel>>;
     public sealed record GetUniversityEventByIdQuery(Int32 Id) : IRequest<UniversityEventModel?>;
     public sealed record GetUniversityEventQuery(Request Request) : IRequest<Response>;
     public sealed record GetRoomVenueByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<RoomVenueModel>>;
     public sealed record GetUniversityEventListProfileQuery(Request Request) : IRequest<Response>;
}
