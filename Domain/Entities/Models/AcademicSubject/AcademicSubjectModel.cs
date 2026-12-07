using System;
using System.Collections.Generic;

namespace Entities.Models.AcademicSubject
{
    /// <summary>
    /// Represents the data model for AcademicSubject entity.
    /// </summary>
    public class AcademicSubjectModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Coursecode text value.
        /// </summary>
        public string Coursecode { get; set; }

        /// <summary>
        /// Gets or sets the Subjectname text value.
        /// </summary>
        public string Subjectname { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Subjecttype text value.
        /// </summary>
        public string Subjecttype { get; set; }

        /// <summary>
        /// Gets or sets the Credits decimal value.
        /// </summary>
        public decimal Credits { get; set; }

        /// <summary>
        /// Gets or sets the Maxinternalmarks decimal value.
        /// </summary>
        public decimal Maxinternalmarks { get; set; }

        /// <summary>
        /// Gets or sets the Maxexternalmarks decimal value.
        /// </summary>
        public decimal Maxexternalmarks { get; set; }

        /// <summary>
        /// Gets or sets the Passingmarks decimal value.
        /// </summary>
        public decimal Passingmarks { get; set; }

        /// <summary>
        /// Gets or sets the Iselective boolean value.
        /// </summary>
        public bool Iselective { get; set; }

        /// <summary>
        /// Gets or sets the Isactive boolean value.
        /// </summary>
        public bool Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for AcademicSubject entity with related data and hierarchical information.
    /// </summary>
    public class AcademicSubjectReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AcademicSubject identifier.
        /// </summary>
        public Int32 AcademicSubjectId { get; set; }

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
        /// Gets or sets the comma-separated names from AcademicSubject.
        /// </summary>
      public string AcademicSubjectNames { get; set; }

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
