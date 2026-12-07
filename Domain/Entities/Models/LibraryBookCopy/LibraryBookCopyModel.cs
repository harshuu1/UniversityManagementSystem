using System;
using System.Collections.Generic;

namespace Entities.Models.LibraryBookCopy
{
    /// <summary>
    /// Represents the data model for LibraryBookCopy entity.
    /// </summary>
    public class LibraryBookCopyModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Accessionnumber text value.
        /// </summary>
        public string Accessionnumber { get; set; }

        /// <summary>
        /// Gets or sets the Librarybookid identifier from LibraryBook.
        /// </summary>
        public Int32 Librarybookid { get; set; }

        /// <summary>
        /// Gets or sets the Librarybookid display value from LibraryBook.
        /// </summary>
        public string? Librarybookid_LibraryBook { get; set; }

        /// <summary>
        /// Gets or sets the Shelflocation text value.
        /// </summary>
        public string Shelflocation { get; set; }

        /// <summary>
        /// Gets or sets the Copybarcode barcode value.
        /// </summary>
        public string? Copybarcode { get; set; }

        /// <summary>
        /// Gets or sets the Copystatus text value.
        /// </summary>
        public string Copystatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for LibraryBookCopy entity with related data and hierarchical information.
    /// </summary>
    public class LibraryBookCopyReferenceResponse
    {

        /// <summary>
        /// Gets or sets the LibraryBookCopy identifier.
        /// </summary>
        public Int32 LibraryBookCopyId { get; set; }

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
        /// Gets or sets the comma-separated names from LibraryBookCopy.
        /// </summary>
      public string LibraryBookCopyNames { get; set; }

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
