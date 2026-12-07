using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FeeInvoiceLine;
using DTOs.FeeInvoiceLine;

namespace Interfaces
    {
    public interface IFeeInvoiceLine
    {
        Task<Response>GetFeeInvoiceLine(Request request);
        Task<List<FeeInvoiceLineModel>> GetAllFeeInvoiceLine();
        Task<FeeInvoiceLineModel?> GetFeeInvoiceLineById(Int32 id);
        Task<Response> GetFeeInvoiceLine_FeeInvoiceLineListProfile(Request request);
        Task<IEnumerable<FeeInvoiceLineReferenceResponse>> GetFeeInvoiceLineReferencesAsync(Int32 feeinvoicelineId);
        Task<CreationResponseModel<Int32>>CreateFeeInvoiceLine(FeeInvoiceLineModel feeinvoiceline);
        Task<CreationResponseModel<Int32>>UpdateFeeInvoiceLine(FeeInvoiceLineModel feeinvoiceline);
        Task<bool>DeleteFeeInvoiceLine(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFeeInvoiceLineForm(FeeInvoiceLineModel feeinvoiceline);
        Task<CreationResponseModel<Int32>>UpdateFeeInvoiceLineForm(FeeInvoiceLineModel feeinvoiceline);
    }
}
