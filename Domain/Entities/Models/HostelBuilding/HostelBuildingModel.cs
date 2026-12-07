using System;
using System.Collections.Generic;

namespace Entities.Models.HostelBuilding
{
    /// <summary>
    /// Represents the data model for HostelBuilding entity.
    /// </summary>
    public class HostelBuildingModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Hostelcode text value.
        /// </summary>
        public string Hostelcode { get; set; }

        /// <summary>
        /// Gets or sets the Hostelname text value.
        /// </summary>
        public string Hostelname { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Hosteltype text value.
        /// </summary>
        public string Hosteltype { get; set; }

        /// <summary>
        /// Gets or sets the Totalrooms value.
        /// </summary>
        public int Totalrooms { get; set; }

        /// <summary>
        /// Gets or sets the Totalbeds value.
        /// </summary>
        public int Totalbeds { get; set; }

        /// <summary>
        /// Gets or sets the Wardenname text value.
        /// </summary>
        public string Wardenname { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HostelBuilding entity with related data and hierarchical information.
    /// </summary>
    public class HostelBuildingReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HostelBuilding identifier.
        /// </summary>
        public Int32 HostelBuildingId { get; set; }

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
        /// Gets or sets the comma-separated names from HostelBuilding.
        /// </summary>
      public string HostelBuildingNames { get; set; }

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
