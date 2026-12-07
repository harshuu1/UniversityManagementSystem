using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ScholarshipAward;
using DTOs.ScholarshipAward;

namespace Interfaces
    {
    public interface IScholarshipAward
    {
        Task<Response>GetScholarshipAward(Request request);
        Task<List<ScholarshipAwardModel>> GetAllScholarshipAward();
        Task<ScholarshipAwardModel?> GetScholarshipAwardById(Int32 id);
        Task<Response> GetScholarshipAward_ScholarshipAwardListProfile(Request request);
        Task<IEnumerable<ScholarshipAwardReferenceResponse>> GetScholarshipAwardReferencesAsync(Int32 scholarshipawardId);
        Task<CreationResponseModel<Int32>>CreateScholarshipAward(ScholarshipAwardModel scholarshipaward);
        Task<CreationResponseModel<Int32>>UpdateScholarshipAward(ScholarshipAwardModel scholarshipaward);
        Task<bool>DeleteScholarshipAward(Int32 id);
        Task<CreationResponseModel<Int32>>CreateScholarshipAwardForm(ScholarshipAwardModel scholarshipaward);
        Task<CreationResponseModel<Int32>>UpdateScholarshipAwardForm(ScholarshipAwardModel scholarshipaward);
    }
}
