using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AdmissionSession;
using DTOs.AdmissionSession;

namespace Interfaces
    {
    public interface IAdmissionSession
    {
        Task<Response>GetAdmissionSession(Request request);
        Task<List<AdmissionSessionModel>> GetAllAdmissionSession();
        Task<AdmissionSessionModel?> GetAdmissionSessionById(Int32 id);
        Task<Response> GetAdmissionSession_AdmissionSessionListProfile(Request request);
        Task<IEnumerable<AdmissionSessionReferenceResponse>> GetAdmissionSessionReferencesAsync(Int32 admissionsessionId);
        Task<CreationResponseModel<Int32>>CreateAdmissionSession(AdmissionSessionModel admissionsession);
        Task<CreationResponseModel<Int32>>UpdateAdmissionSession(AdmissionSessionModel admissionsession);
        Task<bool>DeleteAdmissionSession(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAdmissionSessionForm(AdmissionSessionModel admissionsession);
        Task<CreationResponseModel<Int32>>UpdateAdmissionSessionForm(AdmissionSessionModel admissionsession);
    }
}
