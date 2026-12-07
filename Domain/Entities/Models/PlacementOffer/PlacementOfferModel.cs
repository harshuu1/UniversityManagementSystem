using System;
using System.Collections.Generic;

namespace Entities.Models.PlacementOffer
{
    /// <summary>
    /// Represents the data model for PlacementOffer entity.
    /// </summary>
    public class PlacementOfferModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Offercode text value.
        /// </summary>
        public string Offercode { get; set; }

        /// <summary>
        /// Gets or sets the Placementdriveid identifier from PlacementDrive.
        /// </summary>
        public Int32 Placementdriveid { get; set; }

        /// <summary>
        /// Gets or sets the Placementdriveid display value from PlacementDrive.
        /// </summary>
        public string? Placementdriveid_PlacementDrive { get; set; }

        /// <summary>
        /// Gets or sets the Studentid identifier from StudentProfile.
        /// </summary>
        public Int32 Studentid { get; set; }

        /// <summary>
        /// Gets or sets the Studentid display value from StudentProfile.
        /// </summary>
        public string? Studentid_StudentProfile { get; set; }

        /// <summary>
        /// Gets or sets the Offeredctclpa decimal value.
        /// </summary>
        public decimal Offeredctclpa { get; set; }

        /// <summary>
        /// Gets or sets the Offerdate date/time value.
        /// </summary>
        public DateOnly Offerdate { get; set; }

        /// <summary>
        /// Gets or sets the Offerstatus text value.
        /// </summary>
        public string Offerstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PlacementOffer entity with related data and hierarchical information.
    /// </summary>
    public class PlacementOfferReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PlacementOffer identifier.
        /// </summary>
        public Int32 PlacementOfferId { get; set; }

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
        /// Gets or sets the comma-separated names from PlacementOffer.
        /// </summary>
      public string PlacementOfferNames { get; set; }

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
