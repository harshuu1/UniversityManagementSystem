using System;
using System.Collections.Generic;

namespace Entities.Models.Department
{
    /// <summary>
    /// Represents the data model for Department entity.
    /// </summary>
    public class DepartmentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Departmentcode text value.
        /// </summary>
        public string Departmentcode { get; set; }

        /// <summary>
        /// Gets or sets the Departmentname text value.
        /// </summary>
        public string Departmentname { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Collegeid identifier from College.
        /// </summary>
        public Int32 Collegeid { get; set; }

        /// <summary>
        /// Gets or sets the Collegeid display value from College.
        /// </summary>
        public string? Collegeid_College { get; set; }

        /// <summary>
        /// Gets or sets the Hodname text value.
        /// </summary>
        public string? Hodname { get; set; }

        /// <summary>
        /// Gets or sets the Departmentemail text value.
        /// </summary>
        public string? Departmentemail { get; set; }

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
    /// Represents the reference response model for Department entity with related data and hierarchical information.
    /// </summary>
    public class DepartmentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the Department identifier.
        /// </summary>
        public Int32 DepartmentId { get; set; }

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
        /// Gets or sets the comma-separated names from Department.
        /// </summary>
      public string DepartmentNames { get; set; }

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
