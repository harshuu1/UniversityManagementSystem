using MediatR;
using Interfaces;
using Entities.Models.University;
using Application.Modules.University.Queries;

namespace Application.Modules.University.Handlers
{
    public class GetAllUniversitysHandler(IUniversity context, IFieldPermission fieldPermission) : IRequestHandler<GetAllUniversitysQuery, IEnumerable<UniversityModel>>
    {
        private readonly IUniversity _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<UniversityModel>> Handle(GetAllUniversitysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllUniversity()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "University");
            return items;
        }
    }
}
