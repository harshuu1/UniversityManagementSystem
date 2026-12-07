using System;
using System.Collections.Generic;

namespace Entities.Models.HostelRoomAllocation
{
    /// <summary>
    /// Represents the data model for HostelRoomAllocation entity.
    /// </summary>
    public class HostelRoomAllocationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Allocationcode text value.
        /// </summary>
        public string Allocationcode { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Hostelbuildingid identifier from HostelBuilding.
        /// </summary>
        public Int32 Hostelbuildingid { get; set; }

        /// <summary>
        /// Gets or sets the Hostelbuildingid display value from HostelBuilding.
        /// </summary>
        public string? Hostelbuildingid_HostelBuilding { get; set; }

        /// <summary>
        /// Gets or sets the Roomnumber text value.
        /// </summary>
        public string Roomnumber { get; set; }

        /// <summary>
        /// Gets or sets the Bednumber text value.
        /// </summary>
        public string Bednumber { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Annualhostelfee money value.
        /// </summary>
        public decimal Annualhostelfee { get; set; }

        /// <summary>
        /// Gets or sets the Moveindate date/time value.
        /// </summary>
        public DateOnly Moveindate { get; set; }

        /// <summary>
        /// Gets or sets the Allocationstatus text value.
        /// </summary>
        public string Allocationstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HostelRoomAllocation entity with related data and hierarchical information.
    /// </summary>
    public class HostelRoomAllocationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HostelRoomAllocation identifier.
        /// </summary>
        public Int32 HostelRoomAllocationId { get; set; }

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
        /// Gets or sets the comma-separated names from HostelRoomAllocation.
        /// </summary>
      public string HostelRoomAllocationNames { get; set; }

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
