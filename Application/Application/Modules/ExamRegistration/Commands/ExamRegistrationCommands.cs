using Entities.Models.ExamRegistration;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ExamRegistration.CardView;

namespace Application.Modules.ExamRegistration.Commands
{
     public sealed record CreateExamRegistrationCommand(ExamRegistrationModel ExamRegistration) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamRegistrationCommand(ExamRegistrationModel ExamRegistration) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteExamRegistrationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateExamRegistrationFormCommand(ExamRegistrationCardViewProfileDTO examregistration) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateExamRegistrationFormCommand(ExamRegistrationCardViewProfileDTO examregistration) : IRequest<CreationResponseModel<Int32>>;
}
