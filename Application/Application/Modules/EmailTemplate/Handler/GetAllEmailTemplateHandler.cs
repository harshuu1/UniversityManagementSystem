using DTOs.EmailTemplate;
using Entities.Models.EmailTemplate;
using Interfaces;
using MediatR;
using static Application.Modules.EmailTemplate.Queries.EmailTemplateQueries;

namespace Application.Modules.EmailTemplate.Handler
{
    public class GetAllEmailTemplateHandler(IEmailTemplate repository) : IRequestHandler<GetAllTemplateQuery, IEnumerable<GetAllTemplateDTO>>
    {
        private readonly IEmailTemplate _repository = repository;

        public async Task<IEnumerable<GetAllTemplateDTO>> Handle(GetAllTemplateQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAll();
        }
    }
}
