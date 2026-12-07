using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicProgram;
using DTOs.AcademicProgram;

namespace Interfaces
    {
    public interface IAcademicProgram
    {
        Task<Response>GetAcademicProgram(Request request);
        Task<List<AcademicProgramModel>> GetAllAcademicProgram();
        Task<AcademicProgramModel?> GetAcademicProgramById(Int32 id);
        Task<Response> GetAcademicProgram_AcademicProgramListProfile(Request request);
        Task<IEnumerable<AcademicProgramReferenceResponse>> GetAcademicProgramReferencesAsync(Int32 academicprogramId);
        Task<CreationResponseModel<Int32>>CreateAcademicProgram(AcademicProgramModel academicprogram);
        Task<CreationResponseModel<Int32>>UpdateAcademicProgram(AcademicProgramModel academicprogram);
        Task<bool>DeleteAcademicProgram(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAcademicProgramForm(AcademicProgramModel academicprogram);
        Task<CreationResponseModel<Int32>>UpdateAcademicProgramForm(AcademicProgramModel academicprogram);
    }
}
