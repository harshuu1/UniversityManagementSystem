using MediatR;
using Interfaces;
using Entities.Models.HostelBuilding;
using Application.Modules.HostelRoomAllocation.Queries;

namespace Application.Modules.HostelRoomAllocation.Handlers
{
    public class GetHostelBuildingByPlantIdHandler(IHostelRoomAllocation context) : IRequestHandler<GetHostelBuildingByPlantIdQuery, IEnumerable<HostelBuildingModel>>
    {
        private readonly IHostelRoomAllocation _context = context;

        public async Task<IEnumerable<HostelBuildingModel>> Handle(GetHostelBuildingByPlantIdQuery request, CancellationToken cancellationToken)
        {
            var response = await _context.GetHostelBuildingByPlantId(request.Id);

            if (response == null)
            {
                throw new KeyNotFoundException($"{nameof(response)} not found.");
            }

            return response;
        }
    }
}
