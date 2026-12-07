using MediatR;
using Interfaces;
using Application.Modules.TranscriptCertificate.Queries;
using Entities.Models.Response;

namespace Application.Modules.TranscriptCertificate.Handlers
{
    public class GetTranscriptCertificateListProfileHandler(ITranscriptCertificate context) : IRequestHandler<GetTranscriptCertificateListProfileQuery, Response>
    {
        private readonly ITranscriptCertificate _context = context;

        public async Task<Response> Handle(GetTranscriptCertificateListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTranscriptCertificate_TranscriptCertificateListProfile(request.Request);
            return result;
        }
    }
}
