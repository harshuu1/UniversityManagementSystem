using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FeeHead;
using DTOs.FeeHead;

namespace Interfaces
    {
    public interface IFeeHead
    {
        Task<Response>GetFeeHead(Request request);
        Task<List<FeeHeadModel>> GetAllFeeHead();
        Task<FeeHeadModel?> GetFeeHeadById(Int32 id);
        Task<Response> GetFeeHead_FeeHeadListProfile(Request request);
        Task<IEnumerable<FeeHeadReferenceResponse>> GetFeeHeadReferencesAsync(Int32 feeheadId);
        Task<CreationResponseModel<Int32>>CreateFeeHead(FeeHeadModel feehead);
        Task<CreationResponseModel<Int32>>UpdateFeeHead(FeeHeadModel feehead);
        Task<bool>DeleteFeeHead(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFeeHeadForm(FeeHeadModel feehead);
        Task<CreationResponseModel<Int32>>UpdateFeeHeadForm(FeeHeadModel feehead);
    }
}
