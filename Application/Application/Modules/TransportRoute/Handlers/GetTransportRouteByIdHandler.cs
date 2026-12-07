using MediatR;
using Interfaces;
using DTOs.TransportRoute;
using Application.Modules.TransportRoute.Queries;
using Entities.Models.TransportRoute;

namespace Application.Modules.TransportRoute.Handlers
{
    public class GetTransportRouteByIdHandler(ITransportRoute context, IFieldPermission fieldPermission) : IRequestHandler<GetTransportRouteByIdQuery, TransportRouteModel?>
    {
        private readonly ITransportRoute _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<TransportRouteModel?> Handle(GetTransportRouteByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetTransportRouteById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "TransportRoute");
            return item;
        }
    }
}
