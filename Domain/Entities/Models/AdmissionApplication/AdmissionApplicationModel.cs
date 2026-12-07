using System;
using System.Collections.Generic;

namespace Entities.Models.AdmissionApplication
{
    /// <summary>
    /// Represents the data model for AdmissionApplication entity.
    /// </summary>
    public class AdmissionApplicationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Applicationnumber text value.
        /// </summary>
        public string Applicationnumber { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Admissionsessionid identifier from AdmissionSession.
        /// </summary>
        public Int32 Admissionsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Admissionsessionid display value from AdmissionSession.
        /// </summary>
        public string? Admissionsessionid_AdmissionSession { get; set; }

        /// <summary>
        /// Gets or sets the Programid identifier from AcademicProgram.
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Gets or sets the Programid display value from AcademicProgram.
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Gets or sets the Applicantname text value.
        /// </summary>
        public string Applicantname { get; set; }

        /// <summary>
        /// Gets or sets the Applicantemail text value.
        /// </summary>
        public string Applicantemail { get; set; }

        /// <summary>
        /// Gets or sets the Phonenumber text value.
        /// </summary>
        public string Phonenumber { get; set; }

        /// <summary>
        /// Gets or sets the Admissioncategory text value.
        /// </summary>
        public string Admissioncategory { get; set; }

        /// <summary>
        /// Gets or sets the Qualifyingpercent decimal value.
        /// </summary>
        public decimal Qualifyingpercent { get; set; }

        /// <summary>
        /// Gets or sets the Entrancescore decimal value.
        /// </summary>
        public decimal Entrancescore { get; set; }

        /// <summary>
        /// Gets or sets the Compositemeritscore decimal value.
        /// </summary>
        public decimal? Compositemeritscore { get; set; }

        /// <summary>
        /// Gets or sets the Meritrank value.
        /// </summary>
        public int? Meritrank { get; set; }

        /// <summary>
        /// Gets or sets the ApplicantSignature signature as byte array.
        /// </summary>
        public byte[]? ApplicantSignature { get; set; }

        /// <summary>
        /// Gets the ApplicantSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? ApplicantSignatureBase64 => ApplicantSignature != null 
            ? $"data:image/png;base64,{Convert.ToBase64String(ApplicantSignature)}" 
            : null;

        /// <summary>
        /// Gets or sets the Applicationfeepaid boolean value.
        /// </summary>
        public bool Applicationfeepaid { get; set; }

        /// <summary>
        /// Gets or sets the Documentsverified boolean value.
        /// </summary>
        public bool Documentsverified { get; set; }

        /// <summary>
        /// Gets or sets the Seatallocated boolean value.
        /// </summary>
        public bool Seatallocated { get; set; }

        /// <summary>
        /// Gets or sets the Workflowstatus text value.
        /// </summary>
        public string Workflowstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for AdmissionApplication entity with related data and hierarchical information.
    /// </summary>
    public class AdmissionApplicationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AdmissionApplication identifier.
        /// </summary>
        public Int32 AdmissionApplicationId { get; set; }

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
        /// Gets or sets the comma-separated names from AdmissionApplication.
        /// </summary>
      public string AdmissionApplicationNames { get; set; }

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
