using MediatR;
using Interfaces;
using DTOs.LmsAssignmentSubmission;
using Application.Modules.LmsAssignmentSubmission.Queries;
using Entities.Models.LmsAssignmentSubmission;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class GetLmsAssignmentSubmissionByIdHandler(ILmsAssignmentSubmission context, IFieldPermission fieldPermission) : IRequestHandler<GetLmsAssignmentSubmissionByIdQuery, LmsAssignmentSubmissionModel?>
    {
        private readonly ILmsAssignmentSubmission _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<LmsAssignmentSubmissionModel?> Handle(GetLmsAssignmentSubmissionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetLmsAssignmentSubmissionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "LmsAssignmentSubmission");
            return item;
        }
    }
}
