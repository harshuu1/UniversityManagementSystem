using Entities.Models.Response;
using Interfaces;
using MediatR;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;

namespace Application.Modules.EmailTemplate.Handler
{
    public class GetEmailTemplatesHandler(IEmailTemplate repository) : IRequestHandler<GetAllTemplateByFilterQuery, Response>
    {
        private readonly IEmailTemplate _repository = repository;

        public async Task<Response> Handle(GetAllTemplateByFilterQuery request, CancellationToken cancellationToken)
        {
            var response = await _repository.GetPagedListAsync(request.Request);
            return response;
        }
    }
}
