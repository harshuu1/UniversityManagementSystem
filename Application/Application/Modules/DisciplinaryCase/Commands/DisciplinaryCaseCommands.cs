using Entities.Models.DisciplinaryCase;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.DisciplinaryCase.CardView;

namespace Application.Modules.DisciplinaryCase.Commands
{
     public sealed record CreateDisciplinaryCaseCommand(DisciplinaryCaseModel DisciplinaryCase) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDisciplinaryCaseCommand(DisciplinaryCaseModel DisciplinaryCase) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteDisciplinaryCaseCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateDisciplinaryCaseFormCommand(DisciplinaryCaseCardViewProfileDTO disciplinarycase) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDisciplinaryCaseFormCommand(DisciplinaryCaseCardViewProfileDTO disciplinarycase) : IRequest<CreationResponseModel<Int32>>;
}
