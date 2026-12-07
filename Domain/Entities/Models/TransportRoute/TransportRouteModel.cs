using System;
using System.Collections.Generic;

namespace Entities.Models.TransportRoute
{
    /// <summary>
    /// Represents the data model for TransportRoute entity.
    /// </summary>
    public class TransportRouteModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Routecode text value.
        /// </summary>
        public string Routecode { get; set; }

        /// <summary>
        /// Gets or sets the Routename text value.
        /// </summary>
        public string Routename { get; set; }

        /// <summary>
        /// Gets or sets the Vehicleregno text value.
        /// </summary>
        public string Vehicleregno { get; set; }

        /// <summary>
        /// Gets or sets the Drivername text value.
        /// </summary>
        public string Drivername { get; set; }

        /// <summary>
        /// Gets or sets the Seatingcapacity value.
        /// </summary>
        public int Seatingcapacity { get; set; }

        /// <summary>
        /// Gets or sets the Semesterpassfee money value.
        /// </summary>
        public decimal Semesterpassfee { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for TransportRoute entity with related data and hierarchical information.
    /// </summary>
    public class TransportRouteReferenceResponse
    {

        /// <summary>
        /// Gets or sets the TransportRoute identifier.
        /// </summary>
        public Int32 TransportRouteId { get; set; }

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
        /// Gets or sets the comma-separated names from TransportRoute.
        /// </summary>
      public string TransportRouteNames { get; set; }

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
