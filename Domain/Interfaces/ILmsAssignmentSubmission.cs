using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.LmsAssignmentSubmission;
using DTOs.LmsAssignmentSubmission;

namespace Interfaces
    {
    public interface ILmsAssignmentSubmission
    {
        Task<Response>GetLmsAssignmentSubmission(Request request);
        Task<List<LmsAssignmentSubmissionModel>> GetAllLmsAssignmentSubmission();
        Task<LmsAssignmentSubmissionModel?> GetLmsAssignmentSubmissionById(Int32 id);
        Task<Response> GetLmsAssignmentSubmission_LmsAssignmentSubmissionListProfile(Request request);
        Task<IEnumerable<LmsAssignmentSubmissionReferenceResponse>> GetLmsAssignmentSubmissionReferencesAsync(Int32 lmsassignmentsubmissionId);
        Task<CreationResponseModel<Int32>>CreateLmsAssignmentSubmission(LmsAssignmentSubmissionModel lmsassignmentsubmission);
        Task<CreationResponseModel<Int32>>UpdateLmsAssignmentSubmission(LmsAssignmentSubmissionModel lmsassignmentsubmission);
        Task<bool>DeleteLmsAssignmentSubmission(Int32 id);
        Task<CreationResponseModel<Int32>>CreateLmsAssignmentSubmissionForm(LmsAssignmentSubmissionModel lmsassignmentsubmission);
        Task<CreationResponseModel<Int32>>UpdateLmsAssignmentSubmissionForm(LmsAssignmentSubmissionModel lmsassignmentsubmission);
    }
}
