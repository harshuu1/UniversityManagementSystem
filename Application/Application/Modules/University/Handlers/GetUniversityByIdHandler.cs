using MediatR;
using Interfaces;
using DTOs.University;
using Application.Modules.University.Queries;
using Entities.Models.University;

namespace Application.Modules.University.Handlers
{
    public class GetUniversityByIdHandler(IUniversity context, IFieldPermission fieldPermission) : IRequestHandler<GetUniversityByIdQuery, UniversityModel?>
    {
        private readonly IUniversity _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<UniversityModel?> Handle(GetUniversityByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetUniversityById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "University");
            return item;
        }
    }
}
