using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.StudentAcademicHistory;
using DTOs.StudentAcademicHistory;

namespace Interfaces
    {
    public interface IStudentAcademicHistory
    {
        Task<Response>GetStudentAcademicHistory(Request request);
        Task<List<StudentAcademicHistoryModel>> GetAllStudentAcademicHistory();
        Task<StudentAcademicHistoryModel?> GetStudentAcademicHistoryById(Int32 id);
        Task<Response> GetStudentAcademicHistory_StudentAcademicHistoryListProfile(Request request);
        Task<IEnumerable<StudentAcademicHistoryReferenceResponse>> GetStudentAcademicHistoryReferencesAsync(Int32 studentacademichistoryId);
        Task<CreationResponseModel<Int32>>CreateStudentAcademicHistory(StudentAcademicHistoryModel studentacademichistory);
        Task<CreationResponseModel<Int32>>UpdateStudentAcademicHistory(StudentAcademicHistoryModel studentacademichistory);
        Task<bool>DeleteStudentAcademicHistory(Int32 id);
        Task<CreationResponseModel<Int32>>CreateStudentAcademicHistoryForm(StudentAcademicHistoryModel studentacademichistory);
        Task<CreationResponseModel<Int32>>UpdateStudentAcademicHistoryForm(StudentAcademicHistoryModel studentacademichistory);
    }
}
