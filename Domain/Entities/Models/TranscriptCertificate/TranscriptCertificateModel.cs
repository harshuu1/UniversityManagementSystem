using System;
using System.Collections.Generic;

namespace Entities.Models.TranscriptCertificate
{
    /// <summary>
    /// Represents the data model for TranscriptCertificate entity.
    /// </summary>
    public class TranscriptCertificateModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Certificateno text value.
        /// </summary>
        public string Certificateno { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Certificatetype text value.
        /// </summary>
        public string Certificatetype { get; set; }

        /// <summary>
        /// Gets or sets the Finalcgpa decimal value.
        /// </summary>
        public decimal Finalcgpa { get; set; }

        /// <summary>
        /// Gets or sets the Issuedate date/time value.
        /// </summary>
        public DateOnly Issuedate { get; set; }

        /// <summary>
        /// Gets or sets the Verificationbarcode barcode value.
        /// </summary>
        public string? Verificationbarcode { get; set; }

        /// <summary>
        /// Gets or sets the RegistrarSignature signature as byte array.
        /// </summary>
        public byte[]? RegistrarSignature { get; set; }

        /// <summary>
        /// Gets the RegistrarSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? RegistrarSignatureBase64 => RegistrarSignature != null 
            ? $"data:image/png;base64,{Convert.ToBase64String(RegistrarSignature)}" 
            : null;

        /// <summary>
        /// Gets or sets the Verificationstatus text value.
        /// </summary>
        public string Verificationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for TranscriptCertificate entity with related data and hierarchical information.
    /// </summary>
    public class TranscriptCertificateReferenceResponse
    {

        /// <summary>
        /// Gets or sets the TranscriptCertificate identifier.
        /// </summary>
        public Int32 TranscriptCertificateId { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier for hierarchical relationships.
        /// </summary>
       public Int32 ParentIdColumn { get; set; }

        /// <summary>
        /// Gets or sets the list of document names associated with this entity.
        /// </summary>
       public List<string> DocumentName { get; set; } = new();

        /// <summary>
        /// Gets or sets a value indicating whether this is a parent table.
        /// </summary>
       public bool IsParentTable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this entity has child references.
        /// </summary>
       public bool HasChildReferences { get; set; }

        /// <summary>
        /// Gets or sets the list of child table names.
        /// </summary>
       public List<string> ChildTableNames { get; set; } = new();

        /// <summary>
        /// Gets or sets the comma-separated names from .
        /// </summary>
      public string Names { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from TranscriptCertificate.
        /// </summary>
      public string TranscriptCertificateNames { get; set; }

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their associated name lists.
        /// </summary>
       public Dictionary<string, List<string>> NamesByTable { get; set; } = new();

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their additional item counts.
        /// </summary>
       public Dictionary<string, int> MoreCountByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the list of parent field names
        /// </summary>
       public Dictionary<string, List<string>> ParentFieldByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the display column name
        /// </summary>
       public Dictionary<string, string> DisplayColumnByTable { get; set; }
    }
}
