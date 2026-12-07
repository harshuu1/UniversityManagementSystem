using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;

namespace Entities.Models.Document
{
    public class DocumentModel : CommonFields
    {
        /// <summary> 
        /// The unique id of the document.
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the uploaded file associated with the document.
        /// </summary>
        [JsonIgnore]
        public IFormFile? File { get; set; } // Make nullable/optional

        /// <summary>
        /// Gets or sets the stored file name of the document.
        /// </summary>
        public string? FileName { get; set; }

        /// <summary>
        /// Gets or sets the display name of the document.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the document.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the physical storage path of the document file.
        /// </summary>
        public string? FilePath { get; set; }
        public int? UPDATEDBY { get; set; }
        public DateTime UPDATEDDATE { get; set; }
    }
}
