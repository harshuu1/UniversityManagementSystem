using Entities.Models.FeeInvoiceLine;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FeeInvoiceLine.CardView;

namespace Application.Modules.FeeInvoiceLine.Commands
{
     public sealed record CreateFeeInvoiceLineCommand(FeeInvoiceLineModel FeeInvoiceLine) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeInvoiceLineCommand(FeeInvoiceLineModel FeeInvoiceLine) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFeeInvoiceLineCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFeeInvoiceLineFormCommand(FeeInvoiceLineCardViewProfileDTO feeinvoiceline) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeInvoiceLineFormCommand(FeeInvoiceLineCardViewProfileDTO feeinvoiceline) : IRequest<CreationResponseModel<Int32>>;
}
