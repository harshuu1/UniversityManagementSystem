using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.TranscriptCertificate;
using DTOs.TranscriptCertificate;

namespace Interfaces
    {
    public interface ITranscriptCertificate
    {
        Task<Response>GetTranscriptCertificate(Request request);
        Task<List<TranscriptCertificateModel>> GetAllTranscriptCertificate();
        Task<TranscriptCertificateModel?> GetTranscriptCertificateById(Int32 id);
        Task<Response> GetTranscriptCertificate_TranscriptCertificateListProfile(Request request);
        Task<IEnumerable<TranscriptCertificateReferenceResponse>> GetTranscriptCertificateReferencesAsync(Int32 transcriptcertificateId);
        Task<CreationResponseModel<Int32>>CreateTranscriptCertificate(TranscriptCertificateModel transcriptcertificate);
        Task<CreationResponseModel<Int32>>UpdateTranscriptCertificate(TranscriptCertificateModel transcriptcertificate);
        Task<bool>DeleteTranscriptCertificate(Int32 id);
        Task<CreationResponseModel<Int32>>CreateTranscriptCertificateForm(TranscriptCertificateModel transcriptcertificate);
        Task<CreationResponseModel<Int32>>UpdateTranscriptCertificateForm(TranscriptCertificateModel transcriptcertificate);
    }
}
