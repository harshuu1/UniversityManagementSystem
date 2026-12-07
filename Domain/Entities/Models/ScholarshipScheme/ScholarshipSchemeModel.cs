using System;
using System.Collections.Generic;

namespace Entities.Models.ScholarshipScheme
{
    /// <summary>
    /// Represents the data model for ScholarshipScheme entity.
    /// </summary>
    public class ScholarshipSchemeModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Schemecode text value.
        /// </summary>
        public string Schemecode { get; set; }

        /// <summary>
        /// Gets or sets the Schemename text value.
        /// </summary>
        public string Schemename { get; set; }

        /// <summary>
        /// Gets or sets the Eligibilitytype text value.
        /// </summary>
        public string Eligibilitytype { get; set; }

        /// <summary>
        /// Gets or sets the Mincgparequired decimal value.
        /// </summary>
        public decimal? Mincgparequired { get; set; }

        /// <summary>
        /// Gets or sets the Maxwaiverpercent decimal value.
        /// </summary>
        public decimal Maxwaiverpercent { get; set; }

        /// <summary>
        /// Gets or sets the Waiverrange minimum range value.
        /// </summary>
        public decimal? WaiverrangeMin { get; set; }

        /// <summary>
        /// Gets or sets the Waiverrange maximum range value.
        /// </summary>
        public decimal? WaiverrangeMax { get; set; }

        /// <summary>
        /// Gets or sets the Annualcapamount money value.
        /// </summary>
        public decimal Annualcapamount { get; set; }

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
    /// Represents the reference response model for ScholarshipScheme entity with related data and hierarchical information.
    /// </summary>
    public class ScholarshipSchemeReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ScholarshipScheme identifier.
        /// </summary>
        public Int32 ScholarshipSchemeId { get; set; }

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
        /// Gets or sets the comma-separated names from ScholarshipScheme.
        /// </summary>
      public string ScholarshipSchemeNames { get; set; }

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
