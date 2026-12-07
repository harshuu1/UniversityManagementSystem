using MediatR;
using Interfaces;
using Entities.Models.ScholarshipScheme;
using Application.Modules.ScholarshipScheme.Queries;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class GetAllScholarshipSchemesHandler(IScholarshipScheme context, IFieldPermission fieldPermission) : IRequestHandler<GetAllScholarshipSchemesQuery, IEnumerable<ScholarshipSchemeModel>>
    {
        private readonly IScholarshipScheme _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ScholarshipSchemeModel>> Handle(GetAllScholarshipSchemesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllScholarshipScheme()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ScholarshipScheme");
            return items;
        }
    }
}
