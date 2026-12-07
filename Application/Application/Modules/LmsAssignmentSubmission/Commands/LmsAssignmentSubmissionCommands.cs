using Entities.Models.LmsAssignmentSubmission;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.LmsAssignmentSubmission.CardView;

namespace Application.Modules.LmsAssignmentSubmission.Commands
{
     public sealed record CreateLmsAssignmentSubmissionCommand(LmsAssignmentSubmissionModel LmsAssignmentSubmission) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLmsAssignmentSubmissionCommand(LmsAssignmentSubmissionModel LmsAssignmentSubmission) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteLmsAssignmentSubmissionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateLmsAssignmentSubmissionFormCommand(LmsAssignmentSubmissionCardViewProfileDTO lmsassignmentsubmission) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLmsAssignmentSubmissionFormCommand(LmsAssignmentSubmissionCardViewProfileDTO lmsassignmentsubmission) : IRequest<CreationResponseModel<Int32>>;
}
