using Entities.Models.HostelRoomAllocation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HostelRoomAllocation.CardView;

namespace Application.Modules.HostelRoomAllocation.Commands
{
     public sealed record CreateHostelRoomAllocationCommand(HostelRoomAllocationModel HostelRoomAllocation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHostelRoomAllocationCommand(HostelRoomAllocationModel HostelRoomAllocation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHostelRoomAllocationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHostelRoomAllocationFormCommand(HostelRoomAllocationCardViewProfileDTO hostelroomallocation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHostelRoomAllocationFormCommand(HostelRoomAllocationCardViewProfileDTO hostelroomallocation) : IRequest<CreationResponseModel<Int32>>;
}
