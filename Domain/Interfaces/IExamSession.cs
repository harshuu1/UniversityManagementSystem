using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ExamSession;
using DTOs.ExamSession;

namespace Interfaces
    {
    public interface IExamSession
    {
        Task<Response>GetExamSession(Request request);
        Task<List<ExamSessionModel>> GetAllExamSession();
        Task<ExamSessionModel?> GetExamSessionById(Int32 id);
        Task<Response> GetExamSession_ExamSessionListProfile(Request request);
        Task<IEnumerable<ExamSessionReferenceResponse>> GetExamSessionReferencesAsync(Int32 examsessionId);
        Task<CreationResponseModel<Int32>>CreateExamSession(ExamSessionModel examsession);
        Task<CreationResponseModel<Int32>>UpdateExamSession(ExamSessionModel examsession);
        Task<bool>DeleteExamSession(Int32 id);
        Task<CreationResponseModel<Int32>>CreateExamSessionForm(ExamSessionModel examsession);
        Task<CreationResponseModel<Int32>>UpdateExamSessionForm(ExamSessionModel examsession);
    }
}
