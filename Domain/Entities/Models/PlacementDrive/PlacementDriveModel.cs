using System;
using System.Collections.Generic;

namespace Entities.Models.PlacementDrive
{
    /// <summary>
    /// Represents the data model for PlacementDrive entity.
    /// </summary>
    public class PlacementDriveModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Drivecode text value.
        /// </summary>
        public string Drivecode { get; set; }

        /// <summary>
        /// Gets or sets the Recruiterid identifier from RecruiterCompany.
        /// </summary>
        public Int32 Recruiterid { get; set; }

        /// <summary>
        /// Gets or sets the Recruiterid display value from RecruiterCompany.
        /// </summary>
        public string? Recruiterid_RecruiterCompany { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid identifier from AcademicSession.
        /// </summary>
        public Int32 Academicsessionid { get; set; }

        /// <summary>
        /// Gets or sets the Academicsessionid display value from AcademicSession.
        /// </summary>
        public string? Academicsessionid_AcademicSession { get; set; }

        /// <summary>
        /// Gets or sets the Jobroletitle text value.
        /// </summary>
        public string Jobroletitle { get; set; }

        /// <summary>
        /// Gets or sets the Packagelpa decimal value.
        /// </summary>
        public decimal Packagelpa { get; set; }

        /// <summary>
        /// Gets or sets the Mincgpacutoff decimal value.
        /// </summary>
        public decimal Mincgpacutoff { get; set; }

        /// <summary>
        /// Gets or sets the Cgpabandrange minimum range value.
        /// </summary>
        public decimal? CgpabandrangeMin { get; set; }

        /// <summary>
        /// Gets or sets the Cgpabandrange maximum range value.
        /// </summary>
        public decimal? CgpabandrangeMax { get; set; }

        /// <summary>
        /// Gets or sets the Eligibleprograms values from AcademicProgram.
        /// </summary>
        public string? Eligibleprograms_AcademicProgram { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Eligibleprograms from AcademicProgram.
        /// </summary>
        public string? Eligibleprograms_AcademicProgramIds { get; set; }

        /// <summary>
        /// Gets or sets the Drivedate date/time value.
        /// </summary>
        public DateOnly Drivedate { get; set; }

        /// <summary>
        /// Gets or sets the Drivestatus text value.
        /// </summary>
        public string Drivestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PlacementDrive entity with related data and hierarchical information.
    /// </summary>
    public class PlacementDriveReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PlacementDrive identifier.
        /// </summary>
        public Int32 PlacementDriveId { get; set; }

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
        /// Gets or sets the comma-separated names from PlacementDrive.
        /// </summary>
      public string PlacementDriveNames { get; set; }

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
