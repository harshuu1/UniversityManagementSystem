using Entities.Models.AcademicSubject;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AcademicSubject.CardView;

namespace Application.Modules.AcademicSubject.Commands
{
     public sealed record CreateAcademicSubjectCommand(AcademicSubjectModel AcademicSubject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicSubjectCommand(AcademicSubjectModel AcademicSubject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAcademicSubjectCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAcademicSubjectFormCommand(AcademicSubjectCardViewProfileDTO academicsubject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAcademicSubjectFormCommand(AcademicSubjectCardViewProfileDTO academicsubject) : IRequest<CreationResponseModel<Int32>>;
}
