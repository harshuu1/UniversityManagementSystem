using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.TransportPass;
using DTOs.TransportPass;

namespace Interfaces
    {
    public interface ITransportPass
    {
        Task<Response>GetTransportPass(Request request);
        Task<List<TransportPassModel>> GetAllTransportPass();
        Task<TransportPassModel?> GetTransportPassById(Int32 id);
        Task<Response> GetTransportPass_TransportPassListProfile(Request request);
        Task<IEnumerable<TransportPassReferenceResponse>> GetTransportPassReferencesAsync(Int32 transportpassId);
        Task<CreationResponseModel<Int32>>CreateTransportPass(TransportPassModel transportpass);
        Task<CreationResponseModel<Int32>>UpdateTransportPass(TransportPassModel transportpass);
        Task<bool>DeleteTransportPass(Int32 id);
        Task<CreationResponseModel<Int32>>CreateTransportPassForm(TransportPassModel transportpass);
        Task<CreationResponseModel<Int32>>UpdateTransportPassForm(TransportPassModel transportpass);
    }
}
