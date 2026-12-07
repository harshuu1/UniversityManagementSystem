using System;
using System.Collections.Generic;

namespace Entities.Models.AcademicCouncilMeeting
{
    /// <summary>
    /// Represents the data model for AcademicCouncilMeeting entity.
    /// </summary>
    public class AcademicCouncilMeetingModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Meetingcode text value.
        /// </summary>
        public string Meetingcode { get; set; }

        /// <summary>
        /// Gets or sets the Universityid identifier from University.
        /// </summary>
        public Int32 Universityid { get; set; }

        /// <summary>
        /// Gets or sets the Universityid display value from University.
        /// </summary>
        public string? Universityid_University { get; set; }

        /// <summary>
        /// Gets or sets the Bodytype text value.
        /// </summary>
        public string Bodytype { get; set; }

        /// <summary>
        /// Gets or sets the Meetingdate date/time value.
        /// </summary>
        public DateOnly Meetingdate { get; set; }

        /// <summary>
        /// Gets or sets the Agendasummary rich text content / color value.
        /// </summary>
        public string Agendasummary { get; set; }

        /// <summary>
        /// Gets or sets the Resolutionspassed rich text content / color value.
        /// </summary>
        public string? Resolutionspassed { get; set; }

        /// <summary>
        /// Gets or sets the Meetingstatus text value.
        /// </summary>
        public string Meetingstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for AcademicCouncilMeeting entity with related data and hierarchical information.
    /// </summary>
    public class AcademicCouncilMeetingReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AcademicCouncilMeeting identifier.
        /// </summary>
        public Int32 AcademicCouncilMeetingId { get; set; }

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
        /// Gets or sets the comma-separated names from AcademicCouncilMeeting.
        /// </summary>
      public string AcademicCouncilMeetingNames { get; set; }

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
