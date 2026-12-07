using System;
using System.Collections.Generic;

namespace Entities.Models.ClassTimetable
{
    /// <summary>
    /// Represents the data model for ClassTimetable entity.
    /// </summary>
    public class ClassTimetableModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Slotcode text value.
        /// </summary>
        public string Slotcode { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Programid identifier from AcademicProgram.
        /// </summary>
        public Int32 Programid { get; set; }

        /// <summary>
        /// Gets or sets the Programid display value from AcademicProgram.
        /// </summary>
        public string? Programid_AcademicProgram { get; set; }

        /// <summary>
        /// Gets or sets the Semesternumber value.
        /// </summary>
        public int Semesternumber { get; set; }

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
        /// Gets or sets the Roomvenueid identifier from RoomVenue.
        /// </summary>
        public Int32 Roomvenueid { get; set; }

        /// <summary>
        /// Gets or sets the Roomvenueid display value from RoomVenue.
        /// </summary>
        public string? Roomvenueid_RoomVenue { get; set; }

        /// <summary>
        /// Gets or sets the Dayofweek text value.
        /// </summary>
        public string Dayofweek { get; set; }

        /// <summary>
        /// Gets or sets the Starttime date/time value.
        /// </summary>
        public TimeSpan Starttime { get; set; }

        /// <summary>
        /// Gets or sets the Sessionduration date/time value.
        /// </summary>
        public TimeSpan Sessionduration { get; set; }

        /// <summary>
        /// Gets or sets the Ispublished boolean value.
        /// </summary>
        public bool Ispublished { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ClassTimetable entity with related data and hierarchical information.
    /// </summary>
    public class ClassTimetableReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ClassTimetable identifier.
        /// </summary>
        public Int32 ClassTimetableId { get; set; }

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
        /// Gets or sets the comma-separated names from ClassTimetable.
        /// </summary>
      public string ClassTimetableNames { get; set; }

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
