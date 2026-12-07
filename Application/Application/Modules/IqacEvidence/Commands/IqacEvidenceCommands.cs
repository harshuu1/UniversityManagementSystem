using Entities.Models.IqacEvidence;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.IqacEvidence.CardView;

namespace Application.Modules.IqacEvidence.Commands
{
     public sealed record CreateIqacEvidenceCommand(IqacEvidenceModel IqacEvidence) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateIqacEvidenceCommand(IqacEvidenceModel IqacEvidence) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteIqacEvidenceCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateIqacEvidenceFormCommand(IqacEvidenceCardViewProfileDTO iqacevidence) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateIqacEvidenceFormCommand(IqacEvidenceCardViewProfileDTO iqacevidence) : IRequest<CreationResponseModel<Int32>>;
}
