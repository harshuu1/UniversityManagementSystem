using Entities.Models.HostelBuilding;
using DTOs.HostelRoomAllocation;
using Entities.Models.HostelRoomAllocation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HostelRoomAllocation.Queries
{
     public sealed record GetAllHostelRoomAllocationsQuery() : IRequest<IEnumerable<HostelRoomAllocationModel>>;
     public sealed record GetHostelRoomAllocationByIdQuery(Int32 Id) : IRequest<HostelRoomAllocationModel?>;
     public sealed record GetHostelRoomAllocationQuery(Request Request) : IRequest<Response>;
     public sealed record GetHostelBuildingByPlantIdQuery(Int32 Id) : IRequest<IEnumerable<HostelBuildingModel>>;
     public sealed record GetHostelRoomAllocationListProfileQuery(Request Request) : IRequest<Response>;
}
