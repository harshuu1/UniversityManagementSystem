using MediatR;
using Interfaces;
using Application.Modules.HostelRoomAllocation.Queries;
using Entities.Models.Response;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class GetHostelRoomAllocationListProfileHandler(IHostelRoomAllocation context) : IRequestHandler<GetHostelRoomAllocationListProfileQuery, Response>
    {
        private readonly IHostelRoomAllocation _context = context;

        public async Task<Response> Handle(GetHostelRoomAllocationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHostelRoomAllocation_HostelRoomAllocationListProfile(request.Request);
            return result;
        }
    }
}
