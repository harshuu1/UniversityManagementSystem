using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PlacementOffer;
using DTOs.PlacementOffer;

namespace Interfaces
    {
    public interface IPlacementOffer
    {
        Task<Response>GetPlacementOffer(Request request);
        Task<List<PlacementOfferModel>> GetAllPlacementOffer();
        Task<PlacementOfferModel?> GetPlacementOfferById(Int32 id);
        Task<Response> GetPlacementOffer_PlacementOfferListProfile(Request request);
        Task<IEnumerable<PlacementOfferReferenceResponse>> GetPlacementOfferReferencesAsync(Int32 placementofferId);
        Task<CreationResponseModel<Int32>>CreatePlacementOffer(PlacementOfferModel placementoffer);
        Task<CreationResponseModel<Int32>>UpdatePlacementOffer(PlacementOfferModel placementoffer);
        Task<bool>DeletePlacementOffer(Int32 id);
        Task<CreationResponseModel<Int32>>CreatePlacementOfferForm(PlacementOfferModel placementoffer);
        Task<CreationResponseModel<Int32>>UpdatePlacementOfferForm(PlacementOfferModel placementoffer);
    }
}
