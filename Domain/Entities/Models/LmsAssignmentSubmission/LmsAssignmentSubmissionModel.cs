using System;
using System.Collections.Generic;

namespace Entities.Models.LmsAssignmentSubmission
{
    /// <summary>
    /// Represents the data model for LmsAssignmentSubmission entity.
    /// </summary>
    public class LmsAssignmentSubmissionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Submissionref text value.
        /// </summary>
        public string Submissionref { get; set; }

        /// <summary>
        /// Gets or sets the Lmscoursecontentid identifier from LmsCourseContent.
        /// </summary>
        public Int32 Lmscoursecontentid { get; set; }

        /// <summary>
        /// Gets or sets the Lmscoursecontentid display value from LmsCourseContent.
        /// </summary>
        public string? Lmscoursecontentid_LmsCourseContent { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Submittedat date/time value.
        /// </summary>
        public DateTime Submittedat { get; set; }

        /// <summary>
        /// Gets or sets the Marksawarded decimal value.
        /// </summary>
        public decimal? Marksawarded { get; set; }

        /// <summary>
        /// Gets or sets the Evaluationstatus text value.
        /// </summary>
        public string Evaluationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for LmsAssignmentSubmission entity with related data and hierarchical information.
    /// </summary>
    public class LmsAssignmentSubmissionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the LmsAssignmentSubmission identifier.
        /// </summary>
        public Int32 LmsAssignmentSubmissionId { get; set; }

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
        /// Gets or sets the comma-separated names from LmsAssignmentSubmission.
        /// </summary>
      public string LmsAssignmentSubmissionNames { get; set; }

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
