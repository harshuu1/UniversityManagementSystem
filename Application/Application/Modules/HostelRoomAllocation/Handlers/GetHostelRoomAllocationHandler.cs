using MediatR;
using Interfaces;
using Application.Modules.HostelRoomAllocation.Queries;
using Entities.Models.Response;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class GetHostelRoomAllocationHandler(IHostelRoomAllocation context) : IRequestHandler<GetHostelRoomAllocationQuery, Response>
    {
        private readonly IHostelRoomAllocation _context = context;

        public async Task<Response> Handle(GetHostelRoomAllocationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHostelRoomAllocation(request.Request);
            return result;
        }
    }
}
