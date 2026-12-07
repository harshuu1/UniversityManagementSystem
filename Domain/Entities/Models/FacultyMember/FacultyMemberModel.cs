using System;
using System.Collections.Generic;

namespace Entities.Models.FacultyMember
{
    /// <summary>
    /// Represents the data model for FacultyMember entity.
    /// </summary>
    public class FacultyMemberModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Facultycode text value.
        /// </summary>
        public string Facultycode { get; set; }

        /// <summary>
        /// Gets or sets the Fullname text value.
        /// </summary>
        public string Fullname { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Designationid identifier from Designation.
        /// </summary>
        public Int32 Designationid { get; set; }

        /// <summary>
        /// Gets or sets the Designationid display value from Designation.
        /// </summary>
        public string? Designationid_Designation { get; set; }

        /// <summary>
        /// Gets or sets the Highestqualification text value.
        /// </summary>
        public string Highestqualification { get; set; }

        /// <summary>
        /// Gets or sets the Email text value.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the Weeklyteachinghours decimal value.
        /// </summary>
        public decimal Weeklyteachinghours { get; set; }

        /// <summary>
        /// Gets or sets the Assignedsubjects values from AcademicSubject.
        /// </summary>
        public string? Assignedsubjects_AcademicSubject { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Assignedsubjects from AcademicSubject.
        /// </summary>
        public string? Assignedsubjects_AcademicSubjectIds { get; set; }

        /// <summary>
        /// Gets or sets the Publicationscount value.
        /// </summary>
        public int? Publicationscount { get; set; }

        /// <summary>
        /// Gets or sets the Appraisalrating rating value.
        /// </summary>
        public int? Appraisalrating { get; set; }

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
    /// Represents the reference response model for FacultyMember entity with related data and hierarchical information.
    /// </summary>
    public class FacultyMemberReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FacultyMember identifier.
        /// </summary>
        public Int32 FacultyMemberId { get; set; }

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
        /// Gets or sets the comma-separated names from FacultyMember.
        /// </summary>
      public string FacultyMemberNames { get; set; }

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
