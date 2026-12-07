using DTOs.TranscriptCertificate;
using Entities.Models.TranscriptCertificate;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.TranscriptCertificate.Queries
{
     public sealed record GetAllTranscriptCertificatesQuery() : IRequest<IEnumerable<TranscriptCertificateModel>>;
     public sealed record GetTranscriptCertificateByIdQuery(Int32 Id) : IRequest<TranscriptCertificateModel?>;
     public sealed record GetTranscriptCertificateQuery(Request Request) : IRequest<Response>;
     public sealed record GetTranscriptCertificateListProfileQuery(Request Request) : IRequest<Response>;
}
