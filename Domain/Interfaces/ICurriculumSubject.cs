using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.CurriculumSubject;
using DTOs.CurriculumSubject;

namespace Interfaces
    {
    public interface ICurriculumSubject
    {
        Task<Response>GetCurriculumSubject(Request request);
        Task<List<CurriculumSubjectModel>> GetAllCurriculumSubject();
        Task<CurriculumSubjectModel?> GetCurriculumSubjectById(Int32 id);
        Task<Response> GetCurriculumSubject_CurriculumSubjectListProfile(Request request);
        Task<IEnumerable<CurriculumSubjectReferenceResponse>> GetCurriculumSubjectReferencesAsync(Int32 curriculumsubjectId);
        Task<CreationResponseModel<Int32>>CreateCurriculumSubject(CurriculumSubjectModel curriculumsubject);
        Task<CreationResponseModel<Int32>>UpdateCurriculumSubject(CurriculumSubjectModel curriculumsubject);
        Task<bool>DeleteCurriculumSubject(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCurriculumSubjectForm(CurriculumSubjectModel curriculumsubject);
        Task<CreationResponseModel<Int32>>UpdateCurriculumSubjectForm(CurriculumSubjectModel curriculumsubject);
    }
}
