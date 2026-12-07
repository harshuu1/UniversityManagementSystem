using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.IqacEvidence;
using DTOs.IqacEvidence;
using Entities.Models.Department;

namespace Interfaces
    {
    public interface IIqacEvidence
    {
        Task<Response>GetIqacEvidence(Request request);
        Task<List<IqacEvidenceModel>> GetAllIqacEvidence();
        Task<IqacEvidenceModel?> GetIqacEvidenceById(Int32 id);
        Task<Response> GetIqacEvidence_IqacEvidenceListProfile(Request request);
        Task<IEnumerable<IqacEvidenceReferenceResponse>> GetIqacEvidenceReferencesAsync(Int32 iqacevidenceId);
        Task<CreationResponseModel<Int32>>CreateIqacEvidence(IqacEvidenceModel iqacevidence);
        Task<CreationResponseModel<Int32>>UpdateIqacEvidence(IqacEvidenceModel iqacevidence);
        Task<bool>DeleteIqacEvidence(Int32 id);
        Task<CreationResponseModel<Int32>>CreateIqacEvidenceForm(IqacEvidenceModel iqacevidence);
        Task<CreationResponseModel<Int32>>UpdateIqacEvidenceForm(IqacEvidenceModel iqacevidence);
   Task<IEnumerable<DepartmentModel>>  GetDepartmentByPlantId(Int32 PlantId);
    }
}
