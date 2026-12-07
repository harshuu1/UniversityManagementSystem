using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.University;
using DTOs.University;

namespace Interfaces
    {
    public interface IUniversity
    {
        Task<Response>GetUniversity(Request request);
        Task<List<UniversityModel>> GetAllUniversity();
        Task<UniversityModel?> GetUniversityById(Int32 id);
        Task<Response> GetUniversity_UniversityListProfile(Request request);
        Task<IEnumerable<UniversityReferenceResponse>> GetUniversityReferencesAsync(Int32 universityId);
        Task<CreationResponseModel<Int32>>CreateUniversity(UniversityModel university);
        Task<CreationResponseModel<Int32>>UpdateUniversity(UniversityModel university);
        Task<bool>DeleteUniversity(Int32 id);
        Task<CreationResponseModel<Int32>>CreateUniversityForm(UniversityModel university);
        Task<CreationResponseModel<Int32>>UpdateUniversityForm(UniversityModel university);
    }
}
