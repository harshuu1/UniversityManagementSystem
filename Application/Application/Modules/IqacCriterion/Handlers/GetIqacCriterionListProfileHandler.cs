using MediatR;
using Interfaces;
using Application.Modules.IqacCriterion.Queries;
using Entities.Models.Response;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class GetIqacCriterionListProfileHandler(IIqacCriterion context) : IRequestHandler<GetIqacCriterionListProfileQuery, Response>
    {
        private readonly IIqacCriterion _context = context;

        public async Task<Response> Handle(GetIqacCriterionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetIqacCriterion_IqacCriterionListProfile(request.Request);
            return result;
        }
    }
}
