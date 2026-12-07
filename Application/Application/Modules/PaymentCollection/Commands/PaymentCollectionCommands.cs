using Entities.Models.PaymentCollection;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PaymentCollection.CardView;

namespace Application.Modules.PaymentCollection.Commands
{
     public sealed record CreatePaymentCollectionCommand(PaymentCollectionModel PaymentCollection) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePaymentCollectionCommand(PaymentCollectionModel PaymentCollection) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePaymentCollectionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePaymentCollectionFormCommand(PaymentCollectionCardViewProfileDTO paymentcollection) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePaymentCollectionFormCommand(PaymentCollectionCardViewProfileDTO paymentcollection) : IRequest<CreationResponseModel<Int32>>;
}
