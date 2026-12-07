using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.UniversityEvent;
using DTOs.UniversityEvent;
using Entities.Models.RoomVenue;

namespace Interfaces
    {
    public interface IUniversityEvent
    {
        Task<Response>GetUniversityEvent(Request request);
        Task<List<UniversityEventModel>> GetAllUniversityEvent();
        Task<UniversityEventModel?> GetUniversityEventById(Int32 id);
        Task<Response> GetUniversityEvent_UniversityEventListProfile(Request request);
        Task<IEnumerable<UniversityEventReferenceResponse>> GetUniversityEventReferencesAsync(Int32 universityeventId);
        Task<CreationResponseModel<Int32>>CreateUniversityEvent(UniversityEventModel universityevent);
        Task<CreationResponseModel<Int32>>UpdateUniversityEvent(UniversityEventModel universityevent);
        Task<bool>DeleteUniversityEvent(Int32 id);
        Task<CreationResponseModel<Int32>>CreateUniversityEventForm(UniversityEventModel universityevent);
        Task<CreationResponseModel<Int32>>UpdateUniversityEventForm(UniversityEventModel universityevent);
   Task<IEnumerable<RoomVenueModel>>  GetRoomVenueByPlantId(Int32 PlantId);
    }
}
