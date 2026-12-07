using Entities.Models.Campus;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.Campus.CardView;

namespace Application.Modules.Campus.Commands
{
     public sealed record CreateCampusCommand(CampusModel Campus) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCampusCommand(CampusModel Campus) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCampusCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCampusFormCommand(CampusCardViewProfileDTO campus) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCampusFormCommand(CampusCardViewProfileDTO campus) : IRequest<CreationResponseModel<Int32>>;
}
