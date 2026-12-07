using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FacultyMember;
using DTOs.FacultyMember;

namespace Interfaces
    {
    public interface IFacultyMember
    {
        Task<Response>GetFacultyMember(Request request);
        Task<List<FacultyMemberModel>> GetAllFacultyMember();
        Task<FacultyMemberModel?> GetFacultyMemberById(Int32 id);
        Task<Response> GetFacultyMember_FacultyMemberListProfile(Request request);
        Task<IEnumerable<FacultyMemberReferenceResponse>> GetFacultyMemberReferencesAsync(Int32 facultymemberId);
        Task<CreationResponseModel<Int32>>CreateFacultyMember(FacultyMemberModel facultymember);
        Task<CreationResponseModel<Int32>>UpdateFacultyMember(FacultyMemberModel facultymember);
        Task<bool>DeleteFacultyMember(Int32 id);

        // Academicsubject Mapping Methods
        Task DeleteFacultyMember_AssignedSubjectsMappingsByFacultyMemberId(Int32 facultymemberId);
        Task SaveFacultyMember_AssignedSubjectsMappings(List<FacultyMember_AssignedSubjectsModel> mappings);

        Task<CreationResponseModel<Int32>>CreateFacultyMemberForm(FacultyMemberModel facultymember);
        Task<CreationResponseModel<Int32>>UpdateFacultyMemberForm(FacultyMemberModel facultymember);
    }
}
