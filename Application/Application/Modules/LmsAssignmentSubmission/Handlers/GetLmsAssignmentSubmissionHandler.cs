using MediatR;
using Interfaces;
using Application.Modules.LmsAssignmentSubmission.Queries;
using Entities.Models.Response;

namespace Application.Modules.LmsAssignmentSubmission.Handlers
{
    public class GetLmsAssignmentSubmissionHandler(ILmsAssignmentSubmission context) : IRequestHandler<GetLmsAssignmentSubmissionQuery, Response>
    {
        private readonly ILmsAssignmentSubmission _context = context;

        public async Task<Response> Handle(GetLmsAssignmentSubmissionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetLmsAssignmentSubmission(request.Request);
            return result;
        }
    }
}
