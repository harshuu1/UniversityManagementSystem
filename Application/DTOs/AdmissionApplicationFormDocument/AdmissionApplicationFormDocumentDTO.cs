using Microsoft.AspNetCore.Http;

namespace DTOs.AdmissionApplicationFormDocument
{
    public class AdmissionApplicationFormDocumentDTO
    {
        /// <summary> Primary identifier of the document record. </summary>
        public int Id { get; set; }

        /// <summary> Uploaded file associated with the form document. </summary>
        public IFormFile? File { get; set; }

        /// <summary> Name of the uploaded file.  </summary>
        public string? FileName { get; set; }

        /// <summary> Display name or title of the document. </summary>
        public string? Name { get; set; }

        /// <summary> Description of the document. </summary>
        public string? Description { get; set; }

        /// /// <summary> Identifier of the form to which this document belongs. </summary>
        public int? FormId { get; set; }

        /// <summary> Identifier of the document type or reference document. </summary>
        public int? DocumentId { get; set; }

    }
}
