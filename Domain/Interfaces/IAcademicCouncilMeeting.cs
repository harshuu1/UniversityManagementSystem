using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicCouncilMeeting;
using DTOs.AcademicCouncilMeeting;

namespace Interfaces
    {
    public interface IAcademicCouncilMeeting
    {
        Task<Response>GetAcademicCouncilMeeting(Request request);
        Task<List<AcademicCouncilMeetingModel>> GetAllAcademicCouncilMeeting();
        Task<AcademicCouncilMeetingModel?> GetAcademicCouncilMeetingById(Int32 id);
        Task<Response> GetAcademicCouncilMeeting_AcademicCouncilMeetingListProfile(Request request);
        Task<IEnumerable<AcademicCouncilMeetingReferenceResponse>> GetAcademicCouncilMeetingReferencesAsync(Int32 academiccouncilmeetingId);
        Task<CreationResponseModel<Int32>>CreateAcademicCouncilMeeting(AcademicCouncilMeetingModel academiccouncilmeeting);
        Task<CreationResponseModel<Int32>>UpdateAcademicCouncilMeeting(AcademicCouncilMeetingModel academiccouncilmeeting);
        Task<bool>DeleteAcademicCouncilMeeting(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAcademicCouncilMeetingForm(AcademicCouncilMeetingModel academiccouncilmeeting);
        Task<CreationResponseModel<Int32>>UpdateAcademicCouncilMeetingForm(AcademicCouncilMeetingModel academiccouncilmeeting);
    }
}
