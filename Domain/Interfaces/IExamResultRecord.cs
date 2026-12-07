using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ExamResultRecord;
using DTOs.ExamResultRecord;

namespace Interfaces
    {
    public interface IExamResultRecord
    {
        Task<Response>GetExamResultRecord(Request request);
        Task<List<ExamResultRecordModel>> GetAllExamResultRecord();
        Task<ExamResultRecordModel?> GetExamResultRecordById(Int32 id);
        Task<Response> GetExamResultRecord_ExamResultRecordListProfile(Request request);
        Task<IEnumerable<ExamResultRecordReferenceResponse>> GetExamResultRecordReferencesAsync(Int32 examresultrecordId);
        Task<CreationResponseModel<Int32>>CreateExamResultRecord(ExamResultRecordModel examresultrecord);
        Task<CreationResponseModel<Int32>>UpdateExamResultRecord(ExamResultRecordModel examresultrecord);
        Task<bool>DeleteExamResultRecord(Int32 id);
        Task<CreationResponseModel<Int32>>CreateExamResultRecordForm(ExamResultRecordModel examresultrecord);
        Task<CreationResponseModel<Int32>>UpdateExamResultRecordForm(ExamResultRecordModel examresultrecord);
    }
}
