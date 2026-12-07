using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.RoomVenue;
using DTOs.RoomVenue;

namespace Interfaces
    {
    public interface IRoomVenue
    {
        Task<Response>GetRoomVenue(Request request);
        Task<List<RoomVenueModel>> GetAllRoomVenue();
        Task<RoomVenueModel?> GetRoomVenueById(Int32 id);
        Task<Response> GetRoomVenue_RoomVenueListProfile(Request request);
        Task<IEnumerable<RoomVenueReferenceResponse>> GetRoomVenueReferencesAsync(Int32 roomvenueId);
        Task<CreationResponseModel<Int32>>CreateRoomVenue(RoomVenueModel roomvenue);
        Task<CreationResponseModel<Int32>>UpdateRoomVenue(RoomVenueModel roomvenue);
        Task<bool>DeleteRoomVenue(Int32 id);
        Task<CreationResponseModel<Int32>>CreateRoomVenueForm(RoomVenueModel roomvenue);
        Task<CreationResponseModel<Int32>>UpdateRoomVenueForm(RoomVenueModel roomvenue);
    }
}
