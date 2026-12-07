using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ClassTimetable;
using DTOs.ClassTimetable;
using Entities.Models.RoomVenue;

namespace Interfaces
    {
    public interface IClassTimetable
    {
        Task<Response>GetClassTimetable(Request request);
        Task<List<ClassTimetableModel>> GetAllClassTimetable();
        Task<ClassTimetableModel?> GetClassTimetableById(Int32 id);
        Task<Response> GetClassTimetable_ClassTimetableListProfile(Request request);
        Task<IEnumerable<ClassTimetableReferenceResponse>> GetClassTimetableReferencesAsync(Int32 classtimetableId);
        Task<CreationResponseModel<Int32>>CreateClassTimetable(ClassTimetableModel classtimetable);
        Task<CreationResponseModel<Int32>>UpdateClassTimetable(ClassTimetableModel classtimetable);
        Task<bool>DeleteClassTimetable(Int32 id);
        Task<CreationResponseModel<Int32>>CreateClassTimetableForm(ClassTimetableModel classtimetable);
        Task<CreationResponseModel<Int32>>UpdateClassTimetableForm(ClassTimetableModel classtimetable);
   Task<IEnumerable<RoomVenueModel>>  GetRoomVenueByPlantId(Int32 PlantId);
    }
}
