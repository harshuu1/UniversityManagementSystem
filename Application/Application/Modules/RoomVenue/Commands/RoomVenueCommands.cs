using Entities.Models.RoomVenue;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.RoomVenue.CardView;

namespace Application.Modules.RoomVenue.Commands
{
     public sealed record CreateRoomVenueCommand(RoomVenueModel RoomVenue) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRoomVenueCommand(RoomVenueModel RoomVenue) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteRoomVenueCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateRoomVenueFormCommand(RoomVenueCardViewProfileDTO roomvenue) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRoomVenueFormCommand(RoomVenueCardViewProfileDTO roomvenue) : IRequest<CreationResponseModel<Int32>>;
}
