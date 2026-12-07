using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.LmsCourseContent;
using DTOs.LmsCourseContent;

namespace Interfaces
    {
    public interface ILmsCourseContent
    {
        Task<Response>GetLmsCourseContent(Request request);
        Task<List<LmsCourseContentModel>> GetAllLmsCourseContent();
        Task<LmsCourseContentModel?> GetLmsCourseContentById(Int32 id);
        Task<Response> GetLmsCourseContent_LmsCourseContentListProfile(Request request);
        Task<IEnumerable<LmsCourseContentReferenceResponse>> GetLmsCourseContentReferencesAsync(Int32 lmscoursecontentId);
        Task<CreationResponseModel<Int32>>CreateLmsCourseContent(LmsCourseContentModel lmscoursecontent);
        Task<CreationResponseModel<Int32>>UpdateLmsCourseContent(LmsCourseContentModel lmscoursecontent);
        Task<bool>DeleteLmsCourseContent(Int32 id);
        Task<CreationResponseModel<Int32>>CreateLmsCourseContentForm(LmsCourseContentModel lmscoursecontent);
        Task<CreationResponseModel<Int32>>UpdateLmsCourseContentForm(LmsCourseContentModel lmscoursecontent);
    }
}
