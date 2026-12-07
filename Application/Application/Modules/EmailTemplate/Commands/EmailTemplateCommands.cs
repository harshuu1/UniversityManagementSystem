using DTOs.EmailTemplate;
using Entities.Models.EmailTemplate;
using MediatR;

namespace Application.Modules.EmailTemplate.Commands
{
    public class EmailTemplateCommands
    {
        // Create EmaiTemplate
        public sealed record CreateTemplateCommand(EmailTemplateDTO EmailTemplate) : IRequest<int>;

        // Update EmailTemplate by ID
        public sealed record UpdateTemplateCommand(EmailTemplateDTO EmailTemplate) : IRequest<bool>;

        // Delete EmailTemplate By ID.
        public sealed record DeleteTemplateCommand(int Id) : IRequest<bool>;
    }
}
