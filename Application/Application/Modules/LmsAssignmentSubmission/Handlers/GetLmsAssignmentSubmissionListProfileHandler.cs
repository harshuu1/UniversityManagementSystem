using MediatR;
using Interfaces;
using Application.Modules.LmsAssignmentSubmission.Queries;
using Entities.Models.Response;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class GetLmsAssignmentSubmissionListProfileHandler(ILmsAssignmentSubmission context) : IRequestHandler<GetLmsAssignmentSubmissionListProfileQuery, Response>
    {
        private readonly ILmsAssignmentSubmission _context = context;

        public async Task<Response> Handle(GetLmsAssignmentSubmissionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLmsAssignmentSubmission_LmsAssignmentSubmissionListProfile(request.Request);
            return result;
        }
    }
}
