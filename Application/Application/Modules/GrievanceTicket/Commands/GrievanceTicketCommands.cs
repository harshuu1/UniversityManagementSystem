using Entities.Models.GrievanceTicket;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.GrievanceTicket.CardView;

namespace Application.Modules.GrievanceTicket.Commands
{
     public sealed record CreateGrievanceTicketCommand(GrievanceTicketModel GrievanceTicket) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateGrievanceTicketCommand(GrievanceTicketModel GrievanceTicket) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteGrievanceTicketCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateGrievanceTicketFormCommand(GrievanceTicketCardViewProfileDTO grievanceticket) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateGrievanceTicketFormCommand(GrievanceTicketCardViewProfileDTO grievanceticket) : IRequest<CreationResponseModel<Int32>>;
}
