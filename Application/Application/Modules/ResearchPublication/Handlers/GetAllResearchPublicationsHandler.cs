using MediatR;
using Interfaces;
using Entities.Models.ResearchPublication;
using Application.Modules.ResearchPublication.Queries;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class GetAllResearchPublicationsHandler(IResearchPublication context, IFieldPermission fieldPermission) : IRequestHandler<GetAllResearchPublicationsQuery, IEnumerable<ResearchPublicationModel>>
    {
        private readonly IResearchPublication _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ResearchPublicationModel>> Handle(GetAllResearchPublicationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllResearchPublication()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ResearchPublication");
            return items;
        }
    }
}
