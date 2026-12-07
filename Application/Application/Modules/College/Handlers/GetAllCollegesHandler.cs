using MediatR;
using Interfaces;
using Entities.Models.College;
using Application.Modules.College.Queries;

namespace Application.Modules.College.Handlers
{
    public class GetAllCollegesHandler(ICollege context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCollegesQuery, IEnumerable<CollegeModel>>
    {
        private readonly ICollege _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CollegeModel>> Handle(GetAllCollegesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCollege()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "College");
            return items;
        }
    }
}
