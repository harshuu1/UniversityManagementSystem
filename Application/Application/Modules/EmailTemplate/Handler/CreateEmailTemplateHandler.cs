using AutoMapper;
using Entities.Models.EmailTemplate;
using Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;
using static Application.Modules.EmailTemplate.Commands.EmailTemplateCommands;

namespace Application.Modules.EmailTemplate.Handler
{
    public class CreateEmailTemplateHandler(IEmailTemplate repository, IMapper mapper) : IRequestHandler<CreateTemplateCommand, int>
    {
        private readonly IEmailTemplate _repository = repository;
        private readonly IMapper _mapper = mapper;

        public async Task<int> Handle(CreateTemplateCommand request, CancellationToken cancellationToken)
        {

            if (await _repository.IsEmailTemplateExistsAsync(request.EmailTemplate.Name, 0))
            {
                throw new ValidationException(
                    $"Email Template with name '{request.EmailTemplate.Name}' already exists."
                );
            }

            var emailtemplate = _mapper.Map<EmailTemplateModel>(request.EmailTemplate);
    
            emailtemplate.HeaderTableId = emailtemplate.HeaderTableId > 0 ? emailtemplate.HeaderTableId : null;
            emailtemplate.HeaderQueryId = emailtemplate.HeaderQueryId > 0 ? emailtemplate.HeaderQueryId : null;

            if (emailtemplate.HeaderQueryId.HasValue)
            {
                emailtemplate.HeaderTableId = null;
            }
            else
            {
                emailtemplate.HeaderQueryId = null;
            }
            return await _repository.Create(emailtemplate);
        }
    }
}
