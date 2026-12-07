using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.StudentProfile;
using DTOs.StudentProfile;
using Entities.Models.Department;
using Entities.Models.AcademicProgram;

namespace Interfaces
    {
    public interface IStudentProfile
    {
        Task<Response>GetStudentProfile(Request request);
        Task<List<StudentProfileModel>> GetAllStudentProfile();
        Task<StudentProfileModel?> GetStudentProfileById(Int32 id);
        Task<Response> GetStudentProfile_StudentProfileListProfile(Request request);
        Task<IEnumerable<StudentProfileReferenceResponse>> GetStudentProfileReferencesAsync(Int32 studentprofileId);
        Task<CreationResponseModel<Int32>>CreateStudentProfile(StudentProfileModel studentprofile);
        Task<CreationResponseModel<Int32>>UpdateStudentProfile(StudentProfileModel studentprofile);
        Task<bool>DeleteStudentProfile(Int32 id);
        Task<CreationResponseModel<Int32>>CreateStudentProfileForm(StudentProfileModel studentprofile);
        Task<CreationResponseModel<Int32>>UpdateStudentProfileForm(StudentProfileModel studentprofile);
   Task<IEnumerable<DepartmentModel>>  GetDepartmentByPlantId(Int32 PlantId);
   Task<IEnumerable<AcademicProgramModel>>  GetAcademicProgramByDepartmentId(Int32 DepartmentId);
    }
}
