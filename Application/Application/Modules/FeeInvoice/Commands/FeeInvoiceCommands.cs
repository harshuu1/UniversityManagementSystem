using Entities.Models.FeeInvoice;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FeeInvoice.CardView;

namespace Application.Modules.FeeInvoice.Commands
{
     public sealed record CreateFeeInvoiceCommand(FeeInvoiceModel FeeInvoice) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeInvoiceCommand(FeeInvoiceModel FeeInvoice) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFeeInvoiceCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFeeInvoiceFormCommand(FeeInvoiceCardViewProfileDTO feeinvoice) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeInvoiceFormCommand(FeeInvoiceCardViewProfileDTO feeinvoice) : IRequest<CreationResponseModel<Int32>>;
}
