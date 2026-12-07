using MediatR;
using Interfaces;
using Entities.Models.TransportPass;
using Application.Modules.TransportPass.Queries;

namespace Application.Modules.TransportPass.Handlers
{
    public class GetAllTransportPasssHandler(ITransportPass context, IFieldPermission fieldPermission) : IRequestHandler<GetAllTransportPasssQuery, IEnumerable<TransportPassModel>>
    {
        private readonly ITransportPass _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<TransportPassModel>> Handle(GetAllTransportPasssQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllTransportPass()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "TransportPass");
            return items;
        }
    }
}
