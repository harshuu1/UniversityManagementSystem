using Entities.Models.AdmissionApplication;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AdmissionApplication.CardView;

namespace Application.Modules.AdmissionApplication.Commands
{
     public sealed record CreateAdmissionApplicationCommand(AdmissionApplicationModel AdmissionApplication) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAdmissionApplicationCommand(AdmissionApplicationModel AdmissionApplication) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAdmissionApplicationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAdmissionApplicationFormCommand(AdmissionApplicationCardViewProfileDTO admissionapplication) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAdmissionApplicationFormCommand(AdmissionApplicationCardViewProfileDTO admissionapplication) : IRequest<CreationResponseModel<Int32>>;
}
