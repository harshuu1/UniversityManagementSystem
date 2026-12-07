using Entities.Models.RoomVenue;
using DTOs.ClassTimetable;
using Entities.Models.ClassTimetable;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ClassTimetable.Queries
{
     public sealed record GetAllClassTimetablesQuery() : IRequest<IEnumerable<ClassTimetableModel>>;
     public sealed record GetClassTimetableByIdQuery(Int32 Id) : IRequest<ClassTimetableModel?>;
     public sealed record GetClassTimetableQuery(Request Request) : IRequest<Response>;
     public sealed record GetRoomVenueByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<RoomVenueModel>>;
     public sealed record GetClassTimetableListProfileQuery(Request Request) : IRequest<Response>;
}
