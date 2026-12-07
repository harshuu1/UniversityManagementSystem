using MediatR;
using Interfaces;
using Entities.Models.Campus;
using Application.Modules.Campus.Queries;

namespace Application.Modules.Campus.Handlers
{
    public class GetAllCampussHandler(ICampus context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCampussQuery, IEnumerable<CampusModel>>
    {
        private readonly ICampus _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CampusModel>> Handle(GetAllCampussQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCampus()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "Campus");
            return items;
        }
    }
}
