using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FeeInvoice;
using DTOs.FeeInvoice;

namespace Interfaces
    {
    public interface IFeeInvoice
    {
        Task<Response>GetFeeInvoice(Request request);
        Task<List<FeeInvoiceModel>> GetAllFeeInvoice();
        Task<FeeInvoiceModel?> GetFeeInvoiceById(Int32 id);
        Task<Response> GetFeeInvoice_FeeInvoiceListProfile(Request request);
        Task<IEnumerable<FeeInvoiceReferenceResponse>> GetFeeInvoiceReferencesAsync(Int32 feeinvoiceId);
        Task<CreationResponseModel<Int32>>CreateFeeInvoice(FeeInvoiceModel feeinvoice);
        Task<CreationResponseModel<Int32>>UpdateFeeInvoice(FeeInvoiceModel feeinvoice);
        Task<bool>DeleteFeeInvoice(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFeeInvoiceForm(FeeInvoiceModel feeinvoice);
        Task<CreationResponseModel<Int32>>UpdateFeeInvoiceForm(FeeInvoiceModel feeinvoice);
    }
}
