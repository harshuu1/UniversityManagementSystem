using System;
using System.Collections.Generic;

namespace Entities.Models.Designation
{
    /// <summary>
    /// Represents the data model for Designation entity.
    /// </summary>
    public class DesignationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Designationcode text value.
        /// </summary>
        public string Designationcode { get; set; }

        /// <summary>
        /// Gets or sets the Designationtitle text value.
        /// </summary>
        public string Designationtitle { get; set; }

        /// <summary>
        /// Gets or sets the Category text value.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the Hierarchylevel value.
        /// </summary>
        public int Hierarchylevel { get; set; }

        /// <summary>
        /// Gets or sets the Isactive boolean value.
        /// </summary>
        public bool Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for Designation entity with related data and hierarchical information.
    /// </summary>
    public class DesignationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the Designation identifier.
        /// </summary>
        public Int32 DesignationId { get; set; }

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
        /// Gets or sets the comma-separated names from Designation.
        /// </summary>
      public string DesignationNames { get; set; }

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
