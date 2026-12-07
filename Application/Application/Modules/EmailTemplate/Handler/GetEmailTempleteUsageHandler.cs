using Interfaces;
using MediatR;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;

namespace Application.Modules.EmailTemplate.Handler
{
    public class GetEmailTemplateUsageHandler(IEmailTemplate repo) : IRequestHandler<GetEmailTemplateUsageQuery, int>
    {
        private readonly IEmailTemplate _repo = repo;

        public async Task<int> Handle(GetEmailTemplateUsageQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetUsage(request.EmailTemplateId);
        }
    }
}
