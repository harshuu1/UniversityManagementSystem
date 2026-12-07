using MediatR;
using Interfaces;
using Application.Modules.TranscriptCertificate.Queries;
using Entities.Models.Response;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class GetTranscriptCertificateHandler(ITranscriptCertificate context) : IRequestHandler<GetTranscriptCertificateQuery, Response>
    {
        private readonly ITranscriptCertificate _context = context;

        public async Task<Response> Handle(GetTranscriptCertificateQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTranscriptCertificate(request.Request);
            return result;
        }
    }
}
