using MediatR;
using Interfaces;
using DTOs.IqacCriterion;
using Application.Modules.IqacCriterion.Queries;
using Entities.Models.IqacCriterion;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class GetIqacCriterionByIdHandler(IIqacCriterion context, IFieldPermission fieldPermission) : IRequestHandler<GetIqacCriterionByIdQuery, IqacCriterionModel?>
    {
        private readonly IIqacCriterion _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IqacCriterionModel?> Handle(GetIqacCriterionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetIqacCriterionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "IqacCriterion");
            return item;
        }
    }
}
