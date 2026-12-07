using System;
using System.Collections.Generic;

namespace Entities.Models.RecruiterCompany
{
    /// <summary>
    /// Represents the data model for RecruiterCompany entity.
    /// </summary>
    public class RecruiterCompanyModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Companycode text value.
        /// </summary>
        public string Companycode { get; set; }

        /// <summary>
        /// Gets or sets the Companyname text value.
        /// </summary>
        public string Companyname { get; set; }

        /// <summary>
        /// Gets or sets the Industrysector text value.
        /// </summary>
        public string Industrysector { get; set; }

        /// <summary>
        /// Gets or sets the Hrcontactname text value.
        /// </summary>
        public string Hrcontactname { get; set; }

        /// <summary>
        /// Gets or sets the Hremail text value.
        /// </summary>
        public string Hremail { get; set; }

        /// <summary>
        /// Gets or sets the Partnertierrating rating value.
        /// </summary>
        public int? Partnertierrating { get; set; }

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
    /// Represents the reference response model for RecruiterCompany entity with related data and hierarchical information.
    /// </summary>
    public class RecruiterCompanyReferenceResponse
    {

        /// <summary>
        /// Gets or sets the RecruiterCompany identifier.
        /// </summary>
        public Int32 RecruiterCompanyId { get; set; }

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
        /// Gets or sets the comma-separated names from RecruiterCompany.
        /// </summary>
      public string RecruiterCompanyNames { get; set; }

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
