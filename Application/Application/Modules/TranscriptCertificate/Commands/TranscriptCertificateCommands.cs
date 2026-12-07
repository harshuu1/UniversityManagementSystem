using Entities.Models.TranscriptCertificate;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.TranscriptCertificate.CardView;

namespace Application.Modules.TranscriptCertificate.Commands
{
     public sealed record CreateTranscriptCertificateCommand(TranscriptCertificateModel TranscriptCertificate) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTranscriptCertificateCommand(TranscriptCertificateModel TranscriptCertificate) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteTranscriptCertificateCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateTranscriptCertificateFormCommand(TranscriptCertificateCardViewProfileDTO transcriptcertificate) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTranscriptCertificateFormCommand(TranscriptCertificateCardViewProfileDTO transcriptcertificate) : IRequest<CreationResponseModel<Int32>>;
}
