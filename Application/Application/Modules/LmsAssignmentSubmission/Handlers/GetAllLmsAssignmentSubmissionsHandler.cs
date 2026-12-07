using MediatR;
using Interfaces;
using Entities.Models.LmsAssignmentSubmission;
using Application.Modules.LmsAssignmentSubmission.Queries;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class GetAllLmsAssignmentSubmissionsHandler(ILmsAssignmentSubmission context, IFieldPermission fieldPermission) : IRequestHandler<GetAllLmsAssignmentSubmissionsQuery, IEnumerable<LmsAssignmentSubmissionModel>>
    {
        private readonly ILmsAssignmentSubmission _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<LmsAssignmentSubmissionModel>> Handle(GetAllLmsAssignmentSubmissionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllLmsAssignmentSubmission()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "LmsAssignmentSubmission");
            return items;
        }
    }
}
