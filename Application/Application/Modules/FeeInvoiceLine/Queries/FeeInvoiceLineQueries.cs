using DTOs.FeeInvoiceLine;
using Entities.Models.FeeInvoiceLine;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FeeInvoiceLine.Queries
{
     public sealed record GetAllFeeInvoiceLinesQuery() : IRequest<IEnumerable<FeeInvoiceLineModel>>;
     public sealed record GetFeeInvoiceLineByIdQuery(Int32 Id) : IRequest<FeeInvoiceLineModel?>;
     public sealed record GetFeeInvoiceLineQuery(Request Request) : IRequest<Response>;
     public sealed record GetFeeInvoiceLineListProfileQuery(Request Request) : IRequest<Response>;
}
