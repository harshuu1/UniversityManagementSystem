using MediatR;
using Interfaces;
using DTOs.ResearchProject;
using Application.Modules.ResearchProject.Queries;
using Entities.Models.ResearchProject;

namespace Application.Modules.ResearchProject.Handlers
{
    public class GetResearchProjectByIdHandler(IResearchProject context, IFieldPermission fieldPermission) : IRequestHandler<GetResearchProjectByIdQuery, ResearchProjectModel?>
    {
        private readonly IResearchProject _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ResearchProjectModel?> Handle(GetResearchProjectByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetResearchProjectById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ResearchProject");
            return item;
        }
    }
}
