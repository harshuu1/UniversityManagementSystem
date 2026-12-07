using MediatR;
using Interfaces;
using DTOs.Campus;
using Application.Modules.Campus.Queries;
using Entities.Models.Campus;

namespace Application.Modules.Campus.Handlers
{
    public class GetCampusByIdHandler(ICampus context, IFieldPermission fieldPermission) : IRequestHandler<GetCampusByIdQuery, CampusModel?>
    {
        private readonly ICampus _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<CampusModel?> Handle(GetCampusByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetCampusById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "Campus");
            return item;
        }
    }
}
