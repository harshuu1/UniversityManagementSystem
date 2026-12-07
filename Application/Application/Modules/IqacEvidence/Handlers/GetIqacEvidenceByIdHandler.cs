using MediatR;
using Interfaces;
using DTOs.IqacEvidence;
using Application.Modules.IqacEvidence.Queries;
using Entities.Models.IqacEvidence;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class GetIqacEvidenceByIdHandler(IIqacEvidence context, IFieldPermission fieldPermission) : IRequestHandler<GetIqacEvidenceByIdQuery, IqacEvidenceModel?>
    {
        private readonly IIqacEvidence _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IqacEvidenceModel?> Handle(GetIqacEvidenceByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetIqacEvidenceById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "IqacEvidence");
            return item;
        }
    }
}
