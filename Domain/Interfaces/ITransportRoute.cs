using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.TransportRoute;
using DTOs.TransportRoute;

namespace Interfaces
    {
    public interface ITransportRoute
    {
        Task<Response>GetTransportRoute(Request request);
        Task<List<TransportRouteModel>> GetAllTransportRoute();
        Task<TransportRouteModel?> GetTransportRouteById(Int32 id);
        Task<Response> GetTransportRoute_TransportRouteListProfile(Request request);
        Task<IEnumerable<TransportRouteReferenceResponse>> GetTransportRouteReferencesAsync(Int32 transportrouteId);
        Task<CreationResponseModel<Int32>>CreateTransportRoute(TransportRouteModel transportroute);
        Task<CreationResponseModel<Int32>>UpdateTransportRoute(TransportRouteModel transportroute);
        Task<bool>DeleteTransportRoute(Int32 id);
        Task<CreationResponseModel<Int32>>CreateTransportRouteForm(TransportRouteModel transportroute);
        Task<CreationResponseModel<Int32>>UpdateTransportRouteForm(TransportRouteModel transportroute);
    }
}
