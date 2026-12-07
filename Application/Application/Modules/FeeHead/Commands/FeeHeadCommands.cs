using Entities.Models.FeeHead;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FeeHead.CardView;

namespace Application.Modules.FeeHead.Commands
{
     public sealed record CreateFeeHeadCommand(FeeHeadModel FeeHead) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeHeadCommand(FeeHeadModel FeeHead) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFeeHeadCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFeeHeadFormCommand(FeeHeadCardViewProfileDTO feehead) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeHeadFormCommand(FeeHeadCardViewProfileDTO feehead) : IRequest<CreationResponseModel<Int32>>;
}
