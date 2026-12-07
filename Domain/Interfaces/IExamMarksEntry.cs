using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ExamMarksEntry;
using DTOs.ExamMarksEntry;

namespace Interfaces
    {
    public interface IExamMarksEntry
    {
        Task<Response>GetExamMarksEntry(Request request);
        Task<List<ExamMarksEntryModel>> GetAllExamMarksEntry();
        Task<ExamMarksEntryModel?> GetExamMarksEntryById(Int32 id);
        Task<Response> GetExamMarksEntry_ExamMarksEntryListProfile(Request request);
        Task<IEnumerable<ExamMarksEntryReferenceResponse>> GetExamMarksEntryReferencesAsync(Int32 exammarksentryId);
        Task<CreationResponseModel<Int32>>CreateExamMarksEntry(ExamMarksEntryModel exammarksentry);
        Task<CreationResponseModel<Int32>>UpdateExamMarksEntry(ExamMarksEntryModel exammarksentry);
        Task<bool>DeleteExamMarksEntry(Int32 id);
        Task<CreationResponseModel<Int32>>CreateExamMarksEntryForm(ExamMarksEntryModel exammarksentry);
        Task<CreationResponseModel<Int32>>UpdateExamMarksEntryForm(ExamMarksEntryModel exammarksentry);
    }
}
