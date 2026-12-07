using Entities.Models.StudentProfile;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.StudentProfile.CardView;

namespace Application.Modules.StudentProfile.Commands
{
     public sealed record CreateStudentProfileCommand(StudentProfileModel StudentProfile) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateStudentProfileCommand(StudentProfileModel StudentProfile) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteStudentProfileCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateStudentProfileFormCommand(StudentProfileCardViewProfileDTO studentprofile) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateStudentProfileFormCommand(StudentProfileCardViewProfileDTO studentprofile) : IRequest<CreationResponseModel<Int32>>;
}
