using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.AcademicSession;
using DTOs.AcademicSession;

namespace Interfaces
    {
    public interface IAcademicSession
    {
        Task<Response>GetAcademicSession(Request request);
        Task<List<AcademicSessionModel>> GetAllAcademicSession();
        Task<AcademicSessionModel?> GetAcademicSessionById(Int32 id);
        Task<Response> GetAcademicSession_AcademicSessionListProfile(Request request);
        Task<IEnumerable<AcademicSessionReferenceResponse>> GetAcademicSessionReferencesAsync(Int32 academicsessionId);
        Task<CreationResponseModel<Int32>>CreateAcademicSession(AcademicSessionModel academicsession);
        Task<CreationResponseModel<Int32>>UpdateAcademicSession(AcademicSessionModel academicsession);
        Task<bool>DeleteAcademicSession(Int32 id);
        Task<CreationResponseModel<Int32>>CreateAcademicSessionForm(AcademicSessionModel academicsession);
        Task<CreationResponseModel<Int32>>UpdateAcademicSessionForm(AcademicSessionModel academicsession);
    }
}
