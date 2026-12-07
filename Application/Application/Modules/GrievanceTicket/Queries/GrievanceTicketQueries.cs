using DTOs.GrievanceTicket;
using Entities.Models.GrievanceTicket;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.GrievanceTicket.Queries
{
     public sealed record GetAllGrievanceTicketsQuery() : IRequest<IEnumerable<GrievanceTicketModel>>;
     public sealed record GetGrievanceTicketByIdQuery(Int32 Id) : IRequest<GrievanceTicketModel?>;
     public sealed record GetGrievanceTicketQuery(Request Request) : IRequest<Response>;
     public sealed record GetGrievanceTicketListProfileQuery(Request Request) : IRequest<Response>;
}
