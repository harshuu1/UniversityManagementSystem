using MediatR;
using Interfaces;
using DTOs.ScholarshipScheme;
using Application.Modules.ScholarshipScheme.Queries;
using Entities.Models.ScholarshipScheme;

namespace Application.Modules.ScholarshipScheme.Handlers
{
    public class GetScholarshipSchemeByIdHandler(IScholarshipScheme context, IFieldPermission fieldPermission) : IRequestHandler<GetScholarshipSchemeByIdQuery, ScholarshipSchemeModel?>
    {
        private readonly IScholarshipScheme _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ScholarshipSchemeModel?> Handle(GetScholarshipSchemeByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetScholarshipSchemeById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ScholarshipScheme");
            return item;
        }
    }
}
