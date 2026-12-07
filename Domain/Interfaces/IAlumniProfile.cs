using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AlumniProfile;
using DTOs.AlumniProfile;

namespace Interfaces
    {
    public interface IAlumniProfile
    {
        Task<Response>GetAlumniProfile(Request request);
        Task<List<AlumniProfileModel>> GetAllAlumniProfile();
        Task<AlumniProfileModel?> GetAlumniProfileById(Int32 id);
        Task<Response> GetAlumniProfile_AlumniProfileListProfile(Request request);
        Task<IEnumerable<AlumniProfileReferenceResponse>> GetAlumniProfileReferencesAsync(Int32 alumniprofileId);
        Task<CreationResponseModel<Int32>>CreateAlumniProfile(AlumniProfileModel alumniprofile);
        Task<CreationResponseModel<Int32>>UpdateAlumniProfile(AlumniProfileModel alumniprofile);
        Task<bool>DeleteAlumniProfile(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAlumniProfileForm(AlumniProfileModel alumniprofile);
        Task<CreationResponseModel<Int32>>UpdateAlumniProfileForm(AlumniProfileModel alumniprofile);
    }
}
