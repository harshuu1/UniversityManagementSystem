using Entities.Models.University;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.University.CardView;

namespace Application.Modules.University.Commands
{
     public sealed record CreateUniversityCommand(UniversityModel University) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateUniversityCommand(UniversityModel University) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteUniversityCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateUniversityFormCommand(UniversityCardViewProfileDTO university) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateUniversityFormCommand(UniversityCardViewProfileDTO university) : IRequest<CreationResponseModel<Int32>>;
}
