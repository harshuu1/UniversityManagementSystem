using System;
using System.Collections.Generic;

namespace Entities.Models.ExamRegistration
{
    /// <summary>
    /// Represents the data model for ExamRegistration entity.
    /// </summary>
    public class ExamRegistrationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Hallticketno text value.
        /// </summary>
        public string Hallticketno { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Examsessionid identifier from ExamSession.
        /// </summary>
        public Int32 Examsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Examsessionid display value from ExamSession.
        /// </summary>
        public string? Examsessionid_ExamSession { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Examcenterid identifier from RoomVenue.
        /// </summary>
        public Int32 Examcenterid { get; set; }

        /// <summary>
        /// Gets or sets the Examcenterid display value from RoomVenue.
        /// </summary>
        public string? Examcenterid_RoomVenue { get; set; }

        /// <summary>
        /// Gets or sets the Seatnumber text value.
        /// </summary>
        public string Seatnumber { get; set; }

        /// <summary>
        /// Gets or sets the Isattendanceeligible boolean value.
        /// </summary>
        public bool Isattendanceeligible { get; set; }

        /// <summary>
        /// Gets or sets the Isfeecleared boolean value.
        /// </summary>
        public bool Isfeecleared { get; set; }

        /// <summary>
        /// Gets or sets the Hallticketbarcode barcode value.
        /// </summary>
        public string? Hallticketbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Registrationstatus text value.
        /// </summary>
        public string Registrationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ExamRegistration entity with related data and hierarchical information.
    /// </summary>
    public class ExamRegistrationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ExamRegistration identifier.
        /// </summary>
        public Int32 ExamRegistrationId { get; set; }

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
        /// Gets or sets the comma-separated names from ExamRegistration.
        /// </summary>
      public string ExamRegistrationNames { get; set; }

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
