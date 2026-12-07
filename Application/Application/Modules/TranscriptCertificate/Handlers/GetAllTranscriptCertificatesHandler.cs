using MediatR;
using Interfaces;
using Entities.Models.TranscriptCertificate;
using Application.Modules.TranscriptCertificate.Queries;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class GetAllTranscriptCertificatesHandler(ITranscriptCertificate context, IFieldPermission fieldPermission) : IRequestHandler<GetAllTranscriptCertificatesQuery, IEnumerable<TranscriptCertificateModel>>
    {
        private readonly ITranscriptCertificate _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<TranscriptCertificateModel>> Handle(GetAllTranscriptCertificatesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllTranscriptCertificate()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "TranscriptCertificate");
            return items;
        }
    }
}
