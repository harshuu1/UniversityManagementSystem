using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.DisciplinaryCase;
using DTOs.DisciplinaryCase;

namespace Interfaces
    {
    public interface IDisciplinaryCase
    {
        Task<Response>GetDisciplinaryCase(Request request);
        Task<List<DisciplinaryCaseModel>> GetAllDisciplinaryCase();
        Task<DisciplinaryCaseModel?> GetDisciplinaryCaseById(Int32 id);
        Task<Response> GetDisciplinaryCase_DisciplinaryCaseListProfile(Request request);
        Task<IEnumerable<DisciplinaryCaseReferenceResponse>> GetDisciplinaryCaseReferencesAsync(Int32 disciplinarycaseId);
        Task<CreationResponseModel<Int32>>CreateDisciplinaryCase(DisciplinaryCaseModel disciplinarycase);
        Task<CreationResponseModel<Int32>>UpdateDisciplinaryCase(DisciplinaryCaseModel disciplinarycase);
        Task<bool>DeleteDisciplinaryCase(Int32 id);
        Task<CreationResponseModel<Int32>>CreateDisciplinaryCaseForm(DisciplinaryCaseModel disciplinarycase);
        Task<CreationResponseModel<Int32>>UpdateDisciplinaryCaseForm(DisciplinaryCaseModel disciplinarycase);
    }
}
