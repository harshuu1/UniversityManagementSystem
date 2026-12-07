using MediatR;
using Interfaces;
using Entities.Models.AccreditationFramework;
using Application.Modules.AccreditationFramework.Queries;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class GetAllAccreditationFrameworksHandler(IAccreditationFramework context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAccreditationFrameworksQuery, IEnumerable<AccreditationFrameworkModel>>
    {
        private readonly IAccreditationFramework _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AccreditationFrameworkModel>> Handle(GetAllAccreditationFrameworksQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAccreditationFramework()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AccreditationFramework");
            return items;
        }
    }
}
