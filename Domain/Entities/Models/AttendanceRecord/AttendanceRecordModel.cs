using System;
using System.Collections.Generic;

namespace Entities.Models.AttendanceRecord
{
    /// <summary>
    /// Represents the data model for AttendanceRecord entity.
    /// </summary>
    public class AttendanceRecordModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Attendancecode text value.
        /// </summary>
        public string Attendancecode { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid identifier from AcademicSubject.
        /// </summary>
        public Int32 Subjectid { get; set; }

        /// <summary>
        /// Gets or sets the Subjectid display value from AcademicSubject.
        /// </summary>
        public string? Subjectid_AcademicSubject { get; set; }

        /// <summary>
        /// Gets or sets the Facultyid identifier from FacultyMember.
        /// </summary>
        public Int32 Facultyid { get; set; }

        /// <summary>
        /// Gets or sets the Facultyid display value from FacultyMember.
        /// </summary>
        public string? Facultyid_FacultyMember { get; set; }

        /// <summary>
        /// Gets or sets the Sessiondate date/time value.
        /// </summary>
        public DateOnly Sessiondate { get; set; }

        /// <summary>
        /// Gets or sets the Conductedclasses decimal value.
        /// </summary>
        public decimal Conductedclasses { get; set; }

        /// <summary>
        /// Gets or sets the Attendedclasses decimal value.
        /// </summary>
        public decimal Attendedclasses { get; set; }

        /// <summary>
        /// Gets or sets the Attendancepercent decimal value.
        /// </summary>
        public decimal? Attendancepercent { get; set; }

        /// <summary>
        /// Gets or sets the Capturesource text value.
        /// </summary>
        public string Capturesource { get; set; }

        /// <summary>
        /// Gets or sets the Shortagealert boolean value.
        /// </summary>
        public bool Shortagealert { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for AttendanceRecord entity with related data and hierarchical information.
    /// </summary>
    public class AttendanceRecordReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AttendanceRecord identifier.
        /// </summary>
        public Int32 AttendanceRecordId { get; set; }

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
        /// Gets or sets the comma-separated names from AttendanceRecord.
        /// </summary>
      public string AttendanceRecordNames { get; set; }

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
