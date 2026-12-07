using Interfaces;
using MediatR;
using static Application.Modules.EmailTemplate.Commands.EmailTemplateCommands;

namespace Application.Modules.EmailTemplate.Handler
{
    public class DeleteEmailTemplateHandler(IEmailTemplate repository) : IRequestHandler<DeleteTemplateCommand, bool>
    {
        private readonly IEmailTemplate _repository = repository;

        public async Task<bool> Handle(DeleteTemplateCommand request, CancellationToken cancellationToken)
        {
            return await _repository.Delete(request.Id);
        }
    }
}
