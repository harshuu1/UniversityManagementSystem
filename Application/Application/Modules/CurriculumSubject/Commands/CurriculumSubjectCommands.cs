using Entities.Models.CurriculumSubject;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.CurriculumSubject.CardView;

namespace Application.Modules.CurriculumSubject.Commands
{
     public sealed record CreateCurriculumSubjectCommand(CurriculumSubjectModel CurriculumSubject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCurriculumSubjectCommand(CurriculumSubjectModel CurriculumSubject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCurriculumSubjectCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCurriculumSubjectFormCommand(CurriculumSubjectCardViewProfileDTO curriculumsubject) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCurriculumSubjectFormCommand(CurriculumSubjectCardViewProfileDTO curriculumsubject) : IRequest<CreationResponseModel<Int32>>;
}
