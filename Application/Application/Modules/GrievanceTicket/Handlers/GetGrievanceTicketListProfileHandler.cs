using MediatR;
using Interfaces;
using Application.Modules.GrievanceTicket.Queries;
using Entities.Models.Response;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class GetGrievanceTicketListProfileHandler(IGrievanceTicket context) : IRequestHandler<GetGrievanceTicketListProfileQuery, Response>
    {
        private readonly IGrievanceTicket _context = context;

        public async Task<Response> Handle(GetGrievanceTicketListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetGrievanceTicket_GrievanceTicketListProfile(request.Request);
            return result;
        }
    }
}
