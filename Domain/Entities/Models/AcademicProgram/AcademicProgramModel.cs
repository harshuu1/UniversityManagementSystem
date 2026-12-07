using System;
using System.Collections.Generic;

namespace Entities.Models.AcademicProgram
{
    /// <summary>
    /// Represents the data model for AcademicProgram entity.
    /// </summary>
    public class AcademicProgramModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Programcode text value.
        /// </summary>
        public string Programcode { get; set; }

        /// <summary>
        /// Gets or sets the Programname text value.
        /// </summary>
        public string Programname { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Degreelevel text value.
        /// </summary>
        public string Degreelevel { get; set; }

        /// <summary>
        /// Gets or sets the Durationsemesters value.
        /// </summary>
        public int Durationsemesters { get; set; }

        /// <summary>
        /// Gets or sets the Totalcreditsrequired value.
        /// </summary>
        public int Totalcreditsrequired { get; set; }

        /// <summary>
        /// Gets or sets the Minattendancepercent decimal value.
        /// </summary>
        public decimal Minattendancepercent { get; set; }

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
    /// Represents the reference response model for AcademicProgram entity with related data and hierarchical information.
    /// </summary>
    public class AcademicProgramReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AcademicProgram identifier.
        /// </summary>
        public Int32 AcademicProgramId { get; set; }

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
        /// Gets or sets the comma-separated names from AcademicProgram.
        /// </summary>
      public string AcademicProgramNames { get; set; }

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
