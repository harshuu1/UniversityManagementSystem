using System;
using System.Collections.Generic;

namespace Entities.Models.GradeScaleConfig
{
    /// <summary>
    /// Represents the data model for GradeScaleConfig entity.
    /// </summary>
    public class GradeScaleConfigModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Regulationcode text value.
        /// </summary>
        public string Regulationcode { get; set; }

        /// <summary>
        /// Gets or sets the Gradeletter text value.
        /// </summary>
        public string Gradeletter { get; set; }

        /// <summary>
        /// Gets or sets the Minpercentage decimal value.
        /// </summary>
        public decimal Minpercentage { get; set; }

        /// <summary>
        /// Gets or sets the Maxpercentage decimal value.
        /// </summary>
        public decimal Maxpercentage { get; set; }

        /// <summary>
        /// Gets or sets the Gradepoints decimal value.
        /// </summary>
        public decimal Gradepoints { get; set; }

        /// <summary>
        /// Gets or sets the Ispassgrade boolean value.
        /// </summary>
        public bool Ispassgrade { get; set; }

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
    /// Represents the reference response model for GradeScaleConfig entity with related data and hierarchical information.
    /// </summary>
    public class GradeScaleConfigReferenceResponse
    {

        /// <summary>
        /// Gets or sets the GradeScaleConfig identifier.
        /// </summary>
        public Int32 GradeScaleConfigId { get; set; }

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
        /// Gets or sets the comma-separated names from GradeScaleConfig.
        /// </summary>
      public string GradeScaleConfigNames { get; set; }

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
