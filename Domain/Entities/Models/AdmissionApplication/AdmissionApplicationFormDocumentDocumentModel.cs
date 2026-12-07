using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
namespace Entities.Models.AdmissionApplication
{
    public class AdmissionApplicationFormDocumentModel : CommonFields
    {

        /// <summary> Primary identifier of the document record. </summary>
        [JsonIgnore]
        public int Id { get; set; }

        /// <summary> Uploaded file associated with the form document. </summary>
        public IFormFile? File { get; set; }

        /// <summary> Name of the uploaded file.  </summary>
        public string? FileName { get; set; }

        /// <summary> FilePath of the uploaded file.  </summary>
        public string? FilePath { get; set; }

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
