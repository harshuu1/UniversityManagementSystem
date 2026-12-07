using MediatR;
using Interfaces;
using Entities.Models.Designation;
using Application.Modules.Designation.Queries;

namespace Application.Modules.Designation.Handlers
{
    public class GetAllDesignationsHandler(IDesignation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllDesignationsQuery, IEnumerable<DesignationModel>>
    {
        private readonly IDesignation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<DesignationModel>> Handle(GetAllDesignationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllDesignation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "Designation");
            return items;
        }
    }
}
