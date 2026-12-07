using MediatR;
using Interfaces;
using DTOs.TranscriptCertificate;
using Application.Modules.TranscriptCertificate.Queries;
using Entities.Models.TranscriptCertificate;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class GetTranscriptCertificateByIdHandler(ITranscriptCertificate context, IFieldPermission fieldPermission) : IRequestHandler<GetTranscriptCertificateByIdQuery, TranscriptCertificateModel?>
    {
        private readonly ITranscriptCertificate _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<TranscriptCertificateModel?> Handle(GetTranscriptCertificateByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetTranscriptCertificateById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "TranscriptCertificate");
            return item;
        }
    }
}
