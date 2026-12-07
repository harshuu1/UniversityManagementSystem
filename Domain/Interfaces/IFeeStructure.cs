using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FeeStructure;
using DTOs.FeeStructure;

namespace Interfaces
    {
    public interface IFeeStructure
    {
        Task<Response>GetFeeStructure(Request request);
        Task<List<FeeStructureModel>> GetAllFeeStructure();
        Task<FeeStructureModel?> GetFeeStructureById(Int32 id);
        Task<Response> GetFeeStructure_FeeStructureListProfile(Request request);
        Task<IEnumerable<FeeStructureReferenceResponse>> GetFeeStructureReferencesAsync(Int32 feestructureId);
        Task<CreationResponseModel<Int32>>CreateFeeStructure(FeeStructureModel feestructure);
        Task<CreationResponseModel<Int32>>UpdateFeeStructure(FeeStructureModel feestructure);
        Task<bool>DeleteFeeStructure(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFeeStructureForm(FeeStructureModel feestructure);
        Task<CreationResponseModel<Int32>>UpdateFeeStructureForm(FeeStructureModel feestructure);
    }
}
