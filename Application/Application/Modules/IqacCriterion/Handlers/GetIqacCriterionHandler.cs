using MediatR;
using Interfaces;
using Application.Modules.IqacCriterion.Queries;
using Entities.Models.Response;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class GetIqacCriterionHandler(IIqacCriterion context) : IRequestHandler<GetIqacCriterionQuery, Response>
    {
        private readonly IIqacCriterion _context = context;

        public async Task<Response> Handle(GetIqacCriterionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetIqacCriterion(request.Request);
            return result;
        }
    }
}
