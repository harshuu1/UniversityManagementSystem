using Interfaces;
using MediatR;
using Application.Modules.EmailTemplate.Commands;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;

namespace Application.Modules.EmailTemplate.Handler
{
    public class ClearEmailTemplateMappingsHandler(IEmailTemplate repo) : IRequestHandler<ClearEmailTemplateMappingsCommand>
    {
        private readonly IEmailTemplate _repo = repo;

        public async Task Handle(ClearEmailTemplateMappingsCommand request, CancellationToken cancellationToken)
        {
            await _repo.ClearMappings(request.EmailTemplateId);
        }
    }
}
