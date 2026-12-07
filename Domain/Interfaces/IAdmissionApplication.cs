using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AdmissionApplication;
using DTOs.AdmissionApplication;
using Entities.Models.AdmissionSession;

namespace Interfaces
    {
    public interface IAdmissionApplication
    {
        Task<Response>GetAdmissionApplication(Request request);
        Task<List<AdmissionApplicationModel>> GetAllAdmissionApplication();
        Task<AdmissionApplicationModel?> GetAdmissionApplicationById(Int32 id);
        Task<Response> GetAdmissionApplication_AdmissionApplicationListProfile(Request request);
        Task<IEnumerable<AdmissionApplicationReferenceResponse>> GetAdmissionApplicationReferencesAsync(Int32 admissionapplicationId);
        Task<CreationResponseModel<Int32>>CreateAdmissionApplication(AdmissionApplicationModel admissionapplication);
        Task<CreationResponseModel<Int32>>UpdateAdmissionApplication(AdmissionApplicationModel admissionapplication);
        Task<bool>DeleteAdmissionApplication(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAdmissionApplicationForm(AdmissionApplicationModel admissionapplication);
        Task<CreationResponseModel<Int32>>UpdateAdmissionApplicationForm(AdmissionApplicationModel admissionapplication);
   Task<IEnumerable<AdmissionSessionModel>>  GetAdmissionSessionByPlantId(Int32 PlantId);
    }
}
