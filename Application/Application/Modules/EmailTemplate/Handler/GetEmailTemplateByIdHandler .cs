using DTOs.EmailTemplate;
using Entities.Models.EmailTemplate;
using Interfaces;
using MediatR;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;

namespace Application.Modules.EmailTemplate.Handler
{
    public class GetEmailTemplateByIdHandler(IEmailTemplate repository) : IRequestHandler<GetTemplateByIdQuery, EmailTemplateDTO?>
    {
        private readonly IEmailTemplate _repository = repository;

        public async Task<EmailTemplateDTO?> Handle(GetTemplateByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetById(request.Id);
        }
    }
}
