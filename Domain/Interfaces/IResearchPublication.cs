using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ResearchPublication;
using DTOs.ResearchPublication;

namespace Interfaces
    {
    public interface IResearchPublication
    {
        Task<Response>GetResearchPublication(Request request);
        Task<List<ResearchPublicationModel>> GetAllResearchPublication();
        Task<ResearchPublicationModel?> GetResearchPublicationById(Int32 id);
        Task<Response> GetResearchPublication_ResearchPublicationListProfile(Request request);
        Task<IEnumerable<ResearchPublicationReferenceResponse>> GetResearchPublicationReferencesAsync(Int32 researchpublicationId);
        Task<CreationResponseModel<Int32>>CreateResearchPublication(ResearchPublicationModel researchpublication);
        Task<CreationResponseModel<Int32>>UpdateResearchPublication(ResearchPublicationModel researchpublication);
        Task<bool>DeleteResearchPublication(Int32 id);
        Task<CreationResponseModel<Int32>>CreateResearchPublicationForm(ResearchPublicationModel researchpublication);
        Task<CreationResponseModel<Int32>>UpdateResearchPublicationForm(ResearchPublicationModel researchpublication);
    }
}
