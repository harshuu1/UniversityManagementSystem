using MediatR;
using Interfaces;
using Application.Modules.FeeHead.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeHead.Handlers
{
    public class GetFeeHeadHandler(IFeeHead context) : IRequestHandler<GetFeeHeadQuery, Response>
    {
        private readonly IFeeHead _context = context;

        public async Task<Response> Handle(GetFeeHeadQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeHead(request.Request);
            return result;
        }
    }
}
