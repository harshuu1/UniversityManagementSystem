using MediatR;
using Interfaces;
using Application.Modules.FeeStructure.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeStructure.Handlers
{
    public class GetFeeStructureHandler(IFeeStructure context) : IRequestHandler<GetFeeStructureQuery, Response>
    {
        private readonly IFeeStructure _context = context;

        public async Task<Response> Handle(GetFeeStructureQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeStructure(request.Request);
            return result;
        }
    }
}
