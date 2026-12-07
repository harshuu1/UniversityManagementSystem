using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PaymentCollection;
using DTOs.PaymentCollection;

namespace Interfaces
    {
    public interface IPaymentCollection
    {
        Task<Response>GetPaymentCollection(Request request);
        Task<List<PaymentCollectionModel>> GetAllPaymentCollection();
        Task<PaymentCollectionModel?> GetPaymentCollectionById(Int32 id);
        Task<Response> GetPaymentCollection_PaymentCollectionListProfile(Request request);
        Task<IEnumerable<PaymentCollectionReferenceResponse>> GetPaymentCollectionReferencesAsync(Int32 paymentcollectionId);
        Task<CreationResponseModel<Int32>>CreatePaymentCollection(PaymentCollectionModel paymentcollection);
        Task<CreationResponseModel<Int32>>UpdatePaymentCollection(PaymentCollectionModel paymentcollection);
        Task<bool>DeletePaymentCollection(Int32 id);
        Task<CreationResponseModel<Int32>>CreatePaymentCollectionForm(PaymentCollectionModel paymentcollection);
        Task<CreationResponseModel<Int32>>UpdatePaymentCollectionForm(PaymentCollectionModel paymentcollection);
    }
}
