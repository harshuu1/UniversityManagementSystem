using DTOs.LmsAssignmentSubmission;
using Entities.Models.LmsAssignmentSubmission;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.LmsAssignmentSubmission.Queries
{
     public sealed record GetAllLmsAssignmentSubmissionsQuery() : IRequest<IEnumerable<LmsAssignmentSubmissionModel>>;
     public sealed record GetLmsAssignmentSubmissionByIdQuery(Int32 Id) : IRequest<LmsAssignmentSubmissionModel?>;
     public sealed record GetLmsAssignmentSubmissionQuery(Request Request) : IRequest<Response>;
     public sealed record GetLmsAssignmentSubmissionListProfileQuery(Request Request) : IRequest<Response>;
}
