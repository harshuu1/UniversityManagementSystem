using MediatR;
using Interfaces;
using Entities.Models.TransportRoute;
using Application.Modules.TransportRoute.Queries;

namespace Application.Modules.TransportRoute.Handlers
{
    public class GetAllTransportRoutesHandler(ITransportRoute context, IFieldPermission fieldPermission) : IRequestHandler<GetAllTransportRoutesQuery, IEnumerable<TransportRouteModel>>
    {
        private readonly ITransportRoute _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<TransportRouteModel>> Handle(GetAllTransportRoutesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllTransportRoute()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "TransportRoute");
            return items;
        }
    }
}
