using MediatR;
using Interfaces;
using DTOs.ResearchPublication;
using Application.Modules.ResearchPublication.Queries;
using Entities.Models.ResearchPublication;

namespace Application.Modules.ResearchPublication.Handlers
{
    public class GetResearchPublicationByIdHandler(IResearchPublication context, IFieldPermission fieldPermission) : IRequestHandler<GetResearchPublicationByIdQuery, ResearchPublicationModel?>
    {
        private readonly IResearchPublication _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ResearchPublicationModel?> Handle(GetResearchPublicationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetResearchPublicationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ResearchPublication");
            return item;
        }
    }
}
