using MediatR;
using Interfaces;
using Application.Modules.FeeHead.Queries;
using Entities.Models.Response;

namespace Application.Modules.FeeHead.Handlers
{
    public class GetFeeHeadListProfileHandler(IFeeHead context) : IRequestHandler<GetFeeHeadListProfileQuery, Response>
    {
        private readonly IFeeHead _context = context;

        public async Task<Response> Handle(GetFeeHeadListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFeeHead_FeeHeadListProfile(request.Request);
            return result;
        }
    }
}
