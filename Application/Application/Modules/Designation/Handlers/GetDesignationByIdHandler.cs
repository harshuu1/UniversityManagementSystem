using MediatR;
using Interfaces;
using DTOs.Designation;
using Application.Modules.Designation.Queries;
using Entities.Models.Designation;

namespace Application.Modules.Designation.Handlers
{
    public class GetDesignationByIdHandler(IDesignation context, IFieldPermission fieldPermission) : IRequestHandler<GetDesignationByIdQuery, DesignationModel?>
    {
        private readonly IDesignation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<DesignationModel?> Handle(GetDesignationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetDesignationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "Designation");
            return item;
        }
    }
}
