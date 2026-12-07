using MediatR;
using Interfaces;
using Entities.Models.ScholarshipAward;
using Application.Modules.ScholarshipAward.Queries;

namespace Application.Modules.ScholarshipAward.Handlers
{
    public class GetAllScholarshipAwardsHandler(IScholarshipAward context, IFieldPermission fieldPermission) : IRequestHandler<GetAllScholarshipAwardsQuery, IEnumerable<ScholarshipAwardModel>>
    {
        private readonly IScholarshipAward _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ScholarshipAwardModel>> Handle(GetAllScholarshipAwardsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllScholarshipAward()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ScholarshipAward");
            return items;
        }
    }
}
