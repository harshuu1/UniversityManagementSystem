using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.IqacCriterion;
using DTOs.IqacCriterion;

namespace Interfaces
    {
    public interface IIqacCriterion
    {
        Task<Response>GetIqacCriterion(Request request);
        Task<List<IqacCriterionModel>> GetAllIqacCriterion();
        Task<IqacCriterionModel?> GetIqacCriterionById(Int32 id);
        Task<Response> GetIqacCriterion_IqacCriterionListProfile(Request request);
        Task<IEnumerable<IqacCriterionReferenceResponse>> GetIqacCriterionReferencesAsync(Int32 iqaccriterionId);
        Task<CreationResponseModel<Int32>>CreateIqacCriterion(IqacCriterionModel iqaccriterion);
        Task<CreationResponseModel<Int32>>UpdateIqacCriterion(IqacCriterionModel iqaccriterion);
        Task<bool>DeleteIqacCriterion(Int32 id);
        Task<CreationResponseModel<Int32>>CreateIqacCriterionForm(IqacCriterionModel iqaccriterion);
        Task<CreationResponseModel<Int32>>UpdateIqacCriterionForm(IqacCriterionModel iqaccriterion);
    }
}
