using DTOs.PlacementDrive;
using Entities.Models.PlacementDrive;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PlacementDrive.Queries
{
     public sealed record GetAllPlacementDrivesQuery() : IRequest<IEnumerable<PlacementDriveModel>>;
     public sealed record GetPlacementDriveByIdQuery(Int32 Id) : IRequest<PlacementDriveModel?>;
     public sealed record GetPlacementDriveQuery(Request Request) : IRequest<Response>;
     public sealed record GetPlacementDriveListProfileQuery(Request Request) : IRequest<Response>;
}
