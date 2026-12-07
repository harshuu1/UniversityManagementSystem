using System;
using System.Collections.Generic;

namespace Entities.Models.StudentDocument
{
    /// <summary>
    /// Represents the data model for StudentDocument entity.
    /// </summary>
    public class StudentDocumentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Documentref text value.
        /// </summary>
        public string Documentref { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Documenttype text value.
        /// </summary>
        public string Documenttype { get; set; }

        /// <summary>
        /// Gets or sets the Versionno text value.
        /// </summary>
        public string Versionno { get; set; }

        /// <summary>
        /// Gets or sets the Verificationstatus text value.
        /// </summary>
        public string Verificationstatus { get; set; }

        /// <summary>
        /// Gets or sets the Documenturl value.
        /// </summary>
        public string? Documenturl { get; set; }
        /// <summary>
        /// Gets or sets the Documenturl values from .
        /// </summary>
        public string? Documenturl_ { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for StudentDocument entity with related data and hierarchical information.
    /// </summary>
    public class StudentDocumentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the StudentDocument identifier.
        /// </summary>
        public Int32 StudentDocumentId { get; set; }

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
        /// Gets or sets the comma-separated names from StudentDocument.
        /// </summary>
      public string StudentDocumentNames { get; set; }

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
