using MediatR;
using Interfaces;
using Entities.Models.GrievanceTicket;
using Application.Modules.GrievanceTicket.Queries;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class GetAllGrievanceTicketsHandler(IGrievanceTicket context, IFieldPermission fieldPermission) : IRequestHandler<GetAllGrievanceTicketsQuery, IEnumerable<GrievanceTicketModel>>
    {
        private readonly IGrievanceTicket _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<GrievanceTicketModel>> Handle(GetAllGrievanceTicketsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllGrievanceTicket()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "GrievanceTicket");
            return items;
        }
    }
}
