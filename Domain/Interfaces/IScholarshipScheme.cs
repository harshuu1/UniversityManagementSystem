using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ScholarshipScheme;
using DTOs.ScholarshipScheme;

namespace Interfaces
    {
    public interface IScholarshipScheme
    {
        Task<Response>GetScholarshipScheme(Request request);
        Task<List<ScholarshipSchemeModel>> GetAllScholarshipScheme();
        Task<ScholarshipSchemeModel?> GetScholarshipSchemeById(Int32 id);
        Task<Response> GetScholarshipScheme_ScholarshipSchemeListProfile(Request request);
        Task<IEnumerable<ScholarshipSchemeReferenceResponse>> GetScholarshipSchemeReferencesAsync(Int32 scholarshipschemeId);
        Task<CreationResponseModel<Int32>>CreateScholarshipScheme(ScholarshipSchemeModel scholarshipscheme);
        Task<CreationResponseModel<Int32>>UpdateScholarshipScheme(ScholarshipSchemeModel scholarshipscheme);
        Task<bool>DeleteScholarshipScheme(Int32 id);
        Task<CreationResponseModel<Int32>>CreateScholarshipSchemeForm(ScholarshipSchemeModel scholarshipscheme);
        Task<CreationResponseModel<Int32>>UpdateScholarshipSchemeForm(ScholarshipSchemeModel scholarshipscheme);
    }
}
