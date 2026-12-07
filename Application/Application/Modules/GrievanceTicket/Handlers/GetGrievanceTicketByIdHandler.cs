using MediatR;
using Interfaces;
using DTOs.GrievanceTicket;
using Application.Modules.GrievanceTicket.Queries;
using Entities.Models.GrievanceTicket;

namespace Application.Modules.GrievanceTicket.Handlers
{
    public class GetGrievanceTicketByIdHandler(IGrievanceTicket context, IFieldPermission fieldPermission) : IRequestHandler<GetGrievanceTicketByIdQuery, GrievanceTicketModel?>
    {
        private readonly IGrievanceTicket _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<GrievanceTicketModel?> Handle(GetGrievanceTicketByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetGrievanceTicketById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "GrievanceTicket");
            return item;
        }
    }
}
