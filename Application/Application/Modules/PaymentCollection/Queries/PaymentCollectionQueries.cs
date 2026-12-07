using DTOs.PaymentCollection;
using Entities.Models.PaymentCollection;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PaymentCollection.Queries
{
     public sealed record GetAllPaymentCollectionsQuery() : IRequest<IEnumerable<PaymentCollectionModel>>;
     public sealed record GetPaymentCollectionByIdQuery(Int32 Id) : IRequest<PaymentCollectionModel?>;
     public sealed record GetPaymentCollectionQuery(Request Request) : IRequest<Response>;
     public sealed record GetPaymentCollectionListProfileQuery(Request Request) : IRequest<Response>;
}
