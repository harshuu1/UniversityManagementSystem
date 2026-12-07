using Entities.Models.AcademicSession;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AcademicSession.CardView;

namespace Application.Modules.AcademicSession.Commands
{
     public sealed record CreateAcademicSessionCommand(AcademicSessionModel AcademicSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicSessionCommand(AcademicSessionModel AcademicSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAcademicSessionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAcademicSessionFormCommand(AcademicSessionCardViewProfileDTO academicsession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicSessionFormCommand(AcademicSessionCardViewProfileDTO academicsession) : IRequest<CreationResponseModel<Int32>>;
}
