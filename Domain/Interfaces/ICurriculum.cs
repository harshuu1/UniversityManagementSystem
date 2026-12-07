using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Curriculum;
using DTOs.Curriculum;

namespace Interfaces
    {
    public interface ICurriculum
    {
        Task<Response>GetCurriculum(Request request);
        Task<List<CurriculumModel>> GetAllCurriculum();
        Task<CurriculumModel?> GetCurriculumById(Int32 id);
        Task<Response> GetCurriculum_CurriculumListProfile(Request request);
        Task<IEnumerable<CurriculumReferenceResponse>> GetCurriculumReferencesAsync(Int32 curriculumId);
        Task<CreationResponseModel<Int32>>CreateCurriculum(CurriculumModel curriculum);
        Task<CreationResponseModel<Int32>>UpdateCurriculum(CurriculumModel curriculum);
        Task<bool>DeleteCurriculum(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCurriculumForm(CurriculumModel curriculum);
        Task<CreationResponseModel<Int32>>UpdateCurriculumForm(CurriculumModel curriculum);
    }
}
