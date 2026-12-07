using Entities.Models.TransportPass;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.TransportPass.CardView;

namespace Application.Modules.TransportPass.Commands
{
     public sealed record CreateTransportPassCommand(TransportPassModel TransportPass) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTransportPassCommand(TransportPassModel TransportPass) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteTransportPassCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateTransportPassFormCommand(TransportPassCardViewProfileDTO transportpass) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTransportPassFormCommand(TransportPassCardViewProfileDTO transportpass) : IRequest<CreationResponseModel<Int32>>;
}
