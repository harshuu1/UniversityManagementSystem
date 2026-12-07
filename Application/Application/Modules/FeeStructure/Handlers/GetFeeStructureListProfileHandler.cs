using MediatR;
using Interfaces;
using Application.Modules.FeeStructure.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeStructure.Handlers
{
    public class GetFeeStructureListProfileHandler(IFeeStructure context) : IRequestHandler<GetFeeStructureListProfileQuery, Response>
    {
        private readonly IFeeStructure _context = context;

        public async Task<Response> Handle(GetFeeStructureListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeStructure_FeeStructureListProfile(request.Request);
            return result;
        }
    }
}
