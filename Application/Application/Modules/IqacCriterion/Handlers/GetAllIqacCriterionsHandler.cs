using MediatR;
using Interfaces;
using Entities.Models.IqacCriterion;
using Application.Modules.IqacCriterion.Queries;

namespace Application.Modules.IqacCriterion.Handlers
{
    public class GetAllIqacCriterionsHandler(IIqacCriterion context, IFieldPermission fieldPermission) : IRequestHandler<GetAllIqacCriterionsQuery, IEnumerable<IqacCriterionModel>>
    {
        private readonly IIqacCriterion _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<IqacCriterionModel>> Handle(GetAllIqacCriterionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllIqacCriterion()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "IqacCriterion");
            return items;
        }
    }
}
