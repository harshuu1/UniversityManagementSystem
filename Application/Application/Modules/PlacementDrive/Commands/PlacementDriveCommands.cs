using Entities.Models.PlacementDrive;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PlacementDrive.CardView;

namespace Application.Modules.PlacementDrive.Commands
{
     public sealed record CreatePlacementDriveCommand(PlacementDriveModel PlacementDrive) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePlacementDriveCommand(PlacementDriveModel PlacementDrive) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePlacementDriveCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePlacementDriveFormCommand(PlacementDriveCardViewProfileDTO placementdrive) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePlacementDriveFormCommand(PlacementDriveCardViewProfileDTO placementdrive) : IRequest<CreationResponseModel<Int32>>;
}
