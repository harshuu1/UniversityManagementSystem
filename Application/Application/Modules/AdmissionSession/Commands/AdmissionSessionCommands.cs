using Entities.Models.AdmissionSession;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AdmissionSession.CardView;

namespace Application.Modules.AdmissionSession.Commands
{
     public sealed record CreateAdmissionSessionCommand(AdmissionSessionModel AdmissionSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAdmissionSessionCommand(AdmissionSessionModel AdmissionSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAdmissionSessionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAdmissionSessionFormCommand(AdmissionSessionCardViewProfileDTO admissionsession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAdmissionSessionFormCommand(AdmissionSessionCardViewProfileDTO admissionsession) : IRequest<CreationResponseModel<Int32>>;
}
