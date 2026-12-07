using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicSubject;
using DTOs.AcademicSubject;

namespace Interfaces
    {
    public interface IAcademicSubject
    {
        Task<Response>GetAcademicSubject(Request request);
        Task<List<AcademicSubjectModel>> GetAllAcademicSubject();
        Task<AcademicSubjectModel?> GetAcademicSubjectById(Int32 id);
        Task<Response> GetAcademicSubject_AcademicSubjectListProfile(Request request);
        Task<IEnumerable<AcademicSubjectReferenceResponse>> GetAcademicSubjectReferencesAsync(Int32 academicsubjectId);
        Task<CreationResponseModel<Int32>>CreateAcademicSubject(AcademicSubjectModel academicsubject);
        Task<CreationResponseModel<Int32>>UpdateAcademicSubject(AcademicSubjectModel academicsubject);
        Task<bool>DeleteAcademicSubject(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAcademicSubjectForm(AcademicSubjectModel academicsubject);
        Task<CreationResponseModel<Int32>>UpdateAcademicSubjectForm(AcademicSubjectModel academicsubject);
    }
}
