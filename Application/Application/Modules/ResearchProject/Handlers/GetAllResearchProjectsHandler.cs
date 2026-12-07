using MediatR;
using Interfaces;
using Entities.Models.ResearchProject;
using Application.Modules.ResearchProject.Queries;

namespace Application.Modules.ResearchProject.Handlers
{
    public class GetAllResearchProjectsHandler(IResearchProject context, IFieldPermission fieldPermission) : IRequestHandler<GetAllResearchProjectsQuery, IEnumerable<ResearchProjectModel>>
    {
        private readonly IResearchProject _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ResearchProjectModel>> Handle(GetAllResearchProjectsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllResearchProject()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ResearchProject");
            return items;
        }
    }
}
