using MediatR;
using Interfaces;
using DTOs.TransportPass;
using Application.Modules.TransportPass.Queries;
using Entities.Models.TransportPass;

namespace Application.Modules.TransportPass.Handlers
{
    public class GetTransportPassByIdHandler(ITransportPass context, IFieldPermission fieldPermission) : IRequestHandler<GetTransportPassByIdQuery, TransportPassModel?>
    {
        private readonly ITransportPass _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<TransportPassModel?> Handle(GetTransportPassByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetTransportPassById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "TransportPass");
            return item;
        }
    }
}
