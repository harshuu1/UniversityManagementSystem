using Entities.Models.Curriculum;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.Curriculum.CardView;

namespace Application.Modules.Curriculum.Commands
{
     public sealed record CreateCurriculumCommand(CurriculumModel Curriculum) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCurriculumCommand(CurriculumModel Curriculum) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCurriculumCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCurriculumFormCommand(CurriculumCardViewProfileDTO curriculum) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCurriculumFormCommand(CurriculumCardViewProfileDTO curriculum) : IRequest<CreationResponseModel<Int32>>;
}
