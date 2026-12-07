using MediatR;
using Interfaces;
using DTOs.ScholarshipAward;
using Application.Modules.ScholarshipAward.Queries;
using Entities.Models.ScholarshipAward;

namespace Application.Modules.ScholarshipAward.Handlers
{
    public class GetScholarshipAwardByIdHandler(IScholarshipAward context, IFieldPermission fieldPermission) : IRequestHandler<GetScholarshipAwardByIdQuery, ScholarshipAwardModel?>
    {
        private readonly IScholarshipAward _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ScholarshipAwardModel?> Handle(GetScholarshipAwardByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetScholarshipAwardById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ScholarshipAward");
            return item;
        }
    }
}
