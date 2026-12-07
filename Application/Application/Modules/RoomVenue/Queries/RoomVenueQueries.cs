using DTOs.RoomVenue;
using Entities.Models.RoomVenue;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.RoomVenue.Queries
{
     public sealed record GetAllRoomVenuesQuery() : IRequest<IEnumerable<RoomVenueModel>>;
     public sealed record GetRoomVenueByIdQuery(Int32 Id) : IRequest<RoomVenueModel?>;
     public sealed record GetRoomVenueQuery(Request Request) : IRequest<Response>;
     public sealed record GetRoomVenueListProfileQuery(Request Request) : IRequest<Response>;
}
