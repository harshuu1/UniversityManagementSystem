using Entities.Models.FeeStructure;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FeeStructure.CardView;

namespace Application.Modules.FeeStructure.Commands
{
     public sealed record CreateFeeStructureCommand(FeeStructureModel FeeStructure) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeStructureCommand(FeeStructureModel FeeStructure) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFeeStructureCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFeeStructureFormCommand(FeeStructureCardViewProfileDTO feestructure) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFeeStructureFormCommand(FeeStructureCardViewProfileDTO feestructure) : IRequest<CreationResponseModel<Int32>>;
}
