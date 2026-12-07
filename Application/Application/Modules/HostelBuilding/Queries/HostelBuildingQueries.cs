using DTOs.HostelBuilding;
using Entities.Models.HostelBuilding;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HostelBuilding.Queries
{
     public sealed record GetAllHostelBuildingsQuery() : IRequest<IEnumerable<HostelBuildingModel>>;
     public sealed record GetHostelBuildingByIdQuery(Int32 Id) : IRequest<HostelBuildingModel?>;
     public sealed record GetHostelBuildingQuery(Request Request) : IRequest<Response>;
     public sealed record GetHostelBuildingListProfileQuery(Request Request) : IRequest<Response>;
}
