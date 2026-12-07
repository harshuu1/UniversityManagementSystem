using DTOs.EmailTemplate;
using Entities.Models.EmailTemplate;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.EmailTemplate.Queries
{
   public class EmailTemplateQueries
    {
        // Get all EmailTemplates
        public sealed record GetAllTemplateQuery() : IRequest<IEnumerable<GetAllTemplateDTO>>;

        // Get all EmailTemplate (Server - side filteration)
        public sealed record GetAllTemplateByFilterQuery(Request Request) : IRequest<Response>;

        // Get EmailTemplate by ID
        public sealed record GetTemplateByIdQuery(int Id) : IRequest<EmailTemplateDTO>;
        public sealed record GetEmailTemplateUsageQuery(int EmailTemplateId): IRequest<int>;
        // Clears Header/Detail mappings for an Email Template (called after YES confirmation)
        public sealed record ClearEmailTemplateMappingsCommand(int EmailTemplateId) : IRequest;

    }
}
