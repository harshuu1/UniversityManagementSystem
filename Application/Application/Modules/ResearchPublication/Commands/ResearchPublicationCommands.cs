using Entities.Models.ResearchPublication;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ResearchPublication.CardView;

namespace Application.Modules.ResearchPublication.Commands
{
     public sealed record CreateResearchPublicationCommand(ResearchPublicationModel ResearchPublication) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateResearchPublicationCommand(ResearchPublicationModel ResearchPublication) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteResearchPublicationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateResearchPublicationFormCommand(ResearchPublicationCardViewProfileDTO researchpublication) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateResearchPublicationFormCommand(ResearchPublicationCardViewProfileDTO researchpublication) : IRequest<CreationResponseModel<Int32>>;
}
