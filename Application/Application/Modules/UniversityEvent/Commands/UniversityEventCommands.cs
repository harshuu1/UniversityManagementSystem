using Entities.Models.UniversityEvent;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.UniversityEvent.CardView;

namespace Application.Modules.UniversityEvent.Commands
{
     public sealed record CreateUniversityEventCommand(UniversityEventModel UniversityEvent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateUniversityEventCommand(UniversityEventModel UniversityEvent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteUniversityEventCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateUniversityEventFormCommand(UniversityEventCardViewProfileDTO universityevent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateUniversityEventFormCommand(UniversityEventCardViewProfileDTO universityevent) : IRequest<CreationResponseModel<Int32>>;
}
