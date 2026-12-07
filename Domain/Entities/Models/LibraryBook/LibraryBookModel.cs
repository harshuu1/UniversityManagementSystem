using System;
using System.Collections.Generic;

namespace Entities.Models.LibraryBook
{
    /// <summary>
    /// Represents the data model for LibraryBook entity.
    /// </summary>
    public class LibraryBookModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Isbnnumber text value.
        /// </summary>
        public string Isbnnumber { get; set; }

        /// <summary>
        /// Gets or sets the Booktitle text value.
        /// </summary>
        public string Booktitle { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from Campus.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from Campus.
        /// </summary>
        public string? Plantid_Campus { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32? Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Authorname text value.
        /// </summary>
        public string Authorname { get; set; }

        /// <summary>
        /// Gets or sets the Publishername text value.
        /// </summary>
        public string? Publishername { get; set; }

        /// <summary>
        /// Gets or sets the Totalcopies value.
        /// </summary>
        public int Totalcopies { get; set; }

        /// <summary>
        /// Gets or sets the Isdigitalavailable boolean value.
        /// </summary>
        public bool Isdigitalavailable { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for LibraryBook entity with related data and hierarchical information.
    /// </summary>
    public class LibraryBookReferenceResponse
    {

        /// <summary>
        /// Gets or sets the LibraryBook identifier.
        /// </summary>
        public Int32 LibraryBookId { get; set; }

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
        /// Gets or sets the comma-separated names from LibraryBook.
        /// </summary>
      public string LibraryBookNames { get; set; }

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
