using MediatR;
using Interfaces;
using DTOs.AccreditationFramework;
using Application.Modules.AccreditationFramework.Queries;
using Entities.Models.AccreditationFramework;

namespace Application.Modules.AccreditationFramework.Handlers
{
    public class GetAccreditationFrameworkByIdHandler(IAccreditationFramework context, IFieldPermission fieldPermission) : IRequestHandler<GetAccreditationFrameworkByIdQuery, AccreditationFrameworkModel?>
    {
        private readonly IAccreditationFramework _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AccreditationFrameworkModel?> Handle(GetAccreditationFrameworkByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAccreditationFrameworkById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AccreditationFramework");
            return item;
        }
    }
}
