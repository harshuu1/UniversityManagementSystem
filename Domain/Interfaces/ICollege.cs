using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.College;
using DTOs.College;
using Entities.Models.Campus;

namespace Interfaces
    {
    public interface ICollege
    {
        Task<Response>GetCollege(Request request);
        Task<List<CollegeModel>> GetAllCollege();
        Task<CollegeModel?> GetCollegeById(Int32 id);
        Task<Response> GetCollege_CollegeListProfile(Request request);
        Task<IEnumerable<CollegeReferenceResponse>> GetCollegeReferencesAsync(Int32 collegeId);
        Task<CreationResponseModel<Int32>>CreateCollege(CollegeModel college);
        Task<CreationResponseModel<Int32>>UpdateCollege(CollegeModel college);
        Task<bool>DeleteCollege(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCollegeForm(CollegeModel college);
        Task<CreationResponseModel<Int32>>UpdateCollegeForm(CollegeModel college);
   Task<IEnumerable<CampusModel>>  GetCampusByUniversityId(Int32 UniversityId);
    }
}
