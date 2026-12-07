using Entities.Models.LmsCourseContent;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.LmsCourseContent.CardView;

namespace Application.Modules.LmsCourseContent.Commands
{
     public sealed record CreateLmsCourseContentCommand(LmsCourseContentModel LmsCourseContent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLmsCourseContentCommand(LmsCourseContentModel LmsCourseContent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteLmsCourseContentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateLmsCourseContentFormCommand(LmsCourseContentCardViewProfileDTO lmscoursecontent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateLmsCourseContentFormCommand(LmsCourseContentCardViewProfileDTO lmscoursecontent) : IRequest<CreationResponseModel<Int32>>;
}
