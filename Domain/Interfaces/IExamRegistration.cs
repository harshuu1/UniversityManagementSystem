using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ExamRegistration;
using DTOs.ExamRegistration;
using Entities.Models.RoomVenue;

namespace Interfaces
    {
    public interface IExamRegistration
    {
        Task<Response>GetExamRegistration(Request request);
        Task<List<ExamRegistrationModel>> GetAllExamRegistration();
        Task<ExamRegistrationModel?> GetExamRegistrationById(Int32 id);
        Task<Response> GetExamRegistration_ExamRegistrationListProfile(Request request);
        Task<IEnumerable<ExamRegistrationReferenceResponse>> GetExamRegistrationReferencesAsync(Int32 examregistrationId);
        Task<CreationResponseModel<Int32>>CreateExamRegistration(ExamRegistrationModel examregistration);
        Task<CreationResponseModel<Int32>>UpdateExamRegistration(ExamRegistrationModel examregistration);
        Task<bool>DeleteExamRegistration(Int32 id);
        Task<CreationResponseModel<Int32>>CreateExamRegistrationForm(ExamRegistrationModel examregistration);
        Task<CreationResponseModel<Int32>>UpdateExamRegistrationForm(ExamRegistrationModel examregistration);
   Task<IEnumerable<RoomVenueModel>>  GetRoomVenueByPlantId(Int32 PlantId);
    }
}
