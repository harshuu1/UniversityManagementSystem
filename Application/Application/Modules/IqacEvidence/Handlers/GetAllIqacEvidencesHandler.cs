using MediatR;
using Interfaces;
using Entities.Models.IqacEvidence;
using Application.Modules.IqacEvidence.Queries;

namespace Application.Modules.IqacEvidence.Handlers
{
    public class GetAllIqacEvidencesHandler(IIqacEvidence context, IFieldPermission fieldPermission) : IRequestHandler<GetAllIqacEvidencesQuery, IEnumerable<IqacEvidenceModel>>
    {
        private readonly IIqacEvidence _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<IqacEvidenceModel>> Handle(GetAllIqacEvidencesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllIqacEvidence()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "IqacEvidence");
            return items;
        }
    }
}
