using Entities.Models.ResearchProject;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ResearchProject.CardView;

namespace Application.Modules.ResearchProject.Commands
{
     public sealed record CreateResearchProjectCommand(ResearchProjectModel ResearchProject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateResearchProjectCommand(ResearchProjectModel ResearchProject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteResearchProjectCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateResearchProjectFormCommand(ResearchProjectCardViewProfileDTO researchproject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateResearchProjectFormCommand(ResearchProjectCardViewProfileDTO researchproject) : IRequest<CreationResponseModel<Int32>>;
}
