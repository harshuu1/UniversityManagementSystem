using Entities.Models.HostelBuilding;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HostelBuilding.CardView;

namespace Application.Modules.HostelBuilding.Commands
{
     public sealed record CreateHostelBuildingCommand(HostelBuildingModel HostelBuilding) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHostelBuildingCommand(HostelBuildingModel HostelBuilding) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHostelBuildingCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHostelBuildingFormCommand(HostelBuildingCardViewProfileDTO hostelbuilding) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHostelBuildingFormCommand(HostelBuildingCardViewProfileDTO hostelbuilding) : IRequest<CreationResponseModel<Int32>>;
}
