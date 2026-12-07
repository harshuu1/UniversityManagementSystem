using Entities.Models.AlumniProfile;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AlumniProfile.CardView;

namespace Application.Modules.AlumniProfile.Commands
{
     public sealed record CreateAlumniProfileCommand(AlumniProfileModel AlumniProfile) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAlumniProfileCommand(AlumniProfileModel AlumniProfile) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAlumniProfileCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAlumniProfileFormCommand(AlumniProfileCardViewProfileDTO alumniprofile) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAlumniProfileFormCommand(AlumniProfileCardViewProfileDTO alumniprofile) : IRequest<CreationResponseModel<Int32>>;
}
