using Entities.Models.IqacCriterion;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.IqacCriterion.CardView;

namespace Application.Modules.IqacCriterion.Commands
{
     public sealed record CreateIqacCriterionCommand(IqacCriterionModel IqacCriterion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateIqacCriterionCommand(IqacCriterionModel IqacCriterion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteIqacCriterionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateIqacCriterionFormCommand(IqacCriterionCardViewProfileDTO iqaccriterion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateIqacCriterionFormCommand(IqacCriterionCardViewProfileDTO iqaccriterion) : IRequest<CreationResponseModel<Int32>>;
}
