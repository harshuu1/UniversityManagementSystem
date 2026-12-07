using DTOs.FeeInvoice;
using Entities.Models.FeeInvoice;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FeeInvoice.Queries
{
     public sealed record GetAllFeeInvoicesQuery() : IRequest<IEnumerable<FeeInvoiceModel>>;
     public sealed record GetFeeInvoiceByIdQuery(Int32 Id) : IRequest<FeeInvoiceModel?>;
     public sealed record GetFeeInvoiceQuery(Request Request) : IRequest<Response>;
     public sealed record GetFeeInvoiceListProfileQuery(Request Request) : IRequest<Response>;
}
