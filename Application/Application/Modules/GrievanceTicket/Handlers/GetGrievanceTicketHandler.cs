using MediatR;
using Interfaces;
using Application.Modules.GrievanceTicket.Queries;
using Entities.Models.Response;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class GetGrievanceTicketHandler(IGrievanceTicket context) : IRequestHandler<GetGrievanceTicketQuery, Response>
    {
        private readonly IGrievanceTicket _context = context;

        public async Task<Response> Handle(GetGrievanceTicketQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetGrievanceTicket(request.Request);
            return result;
        }
    }
}
